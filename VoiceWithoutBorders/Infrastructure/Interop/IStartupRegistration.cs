namespace VoiceWithoutBorders.Infrastructure.Interop;

/// <summary>Whether Windows starts the app when the user signs in.</summary>
public interface IStartupRegistration
{
    Task<bool> IsEnabledAsync();

    /// <summary>Enabling again rewrites the entry, so it follows the exe when a portable copy moves.</summary>
    Task SetEnabledAsync(bool enabled);
}
