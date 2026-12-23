using System;
using System.IO;

namespace PadCloak.Core;

/// <summary>Raccourcis Windows, créés seulement à la demande.</summary>
public static class Shortcuts
{
    public static string Desktop => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "PadCloak.lnk");
    public static string StartMenu => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "PadCloak.lnk");

    public static void Set(string link, string exe, bool on)
    {
        if (!on) { File.Delete(link); return; }
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")!)!;
        dynamic s = shell.CreateShortcut(link);
        s.TargetPath = exe; s.WorkingDirectory = Path.GetDirectoryName(exe); s.Save();
    }
}
