// CC0 · Open Appearance Preferences v1 · Windows desktop
using System;
using Microsoft.Win32;

namespace OpenAppearance;

internal static class OpenAppearancePreferences
{
    internal const string Path = @"Software\OpenAppearance\Preferences";
    internal const string Name = "PreferTrueBlackInDarkMode";

    internal static bool Read()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(Path);
            return ReadValue(key);
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException
                                   or System.Security.SecurityException)
        {
            return false;
        }
    }

    internal static bool ReadValue(RegistryKey? key) =>
        key?.GetValue(Name, null, RegistryValueOptions.DoNotExpandEnvironmentNames) is int value
        && value == 1;

    // Pass the resolved mode, including any app mode setting.
    internal static bool UseBlack(bool dark, bool protectedPalette, bool shared, bool? local = null) =>
        dark && !protectedPalette && (local ?? shared);
}
