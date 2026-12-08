using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;

namespace VoiceWithoutBorders.Infrastructure.Interop;

/// <summary>
/// Store (MSIX) build: the startup task declared in packaging/AppxManifest.xml. A scheduled task would point into the
/// versioned package folder, break with every update and stay behind after uninstall.
/// </summary>
public sealed class PackagedStartupRegistration : IStartupRegistration
{
    /// <summary>Same as the StartupTask's TaskId in packaging/AppxManifest.xml.</summary>
    public const string TaskId = "VoiceWithoutBorders";

    public async Task<bool> IsEnabledAsync() => IsOn((await StartupTask.GetAsync(TaskId)).State);

    public async Task SetEnabledAsync(bool enabled)
    {
        var task = await StartupTask.GetAsync(TaskId);
        if (!enabled)
        {
            task.Disable();
            return;
        }
        // Once the user turns it off in Windows, only Windows can turn it back on.
        if (!IsOn(await task.RequestEnableAsync()))
            throw new InvalidOperationException("Windows has it turned off: turn Voice Without Borders on in Settings > Apps > Startup.");
    }

    /// <summary>True when Windows started the app at sign-in through the startup task.</summary>
    public static bool LaunchedAtSignIn() => AppInstance.GetActivatedEventArgs()?.Kind == ActivationKind.StartupTask;

    private static bool IsOn(StartupTaskState state) => state is StartupTaskState.Enabled or StartupTaskState.EnabledByPolicy;
}
