using System.Collections;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Text.RegularExpressions;
using FluentAssertions;
using VoiceWithoutBorders.Localization;

namespace VoiceWithoutBorders.Tests.Localization;

/// <summary>The translations are written without seeing the UI: these checks catch what would break it.</summary>
public partial class StringsTests
{
    private static readonly IReadOnlyDictionary<string, string> English = Read(CultureInfo.InvariantCulture);

    public static TheoryData<string> Translations() => new(UiLanguage.Supported.Skip(1).Select(o => o.Code));

    [Theory]
    [MemberData(nameof(Translations))]
    public void EveryString_IsTranslated(string culture)
    {
        var translated = Read(CultureInfo.GetCultureInfo(culture));

        translated.Keys.Should().BeEquivalentTo(English.Keys);
        translated.Where(pair => string.IsNullOrWhiteSpace(pair.Value)).Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(Translations))]
    public void Translations_KeepTheFormatPlaceholders(string culture)
    {
        foreach (var (key, text) in Read(CultureInfo.GetCultureInfo(culture)))
            Placeholders(text).Should().BeEquivalentTo(Placeholders(English[key]), $"{culture} {key}: \"{text}\"");
    }

    /// <summary>An underscore marks the access key (Alt+letter): one where English has one, none elsewhere.</summary>
    [Theory]
    [MemberData(nameof(Translations))]
    public void Translations_KeepOneAccessKeyWhereEnglishHasOne(string culture)
    {
        foreach (var (key, text) in Read(CultureInfo.GetCultureInfo(culture)))
            text.Count(c => c == '_').Should().Be(English[key].Count(c => c == '_'), $"{culture} {key}: \"{text}\"");
    }

    /// <summary>Keys are named after their tab (Stream_…); two labels with the same Alt+letter on one tab fight.</summary>
    [Theory]
    [InlineData("")]
    [MemberData(nameof(Translations))]
    public void AccessKeys_AreUniqueOnEachTab(string culture)
    {
        var strings = culture.Length == 0 ? English : Read(CultureInfo.GetCultureInfo(culture));
        var clashes = strings
            .Where(pair => pair.Value.Contains('_'))
            .GroupBy(pair => (Tab: pair.Key[..pair.Key.IndexOf('_')], Key: char.ToLowerInvariant(pair.Value[pair.Value.IndexOf('_') + 1])))
            .Where(group => group.Count() > 1)
            .Select(group => string.Join(", ", group.Select(pair => pair.Value)));

        clashes.Should().BeEmpty();
    }

    [Fact]
    public void TextUsedInXaml_Exists()
    {
        var used = XamlFiles().SelectMany(file => XamlKey().Matches(File.ReadAllText(file)).Select(m => m.Groups[1].Value)).ToList();

        used.Should().NotBeEmpty();
        used.Where(key => !English.ContainsKey(key)).Should().BeEmpty();
    }

    /// <summary>Product names and links stay as they are; every other visible text comes from Strings.</summary>
    [Fact]
    public void Xaml_HasNoUntranslatedText()
    {
        var literals = XamlFiles()
            .SelectMany(file => XamlLiteral().Matches(File.ReadAllText(file)).Select(m => $"{Path.GetFileName(file)}: {m.Value}"))
            .Where(found => !found.Contains("\"Voice Without Borders\""));

        literals.Should().BeEmpty();
    }

    private static IReadOnlyDictionary<string, string> Read(CultureInfo culture)
    {
        // tryParents: false, so a missing translation is not filled in from English.
        var set = Strings.ResourceManager.GetResourceSet(culture, createIfNotExists: true, tryParents: false)!;
        return set.Cast<DictionaryEntry>().ToDictionary(entry => (string)entry.Key, entry => (string)entry.Value!);
    }

    private static IEnumerable<string> Placeholders(string text) =>
        Placeholder().Matches(text).Select(m => m.Groups[1].Value).Distinct();

    private static IEnumerable<string> XamlFiles()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(dir.FullName, "VoiceWithoutBorders.slnx")))
            dir = dir.Parent ?? throw new DirectoryNotFoundException("repository root");
        return Directory.EnumerateFiles(Path.Combine(dir.FullName, "VoiceWithoutBorders"), "*.xaml", SearchOption.AllDirectories)
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                           && !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"));
    }

    [GeneratedRegex(@"\{(\d+)(?:[,:][^}]*)?\}")]
    private static partial Regex Placeholder();

    [GeneratedRegex(@"\{loc:Text (\w+)\}")]
    private static partial Regex XamlKey();

    // A visible-text attribute holding a word rather than a binding or markup extension.
    [GeneratedRegex(@"\s(?:Content|Header|Text|ToolTip|Title)=""[^{""]*[\p{L}]{3,}[^""]*""")]
    private static partial Regex XamlLiteral();
}
