using Microsoft.Win32;
using OpenAppearance;
using Xunit;

namespace AudioLimits.Core.Tests;

public class OpenAppearanceTests
{
    [Fact]
    public void OnlyDwordOneEnablesTheRequest()
    {
        if (!OperatingSystem.IsWindows()) return;
        var path = @"Software\OpenAppearanceTest-" + System.Guid.NewGuid();
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(path);
            Assert.False(OpenAppearancePreferences.ReadValue(key));
            foreach (var value in new object[] { 0, 1, 2, 16, "1", 1L })
            {
                key.SetValue(OpenAppearancePreferences.Name, value,
                    value is long ? RegistryValueKind.QWord :
                    value is int ? RegistryValueKind.DWord : RegistryValueKind.String);
                Assert.Equal(value is int n && n == 1, OpenAppearancePreferences.ReadValue(key));
            }
        }
        finally { Registry.CurrentUser.DeleteSubKey(path, false); }
    }

    [Fact]
    public void PalettePrecedence()
    {
        foreach (var dark in new[] { false, true })
        foreach (var high in new[] { false, true })
        foreach (var shared in new[] { false, true })
        foreach (var local in new bool?[] { null, false, true })
        {
            var expected = dark && !high && (local.HasValue ? local.Value : shared);
            Assert.Equal(expected, OpenAppearancePreferences.UseBlack(dark, high, shared, local));
            Assert.Equal(expected, AudioLimits.App.Services.DarkAppearance.UseBlack(
                dark, high, shared, local switch { true => 2, false => 1, null => 0 }));
        }
    }
}
