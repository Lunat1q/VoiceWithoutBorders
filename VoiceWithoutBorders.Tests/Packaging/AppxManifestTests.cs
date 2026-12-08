using System.IO;
using System.Xml.Linq;
using FluentAssertions;
using VoiceWithoutBorders.Infrastructure.Interop;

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

    [Fact]
    public void Logos_AllExist()
    {
        var images = Path.Combine(AppContext.BaseDirectory, "Images");
        foreach (var logo in new[] { "StoreLogo", "Square150x150Logo", "Square44x44Logo", "Wide310x150Logo" })
            File.Exists(Path.Combine(images, $"{logo}.scale-100.png")).Should().BeTrue(logo);
    }
}
