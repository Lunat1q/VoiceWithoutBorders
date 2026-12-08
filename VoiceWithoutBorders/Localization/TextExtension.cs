using System.Windows.Markup;

namespace VoiceWithoutBorders.Localization;

/// <summary>
/// <c>{loc:Text Key}</c>: a string from <see cref="Strings"/> in the UI language chosen at startup.
/// A key that does not exist shows as <c>[Key]</c>; a test checks every key used in XAML.
/// </summary>
[MarkupExtensionReturnType(typeof(string))]
public sealed class TextExtension(string key) : MarkupExtension
{
    public string Key { get; } = key;

    public override object ProvideValue(IServiceProvider serviceProvider) =>
        Strings.ResourceManager.GetString(Key, Strings.Culture) ?? $"[{Key}]";
}
