namespace VoiceWithoutBorders.Localization;

/// <param name="Code">Culture name as the resource satellites use it ("" follows Windows).</param>
/// <param name="Name">Shown in the language list, in that language so anyone can find their own.</param>
public sealed record LanguageOption(string Code, string Name);
