using System.Runtime.InteropServices;

namespace VoiceWithoutBorders.Infrastructure.Interop;

/// <summary>Whether this copy runs from an MSIX package (the Microsoft Store build) rather than the installer or zip.</summary>
public static class PackageIdentity
{
    private const int AppModelErrorNoPackage = 15700;

    public static bool IsPackaged { get; } = HasPackage();

    private static bool HasPackage()
    {
        uint length = 0;
        // Packaged: ERROR_INSUFFICIENT_BUFFER, since no buffer was given.
        return GetCurrentPackageFullName(ref length, null) != AppModelErrorNoPackage;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetCurrentPackageFullName(ref uint packageFullNameLength, char[]? packageFullName);
}
