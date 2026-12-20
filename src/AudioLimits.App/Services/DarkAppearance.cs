using Microsoft.Win32;
using OpenAppearance;
using System.Runtime.InteropServices;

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
        var message = RegisterWindowMessage("OpenAppearance.PreferencesChanged.v1");
        if (message != 0) PostMessage(new IntPtr(0xffff), message, IntPtr.Zero, IntPtr.Zero);
        Changed?.Invoke();
    }

    internal static void WriteValue(RegistryKey key, bool enabled)
    {
        if (key.GetValue("SchemaVersion") == null)
            key.SetValue("SchemaVersion", 1, RegistryValueKind.DWord);
        key.SetValue(OpenAppearancePreferences.Name, enabled ? 1 : 0, RegistryValueKind.DWord);
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern uint RegisterWindowMessage(string name);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool PostMessage(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam);
}
