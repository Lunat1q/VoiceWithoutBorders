using System.Globalization;
using System.Runtime.CompilerServices;
using VoiceWithoutBorders.Localization;

namespace VoiceWithoutBorders.Tests;

internal static class TestCulture
{
    /// <summary>Tests assert on English messages, whatever the display language of the machine running them.</summary>
#pragma warning disable CA2255 // a test assembly is exactly where a module initializer belongs
    [ModuleInitializer]
#pragma warning restore CA2255
    internal static void UseEnglish() => Strings.Culture = CultureInfo.GetCultureInfo("en");
}
