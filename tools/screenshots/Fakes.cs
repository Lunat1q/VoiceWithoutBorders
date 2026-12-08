using System.Net;
using VoiceWithoutBorders.Features.Settings;
using VoiceWithoutBorders.Features.Streaming;
using VoiceWithoutBorders.Infrastructure.Audio;
using VoiceWithoutBorders.Infrastructure.Interop;
using VoiceWithoutBorders.Infrastructure.Network;
using VoiceWithoutBorders.Infrastructure.Updates;
using VoiceWithoutBorders.Models;

// Stand-ins for every OS/network service: nothing here opens a device, a socket or the settings file.
sealed class FakeStreaming : IStreamingService
{
    long _n;
    public bool IsRunning { get; private set; }
    public TransportStats Stats { get { _n += 200; return new(_n, _n, 0, TimeSpan.FromMilliseconds(120), TimeSpan.FromMilliseconds(3)); } }
    public bool DeviceFailed => false;
    public Task<IPEndPoint> StartAsync(AppSettings settings, CancellationToken ct = default) { IsRunning = true; return Task.FromResult(new IPEndPoint(IPAddress.Parse("192.168.1.23"), settings.Port)); }
    public void Stop() => IsRunning = false;
    public void SetEnabled(StreamKind kind, bool enabled) { }
    public void SetMicOpen(bool open) { }
    public void SetVolume(StreamKind kind, double gain) { }
    public void SetNoiseGate(double? thresholdDb) { }
    public StreamLevels Levels = new(0.75f, 0.6f, 0.8f, 0.55f);
    public StreamLevels ReadLevels() => Levels;
    public IReadOnlyList<StreamLatency> GetLatency() =>
        [new(StreamKind.Microphone, TimeSpan.FromMilliseconds(34), TimeSpan.FromMilliseconds(20), 0)];
}

sealed class FakeStore(AppSettings s) : ISettingsStore
{
    public AppSettings Load() => s;
    public void Save(AppSettings settings) { }
}

sealed class FakeDevices : IAudioDeviceService
{
    public IReadOnlyList<AudioDevice> GetInputDevices() =>
        [new("in-headset", "Headset Microphone (Arctis 7)"), new("in-webcam", "Microphone (C920 HD Pro Webcam)")];
    public IReadOnlyList<AudioDevice> GetOutputDevices() =>
        [new("out-headset", "Headset Earphone (Arctis 7)"), new("out-speakers", "Speakers (Realtek(R) Audio)"), new("out-cable", "CABLE Input (VB-Audio Virtual Cable)")];
    public IReadOnlyList<AudioDevice> GetVirtualMicrophones() => [new("out-cable", "CABLE Output (VB-Audio Virtual Cable)")];
}

sealed class FakeStartup : IStartupRegistration
{
    public Task<bool> IsEnabledAsync() => Task.FromResult(true);
    public Task SetEnabledAsync(bool enabled) => Task.CompletedTask;
}

sealed class FakeDiscovery : ILanDiscovery
{
    public bool IsListening => true;
    public void Listen(int port, string sharedKey) { }
    public void StopListening() { }
    public Task<IReadOnlyList<DiscoveredPeer>> SearchAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyList<DiscoveredPeer>>([]);
    public void Dispose() { }
}

sealed class FakeChecker : IUpdateChecker { public Task<UpdateInfo?> CheckAsync(CancellationToken ct = default) => Task.FromResult<UpdateInfo?>(null); }
sealed class FakeInstaller : IUpdateInstaller
{
    public Task DownloadAndInstallAsync(UpdateInfo u, bool r, IProgress<double>? p = null, CancellationToken ct = default) => Task.CompletedTask;
}
