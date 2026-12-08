using CommunityToolkit.Mvvm.ComponentModel;
using VoiceWithoutBorders.Localization;

namespace VoiceWithoutBorders.Features.Main;

// General tab: the UI language. Saved like any setting; App applies it at the next start (UiLanguage.Apply).
public sealed partial class MainViewModel
{
    /// <summary>Culture name of the chosen language; empty follows Windows.</summary>
    [ObservableProperty] private string _language = "";

    public IReadOnlyList<LanguageOption> Languages { get; } = [new("", Strings.General_FollowWindows), .. UiLanguage.Supported];
}
