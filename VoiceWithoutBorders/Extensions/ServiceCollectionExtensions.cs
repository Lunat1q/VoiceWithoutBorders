using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using VoiceWithoutBorders.Features.Hotkeys;
using VoiceWithoutBorders.Features.Main;
using VoiceWithoutBorders.Features.Overlay;
using VoiceWithoutBorders.Features.Tray;
using VoiceWithoutBorders.Infrastructure.Interop;
using VoiceWithoutBorders.Features.Settings;
using VoiceWithoutBorders.Features.Streaming;
using VoiceWithoutBorders.Infrastructure.Audio;
using VoiceWithoutBorders.Infrastructure.Network;
using VoiceWithoutBorders.Features.Updates;
using VoiceWithoutBorders.Infrastructure.Updates;

namespace VoiceWithoutBorders.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddVoiceWithoutBorders(this IServiceCollection services) =>
        services.AddSettings().AddAudio().AddNetworking().AddStreaming()
            .AddUpdates(PackageIdentity.IsPackaged).AddUi(PackageIdentity.IsPackaged);

    public static IServiceCollection AddSettings(this IServiceCollection services) =>
        services.AddSingleton<ISettingsStore>(provider =>
            new JsonSettingsStore(JsonSettingsStore.DefaultPath, provider.GetRequiredService<ILogger<JsonSettingsStore>>()));

    public static IServiceCollection AddAudio(this IServiceCollection services) =>
        services
            .AddSingleton<IAudioDeviceService, AudioDeviceService>()
            .AddSingleton<IAudioEndpointFactory, WasapiEndpointFactory>();

    public static IServiceCollection AddNetworking(this IServiceCollection services) =>
        services
            .AddSingleton<IPeerTransport, UdpPeerTransport>()
            .AddSingleton<ILanDiscovery, LanDiscovery>();

    public static IServiceCollection AddStreaming(this IServiceCollection services) =>
        services.AddSingleton<IStreamingService, StreamingService>();

    /// <summary>GitHub Releases is the feed, the Inno Setup installer the payload. Off in the Store build.</summary>
    public static IServiceCollection AddUpdates(this IServiceCollection services, bool packaged = false) =>
        services
            .AddSingleton<IUpdateChecker, GitHubUpdateChecker>()
            .AddSingleton<IUpdateInstaller, InnoSetupUpdateInstaller>()
            .AddSingleton(provider => new UpdateViewModel(provider.GetRequiredService<IUpdateChecker>(),
                provider.GetRequiredService<IUpdateInstaller>(), provider.GetRequiredService<IStreamingService>(), selfUpdates: !packaged));

    /// <param name="packaged">Store (MSIX) build: starts with Windows through its package's startup task.</param>
    public static IServiceCollection AddUi(this IServiceCollection services, bool packaged = false) =>
        services
            .AddSingleton<MainViewModel>()
            .AddSingleton<MainWindow>()
            .AddSingleton<OverlayWindow>()
            .AddSingleton<TrayIcon>()
            .AddSingleton<IGlobalHotkeys, GlobalHotkeys>()
            .AddSingleton<IStartupRegistration>(_ => packaged ? new PackagedStartupRegistration() : new ScheduledTaskStartupRegistration())
            .AddSingleton<HotkeyController>();
}
