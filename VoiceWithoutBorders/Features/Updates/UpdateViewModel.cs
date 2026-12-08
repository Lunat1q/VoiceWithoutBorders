using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VoiceWithoutBorders.Features.Streaming;
using VoiceWithoutBorders.Infrastructure.Updates;
using VoiceWithoutBorders.Localization;

namespace VoiceWithoutBorders.Features.Updates;

/// <summary>
/// Offers a newer release and installs it only when the user says so. The check and its failures are silent.
/// Installing closes the app for a few seconds; when it was streaming, it streams again once reopened.
/// The Store build never checks: the Store updates it, and its policy forbids updating any other way.
/// </summary>
public sealed partial class UpdateViewModel(IUpdateChecker checker, IUpdateInstaller installer, IStreamingService streaming, bool selfUpdates = true)
    : ObservableObject
{
    /// <summary>False in the Store build; hides <c>Check for updates</c>.</summary>
    public bool SelfUpdates { get; } = selfUpdates;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOffered), nameof(Headline))]
    private UpdateInfo? _available;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOffered))]
    private bool _isDismissed;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOffered))]
    private bool _isInstalling;

    [ObservableProperty] private double _downloadPercent;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _error;

    /// <summary>Answer to a manual check that found nothing; the offer itself answers one that did.</summary>
    [ObservableProperty] private string? _checkResult;

    public bool HasError => Error is not null;

    public bool IsOffered => Available is not null && !IsDismissed && !IsInstalling;

    public string Headline => Available is { } update
        ? string.Format(Strings.Update_Headline, update.Version, update.SizeText)
        : "";

    public async Task CheckInBackgroundAsync()
    {
        if (!SelfUpdates)
            return;
        try
        {
            Available = await checker.CheckAsync();
        }
        catch (Exception)
        {
            // A malformed release is no reason to bother anyone; the next launch or Check for updates tries again.
        }
    }

    /// <summary>The button's check: brings back a dismissed offer, and says so when there is nothing newer.</summary>
    [RelayCommand]
    private async Task CheckNowAsync()
    {
        CheckResult = null;
        await CheckInBackgroundAsync();
        IsDismissed = false;
        // ponytail: the checker returns null for "up to date" and "GitHub unreachable" alike, hence the wording.
        CheckResult = Available is null ? string.Format(Strings.Update_NoNewer, AppVersion.Number) : null;
    }

    [RelayCommand]
    private async Task InstallAsync()
    {
        if (Available is not { } update)
            return;
        IsInstalling = true;
        Error = null;
        try
        {
            // The app closes from in here.
            await installer.DownloadAndInstallAsync(update, streaming.IsRunning, new Progress<double>(value => DownloadPercent = value * 100));
        }
        catch (Exception ex)
        {
            Error = ex is InvalidOperationException ? ex.Message : string.Format(Strings.Update_DownloadFailed, ex.Message);
            IsInstalling = false;
        }
    }

    [RelayCommand]
    private void Dismiss() => IsDismissed = true;
}
