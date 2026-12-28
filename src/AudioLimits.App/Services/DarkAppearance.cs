using Microsoft.Win32;
using OpenAppearance;

namespace AudioLimits.App.Services;

internal static class DarkAppearance
{
    private const string LocalPath = @"Software\AudioLimits\Appearance";
    internal static event Action? Changed;

    internal static int LocalChoice()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(LocalPath);
            return key?.GetValue("DarkVariant") is int choice && choice is 1 or 2 ? choice : 0;
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return 0;
        }
    }

    internal static bool UseBlack(bool dark, bool highContrast, bool shared, int choice) =>
        OpenAppearancePreferences.UseBlack(dark, highContrast, shared,
            choice switch { 1 => false, 2 => true, _ => (bool?)null });

    internal static void SetLocal(int choice)
    {
        using var key = Registry.CurrentUser.CreateSubKey(LocalPath);
        key.SetValue("DarkVariant", choice, RegistryValueKind.DWord);
        Changed?.Invoke();
    }

    internal static void SetShared(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(OpenAppearancePreferences.Path);
        WriteValue(key, enabled);
        Changed?.Invoke();
    }

    internal static void WriteValue(RegistryKey key, bool enabled)
    {
        const string schemaName = "SchemaVersion";

        if (!key.GetValueNames().Contains(schemaName, StringComparer.OrdinalIgnoreCase))
            key.SetValue(schemaName, 1, RegistryValueKind.DWord);
        else if (key.GetValueKind(schemaName) != RegistryValueKind.DWord || key.GetValue(schemaName) is not 1)
            throw new InvalidOperationException("The shared appearance preferences use an unsupported schema version.");

        key.SetValue(OpenAppearancePreferences.Name, enabled ? 1 : 0, RegistryValueKind.DWord);
    }
}
