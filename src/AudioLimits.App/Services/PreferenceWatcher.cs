// CC0. Optional Windows desktop refresh support. One outstanding wait per reader.
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace OpenAppearance;

internal sealed class PreferenceWatcher : IDisposable
{
    private readonly object _gate = new();
    private readonly string _path;
    private readonly Action _refresh;
    private readonly AutoResetEvent _signal = new(false);
    private RegisteredWaitHandle? _wait;
    private RegistryKey? _key;
    private bool _disposed;

    // The callback runs on a worker and should queue a refresh on the UI dispatcher.
    internal PreferenceWatcher(Action refresh, string path = OpenAppearancePreferences.Path)
    {
        _path = path;
        _refresh = refresh;
        ThreadPool.QueueUserWorkItem(_ => Arm());
    }

    private void Arm()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _wait?.Unregister(null);
            _wait = null;
            _key?.Dispose();
            _key = null;
            try
            {
                // A reader must not create the setting. Watch direct child creation
                // on the nearest existing parent until the preference key exists.
                var path = _path;
                while ((_key = Registry.CurrentUser.OpenSubKey(path)) == null)
                {
                    int slash = path.LastIndexOf('\\');
                    if (slash < 0) return;
                    path = path.Substring(0, slash);
                }
                const uint names = 1, values = 4, threadAgnostic = 0x10000000;
                bool leaf = path == _path;
                _signal.Reset();
                if (RegNotifyChangeKeyValue(_key.Handle, false,
                    threadAgnostic | (leaf ? values : names), _signal.SafeWaitHandle, true) != 0)
                    return;
                _wait = ThreadPool.RegisterWaitForSingleObject(_signal,
                    (_, _) => Arm(), null, Timeout.Infinite, true);
                // Close the race between finding the parent and subscribing.
                if (!leaf)
                {
                    int next = _path.IndexOf('\\', path.Length + 1);
                    string child = next < 0 ? _path :
                        _path.Substring(0, next);
                    using var appeared = Registry.CurrentUser.OpenSubKey(child);
                    if (appeared != null) _signal.Set();
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                       or System.Security.SecurityException)
            {
                return; // Normal startup and theme refresh remain available.
            }
            _refresh();
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _disposed = true;
            _wait?.Unregister(null);
            _key?.Dispose();
            _signal.Dispose();
        }
    }

    [DllImport("advapi32.dll")]
    private static extern int RegNotifyChangeKeyValue(SafeRegistryHandle key, bool subtree,
        uint filter, SafeWaitHandle signal, bool asynchronous);
}
