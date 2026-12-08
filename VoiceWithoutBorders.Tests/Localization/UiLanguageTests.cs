using System.Globalization;
using FluentAssertions;
using VoiceWithoutBorders.Localization;

namespace VoiceWithoutBorders.Tests.Localization;

public class UiLanguageTests
{
    private static CultureInfo C(string name) => CultureInfo.GetCultureInfo(name);

    [Fact]
    public void Supported_AreTheSixUnLanguages_EnglishFirst()
    {
        UiLanguage.Supported.Select(o => o.Code).Should().Equal("en", "ar", "zh-Hans", "fr", "ru", "es");
    }

    [Theory]
    [InlineData("fr-CA", "fr")]
    [InlineData("ar-EG", "ar")]
    [InlineData("zh-CN", "zh-Hans")]
    [InlineData("es-MX", "es")]
    [InlineData("ru-RU", "ru")]
    [InlineData("en-GB", "en")]
    public void FollowingWindows_PicksItsLanguage(string windows, string expected)
    {
        UiLanguage.Resolve("", C(windows)).Name.Should().Be(expected);
    }

    [Theory]
    [InlineData("he-IL")] // right to left, but untranslated: no mirrored layout around English text
    [InlineData("de-DE")]
    [InlineData("zh-TW")] // Traditional Chinese readers get English rather than Simplified
    public void WindowsLanguageWithoutTranslation_FallsBackToEnglish(string windows)
    {
        var culture = UiLanguage.Resolve(null, C(windows));

        culture.Name.Should().Be("en");
        culture.TextInfo.IsRightToLeft.Should().BeFalse();
    }

    [Fact]
    public void ChosenLanguage_BeatsWindows()
    {
        UiLanguage.Resolve("ru", C("fr-FR")).Name.Should().Be("ru");
    }

    [Theory]
    [InlineData("de")]
    [InlineData("not a culture")]
    public void UnsupportedOrHandEditedChoice_FollowsWindows(string chosen)
    {
        UiLanguage.Resolve(chosen, C("es-ES")).Name.Should().Be("es");
    }
}
