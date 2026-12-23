using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace PadCloak.Core;

/// <summary>Conversion C:\… ↔ \Device\HarddiskVolumeN\…, le format que compare le pilote.</summary>
public static class AppPaths
{
    /// <summary>Résout aussi les liens et jonctions, que le pilote ne suit pas. Null si le fichier est inaccessible ou sur le réseau.</summary>
    public static string? ToNt(string file)
    {
        using var h = Native.CreateFileW(file, 0, 7, IntPtr.Zero, 3, 0, IntPtr.Zero);
        if (h.IsInvalid) return null;
        var sb = new StringBuilder(32768);
        uint n = Native.GetFinalPathNameByHandleW(h, sb, (uint)sb.Capacity, 2);
        if (n == 0 || n >= sb.Capacity) return null;
        var p = sb.ToString();
        return p.StartsWith(@"\Device\Mup\", StringComparison.OrdinalIgnoreCase) ? null : p;
    }

    public static string ToDos(string nt)
    {
        foreach (var drive in Environment.GetLogicalDrives())
        {
            var sb = new StringBuilder(1024);
            if (Native.QueryDosDeviceW(drive.TrimEnd('\\'), sb, (uint)sb.Capacity) == 0) continue;
            if (nt.StartsWith(sb + "\\", StringComparison.OrdinalIgnoreCase)) return drive + nt[(sb.Length + 1)..];
        }
        return nt;
    }

    public static string? OfProcess(int pid)
    {
        var h = Native.OpenProcess(0x1000, false, pid);
        if (h == IntPtr.Zero) return null;
        try
        {
            var sb = new StringBuilder(32768);
            uint size = (uint)sb.Capacity;
            return Native.QueryFullProcessImageNameW(h, 0, sb, ref size) ? sb.ToString() : null;
        }
        finally { Native.CloseHandle(h); }
    }

    public static bool IsRunning(string exe)
    {
        var list = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exe));
        try
        {
            // Un jeu protégé peut refuser de donner son chemin : le nom suffit alors.
            return list.Any(p => OfProcess(p.Id) is not { } path || path.Equals(exe, StringComparison.OrdinalIgnoreCase));
        }
        finally { foreach (var p in list) p.Dispose(); }
    }

    /// <summary>Remet la fenêtre d'un jeu déjà ouvert devant les autres.</summary>
    public static void BringToFront(string exe)
    {
        foreach (var p in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exe)))
            using (p)
            {
                if (OfProcess(p.Id) is { } path && !path.Equals(exe, StringComparison.OrdinalIgnoreCase)) continue;
                IntPtr w;
                try { w = p.MainWindowHandle; } catch (InvalidOperationException) { continue; } // vient de se fermer
                if (w == IntPtr.Zero) continue;
                if (Native.IsIconic(w)) Native.ShowWindow(w, 9);
                Native.SetForegroundWindow(w);
                return;
            }
    }

    public static List<(string Title, string Path)> RunningApps()
    {
        var win = Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\";
        var found = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in Process.GetProcesses())
            using (p)
            {
                if (OfProcess(p.Id) is not { } path || path.StartsWith(win, StringComparison.OrdinalIgnoreCase)) continue;
                string title = "";
                try { title = p.MainWindowTitle; } catch (InvalidOperationException) { }
                if (!found.TryGetValue(path, out var old) || old.Length == 0) found[path] = title;
            }
        return found.Select(kv => (kv.Value, kv.Key)).OrderBy(x => x.Value.Length == 0).ThenBy(x => Path.GetFileName(x.Key)).ToList();
    }
}
