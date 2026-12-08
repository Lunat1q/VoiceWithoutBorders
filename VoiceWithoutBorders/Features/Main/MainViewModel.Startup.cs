using CommunityToolkit.Mvvm.ComponentModel;
using VoiceWithoutBorders.Features.Settings;
using VoiceWithoutBorders.Localization;

namespace VoiceWithoutBorders.Features.Main;

// Starting with Windows, and connecting by itself after such a start.
public sealed partial class MainViewModel
{
    /// <summary>At sign-in the network or a device may need a while; with the delays below this covers about a minute.</summary>
    public const int AutoConnectAttempts = 14;

    /// <summary>Quick first retries (the network is often up a moment later), then the last one repeats.</summary>
    public static readonly IReadOnlyList<TimeSpan> AutoConnectRetryDelays =
        [TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5)];

    /// <summary>Lives in Windows (Task Scheduler, or the Store package's startup task), not in the settings file, so it never disagrees with what Windows does.</summary>
    [ObservableProperty] private bool _startWithWindows;

    [ObservableProperty] private bool _autoConnect;

    partial void OnStartWithWindowsChanged(bool value)
    {
        if (!_loading)
            _ = ApplyStartWithWindowsAsync(value);
    }

    /// <summary>Called once when Windows launched the app at sign-in.</summary>
    public async Task OnStartedWithWindowsAsync(IReadOnlyList<TimeSpan> retryDelays)
    {
        if (AutoConnect)
            await ConnectWithRetriesAsync(retryDelays);
    }

    /// <summary>Waiting to try connecting again; Stop cancels the wait.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    private bool _retrying;

    /// <summary>After sign-in, reopened by an update that interrupted streaming, or restarting after sleep.</summary>
    public async Task ConnectWithRetriesAsync(IReadOnlyList<TimeSpan> retryDelays, int attempts = AutoConnectAttempts)
    {
        for (var attempt = 1; ; attempt++)
        {
            await StartAsync();
            if (IsRunning || attempt >= attempts || ToSettings().Validate().Count > 0)
                return;
            var retryDelay = RetryDelay(retryDelays, attempt);
            Status += Environment.NewLine + string.Format(Strings.Status_RetryIn, retryDelay.TotalSeconds);
            Retrying = true;
            await Task.Delay(retryDelay);
            var stopped = !Retrying;
            Retrying = false;
            if (stopped || IsRunning) // Stop pressed, or started by hand meanwhile
                return;
        }
    }

    /// <summary>Delay after the given failed attempt (1-based); past the list, its last entry repeats.</summary>
    public static TimeSpan RetryDelay(IReadOnlyList<TimeSpan> retryDelays, int attempt) =>
        retryDelays[Math.Min(attempt, retryDelays.Count) - 1];

    private void LoadStartup(AppSettings settings) => AutoConnect = settings.AutoConnect;

    /// <summary>After loading, so turning the box on also re-registers: the exe may have moved since then.</summary>
    private async Task ReadStartWithWindowsAsync()
    {
        try
        {
            StartWithWindows = await _startup.IsEnabledAsync();
        }
        catch (Exception ex)
        {
            Status = string.Format(Strings.Status_StartupReadFailed, ex.Message);
        }
    }

    private async Task ApplyStartWithWindowsAsync(bool enabled)
    {
        try
        {
            await _startup.SetEnabledAsync(enabled);
        }
        catch (Exception ex)
        {
            Status = string.Format(Strings.Status_StartupChangeFailed, ex.Message);
        }
    }
}
