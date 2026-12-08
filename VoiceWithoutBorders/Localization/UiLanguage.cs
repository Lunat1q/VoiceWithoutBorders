using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace VoiceWithoutBorders.Localization;

/// <summary>
/// The UI language: the six official UN languages. Picked once at startup, from the setting or else Windows'
/// display language, so every window and message reads <see cref="Strings"/> in the same language.
/// </summary>
public static class UiLanguage
{
    public static readonly IReadOnlyList<LanguageOption> Supported =
    [
        new("en", "English"),
        new("ar", "العربية"),
        new("zh-Hans", "中文（简体）"),
        new("fr", "Français"),
        new("ru", "Русский"),
        new("es", "Español"),
    ];

    /// <summary>
    /// The chosen language if supported, else Windows' (fr-CA → fr, zh-CN → zh-Hans), else English: a language
    /// without translations, Hebrew say, must not get a right-to-left layout around English text.
    /// </summary>
    public static CultureInfo Resolve(string? chosen, CultureInfo windows)
    {
        var start = TryGet(chosen) is { } picked && Match(picked) is not null ? picked : windows;
        return Match(start) ?? CultureInfo.GetCultureInfo("en");
    }

    /// <summary>Sets the language for strings, WPF formatting and fonts. Call before the first window is created.</summary>
    public static void Apply(string? chosen)
    {
        var culture = Resolve(chosen, CultureInfo.CurrentUICulture);
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
        // WPF defaults every element to en-US; the real language picks the right CJK font and formats numbers.
        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(culture.IetfLanguageTag)));
    }

    public static bool IsRightToLeft => CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;

    private static CultureInfo? Match(CultureInfo culture)
    {
        for (var c = culture; !Equals(c, CultureInfo.InvariantCulture); c = c.Parent)
        {
            if (Supported.Any(option => option.Code.Equals(c.Name, StringComparison.OrdinalIgnoreCase)))
                return CultureInfo.GetCultureInfo(c.Name);
        }
        return null;
    }

    private static CultureInfo? TryGet(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;
        try
        {
            return CultureInfo.GetCultureInfo(name);
        }
        catch (CultureNotFoundException)
        {
            return null; // a hand-edited settings file
        }
    }
}
