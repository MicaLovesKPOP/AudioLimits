using Microsoft.Win32;
using OpenAppearance;
using Xunit;

namespace AudioLimits.Core.Tests;

public class SharedRefreshTests
{
    [Fact]
    public async Task WatchBeforeFirstWriteAndAcrossDeletion()
    {
        if (!OperatingSystem.IsWindows()) return;
        var parent = @"Software\OpenAppearanceTest-" + System.Guid.NewGuid();
        var path = parent + @"\Shared";
        using var updates = new SemaphoreSlim(0);
        async Task Expect(bool expected)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            while (true)
            {
                await updates.WaitAsync(timeout.Token);
                using var key = Registry.CurrentUser.OpenSubKey(path);
                if (OpenAppearancePreferences.ReadValue(key) == expected) return;
            }
        }

        try
        {
            using var watcher = new PreferenceWatcher(() => updates.Release(), path);
            await Expect(false);
            Assert.Null(Registry.CurrentUser.OpenSubKey(path));
            for (int i = 0; i < 2; i++)
            {
                using (var key = Registry.CurrentUser.CreateSubKey(path))
                    key.SetValue(OpenAppearancePreferences.Name, 1, RegistryValueKind.DWord);
                await Expect(true);
                Registry.CurrentUser.DeleteSubKey(path);
                await Expect(false);
            }
        }
        finally { Registry.CurrentUser.DeleteSubKeyTree(parent, false); }
    }
}
