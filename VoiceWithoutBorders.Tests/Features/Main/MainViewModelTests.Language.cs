using FluentAssertions;
using Moq;
using VoiceWithoutBorders.Features.Settings;

namespace VoiceWithoutBorders.Tests.Features.Main;

// General tab: the UI language.
public partial class MainViewModelTests
{
    [Fact]
    public void Languages_StartWithFollowingWindows_ThenEachLanguageInItsOwnScript()
    {
        var vm = Create();

        vm.Languages.Select(o => o.Code).Should().Equal("", "en", "ar", "zh-Hans", "fr", "ru", "es");
        vm.Languages[0].Name.Should().Be("Same as Windows");
        vm.Languages.Should().Contain(o => o.Code == "ru" && o.Name == "Русский");
    }

    [Fact]
    public void Language_IsLoadedAndSaved()
    {
        _store.Setup(s => s.Load()).Returns(new AppSettings { SharedKey = "0123456789abcdef", Language = "fr" });
        var vm = Create();
        vm.Language.Should().Be("fr");

        vm.Language = "ar";

        _store.Verify(s => s.Save(It.Is<AppSettings>(saved => saved.Language == "ar")));
    }

    [Fact]
    public void Language_DefaultsToFollowingWindows()
    {
        new AppSettings().Language.Should().BeEmpty();
    }
}
