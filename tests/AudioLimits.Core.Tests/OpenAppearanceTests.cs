using AudioLimits.App.Services;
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

    [Theory]
    [InlineData(0, RegistryValueKind.DWord)]
    [InlineData(2, RegistryValueKind.DWord)]
    [InlineData("1", RegistryValueKind.String)]
    [InlineData(1L, RegistryValueKind.QWord)]
    public void WriteRejectsUnsupportedSchema(object version, RegistryValueKind kind)
    {
        if (!OperatingSystem.IsWindows()) return;
        var path = @"Software\OpenAppearanceTest-" + System.Guid.NewGuid();
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(path);
            key.SetValue("schemaVersion", version, kind);
            key.SetValue("FuturePreference", "keep");

            Assert.Throws<InvalidOperationException>(() => DarkAppearance.WriteValue(key, true));
            Assert.Null(key.GetValue(OpenAppearancePreferences.Name));

            key.SetValue(OpenAppearancePreferences.Name, 1, RegistryValueKind.DWord);
            Assert.Throws<InvalidOperationException>(() => DarkAppearance.WriteValue(key, false));
            Assert.True(OpenAppearancePreferences.ReadValue(key));
            Assert.Equal(RegistryValueKind.DWord, key.GetValueKind(OpenAppearancePreferences.Name));
            Assert.Equal(version, key.GetValue("SchemaVersion"));
            Assert.Equal(kind, key.GetValueKind("SchemaVersion"));
            Assert.Equal("keep", key.GetValue("FuturePreference"));
        }
        finally { Registry.CurrentUser.DeleteSubKey(path, false); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WriteSupportsVersionlessAndV1Keys(bool hasVersion)
    {
        if (!OperatingSystem.IsWindows()) return;
        var path = @"Software\OpenAppearanceTest-" + System.Guid.NewGuid();
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(path);
            key.SetValue("OtherPreference", "keep");
            key.SetValue(OpenAppearancePreferences.Name, 1, RegistryValueKind.DWord);
            if (hasVersion)
                key.SetValue("SchemaVersion", 1, RegistryValueKind.DWord);
            Assert.True(OpenAppearancePreferences.ReadValue(key));

            DarkAppearance.WriteValue(key, false);
            Assert.Equal(0, key.GetValue(OpenAppearancePreferences.Name));
            Assert.False(OpenAppearancePreferences.ReadValue(key));

            DarkAppearance.WriteValue(key, true);
            Assert.Equal(RegistryValueKind.DWord, key.GetValueKind(OpenAppearancePreferences.Name));
            Assert.True(OpenAppearancePreferences.ReadValue(key));
            Assert.Equal(1, key.GetValue("SchemaVersion"));
            Assert.Equal(RegistryValueKind.DWord, key.GetValueKind("SchemaVersion"));
            Assert.Equal("keep", key.GetValue("OtherPreference"));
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
