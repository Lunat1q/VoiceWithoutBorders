using System.IO;
using System.Xml.Linq;
using FluentAssertions;
using VoiceWithoutBorders.Infrastructure.Interop;
using VoiceWithoutBorders.Localization;

namespace VoiceWithoutBorders.Tests.Packaging;

public class AppxManifestTests
{
    private static readonly XNamespace Foundation = "http://schemas.microsoft.com/appx/manifest/foundation/windows10";
    private static readonly XNamespace Desktop = "http://schemas.microsoft.com/appx/manifest/desktop/windows10";

    private static readonly XDocument Manifest = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "AppxManifest.xml"));

    [Fact]
    public void StartupTask_MatchesTheAppsTaskIdAndStartsOff()
    {
        var task = Manifest.Descendants(Desktop + "StartupTask").Single();

        task.Attribute("TaskId")!.Value.Should().Be(PackagedStartupRegistration.TaskId);
        task.Attribute("Enabled")!.Value.Should().Be("false", "Windows must not start the app until the user ticks the box");
    }

    [Fact]
    public void Version_IsThePlaceholderTheBuildScriptReplaces()
    {
        Manifest.Root!.Element(Foundation + "Identity")!.Attribute("Version")!.Value.Should().Be("0.0.0.0");
    }

    /// <summary>The Store lists the package's languages: the app's, English (the default) first.</summary>
    [Fact]
    public void Languages_AreTheAppsLanguages_EachWithADescription()
    {
        var languages = Manifest.Descendants(Foundation + "Resource").Select(r => r.Attribute("Language")!.Value).ToList();
        var expected = UiLanguage.Supported.Select(o => o.Code == "en" ? "en-us" : o.Code.ToLowerInvariant());

        languages.Should().Equal(expected);
        foreach (var language in languages)
        {
            var resw = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Strings", language, "Resources.resw"));
            resw.Descendants("data").Single(d => d.Attribute("name")!.Value == "Description").Element("value")!.Value
                .Should().NotBeNullOrWhiteSpace(language);
        }
    }

    [Fact]
    public void Logos_AllExist()
    {
        var images = Path.Combine(AppContext.BaseDirectory, "Images");
        foreach (var logo in new[] { "StoreLogo", "Square150x150Logo", "Square44x44Logo", "Wide310x150Logo" })
            File.Exists(Path.Combine(images, $"{logo}.scale-100.png")).Should().BeTrue(logo);
    }
}
