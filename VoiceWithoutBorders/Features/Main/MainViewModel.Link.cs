using CommunityToolkit.Mvvm.ComponentModel;
using VoiceWithoutBorders.Features.Streaming;
using VoiceWithoutBorders.Localization;
using VoiceWithoutBorders.Models;

namespace VoiceWithoutBorders.Features.Main;

// Link health while streaming: is the peer answering, is audio moving, how late does it play.
public sealed partial class MainViewModel
{
    /// <summary>How many one-second samples the skip warning stays up after audio was skipped.</summary>
    private const int SkipWarningSeconds = 10;

    /// <summary>
    /// One-second samples without the peer before a lost link is announced. Covers the first samples after a restart,
    /// when the reopened transport has not heard the peer yet.
    /// </summary>
    private const int LostNoticeSamples = 3;

    private readonly LinkMonitor _link = new();
    private int _lastSkips;
    private int _skipWarningLeft;

    // After the peer went quiet, or this computer slept, devices may have been reset and the peer's address changed.
    // Streaming reopens everything once the peer answers again, rather than playing into a dead device.
    private bool _wasConnected;
    private bool _restartWhenConnected;
    private bool _restarting;

    // What the last notice said, so each change is announced once. Kept across restarts, cleared by Stop.
    private bool _announcedConnected;
    private bool _announcedBefore;
    private int _samplesWithoutPeer;

    /// <summary>Raised when the link comes up, drops or comes back; the tray shows it when the window is not in use.</summary>
    public event Action<string>? LinkNotice;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ConnectionText))]
    private PeerConnection _connection;

    /// <summary>Audio left / arrived during the last second.</summary>
    [ObservableProperty] private bool _isSending;
    [ObservableProperty] private bool _isReceiving;

    [ObservableProperty] private string _latencyText = "";
    [ObservableProperty] private LatencyHealth _latencyHealth;

    /// <summary>The jitter buffer recently dropped audio to catch up: the network is uneven.</summary>
    [ObservableProperty] private bool _audioSkipping;

    public string ConnectionText => Connection switch
    {
        PeerConnection.Connected => Strings.Link_Connected,
        PeerConnection.KeyMismatch => string.Format(Strings.Link_KeyMismatch, PeerHost),
        _ => string.Format(Strings.Link_Waiting, PeerHost),
    };

    /// <summary>Called once a second by the view.</summary>
    public void UpdateLinkStatus()
    {
        if (!IsRunning || _restarting)
            return;
        if (_streaming.DeviceFailed)
        {
            _ = RestartAsync();
            return;
        }
        var stats = _streaming.Stats;
        var link = _link.Update(stats);
        Connection = Overlay.Connection = link.Connection;
        Announce(link.Connection);
        if (link.Connection != PeerConnection.Connected)
            _restartWhenConnected |= _wasConnected;
        else if (_restartWhenConnected)
        {
            _ = RestartAsync();
            return;
        }
        else
            _wasConnected = true;
        IsSending = link.Sending;
        IsReceiving = link.Receiving;

        var streams = _streaming.GetLatency();
        LatencyText = DescribeLatency(stats.RoundTrip, streams);
        LatencyHealth = streams.Count == 0
            ? (stats.RoundTrip is null ? LatencyHealth.Unknown : LatencyHealth.Good)
            : streams.Max(s => s.Health);

        var skips = streams.Sum(s => s.Skips);
        if (skips > _lastSkips)
            _skipWarningLeft = SkipWarningSeconds;
        else if (_skipWarningLeft > 0)
            _skipWarningLeft--;
        _lastSkips = skips;
        AudioSkipping = _skipWarningLeft > 0;
    }

    /// <summary>Called when Windows resumes from sleep or hibernation.</summary>
    public void OnSystemResumed() => _restartWhenConnected |= IsRunning;

    /// <summary>Waits between restart attempts; tests shorten it.</summary>
    public IReadOnlyList<TimeSpan> RestartRetryDelays { get; set; } = AutoConnectRetryDelays;

    private void Announce(PeerConnection connection)
    {
        if (connection == PeerConnection.Connected)
        {
            _samplesWithoutPeer = 0;
            if (_announcedConnected)
                return;
            _announcedConnected = true;
            Notify(NotifyConnected, string.Format(_announcedBefore ? Strings.Notice_ConnectedAgain : Strings.Notice_Connected, PeerHost));
            _announcedBefore = true;
        }
        else if (_announcedConnected && ++_samplesWithoutPeer == LostNoticeSamples)
        {
            _announcedConnected = false;
            if (connection == PeerConnection.KeyMismatch)
                Notify(NotifyKeyMismatch, string.Format(Strings.Notice_KeyMismatch, PeerHost));
            else
                Notify(NotifyLost, string.Format(Strings.Notice_Lost, PeerHost));
        }
    }

    private void ForgetAnnouncements()
    {
        _announcedConnected = _announcedBefore = false;
        _samplesWithoutPeer = 0;
    }

    // Devices are often still resetting after sleep or hibernation ("audio device has been disconnected"), on a laptop
    // for more than a minute, so a failed reopen keeps retrying every few seconds until it works or Stop is pressed.
    // ponytail: polls; watch device arrivals (MMNotificationClient) if the few seconds of extra wait annoy.
    private async Task RestartAsync()
    {
        _restarting = true;
        try
        {
            _streaming.Stop();
            IsRunning = false;
            await ConnectWithRetriesAsync(RestartRetryDelays, int.MaxValue);
        }
        finally
        {
            _restarting = false;
        }
    }

    private void ResetLink()
    {
        _link.Reset();
        _wasConnected = _restartWhenConnected = false;
        _lastSkips = 0;
        _skipWarningLeft = 0;
        Connection = PeerConnection.Waiting;
        Overlay.Connection = PeerConnection.Connected; // no warning until the first sample, nor on the stopped preview
        IsSending = IsReceiving = AudioSkipping = false;
        LatencyText = Strings.Latency_Measuring;
        LatencyHealth = LatencyHealth.Unknown;
    }

    private static string DescribeLatency(TimeSpan? roundTrip, IReadOnlyList<StreamLatency> streams)
    {
        if (roundTrip is not { } rtt)
            return Strings.Latency_Measuring;
        var parts = new List<string> { string.Format(Strings.Latency_RoundTrip, Ms(rtt)) };
        foreach (var stream in streams)
        {
            var what = stream.Kind == StreamKind.Microphone ? Strings.Latency_TheirMic : Strings.Latency_TheirSound;
            parts.Add(string.Format(what, Ms(stream.EndToEnd!.Value)));
        }
        return string.Join(" · ", parts);
    }

    private static string Ms(TimeSpan time) => string.Format(Strings.Unit_Ms, Math.Round(time.TotalMilliseconds));
}
