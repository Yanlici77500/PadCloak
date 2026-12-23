using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace PadCloak.Core;

/// <summary>Installe HidHide avec winget, l'outil de Windows : fichier officiel, contrôlé par winget avant de s'ouvrir.</summary>
public static class HidHideSetup
{
    public const string Page = "https://github.com/nefarius/HidHide/releases/latest";
    const string Service = @"SYSTEM\CurrentControlSet\Services\HidHide";

    /// <summary>Vrai dès la fin de l'installation, même si le pilote attend encore un redémarrage. Remplaçable pour les tests.</summary>
    public static Func<bool> IsInstalled { get; set; } = () => { using var k = Registry.LocalMachine.OpenSubKey(Service); return k != null; };

    /// <summary>Chemin de winget, ou null sur un Windows qui ne l'a pas.</summary>
    public static string? Winget() => (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries)
        .Append(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WindowsApps"))
        .Where(Path.IsPathFullyQualified).Select(d => Path.Combine(d.Trim(), "winget.exe")).FirstOrDefault(File.Exists);

    /// <summary>
    /// Ce que tape la fenêtre du terminal. --interactive montre l'installeur de HidHide : en silencieux, il pourrait redémarrer le PC sans prévenir.
    /// La réussite se lit dans le registre, car winget renvoie aussi une erreur quand il faut juste redémarrer.
    /// </summary>
    public static string Script(string winget) => "chcp 65001 >nul & title HidHide & echo "
        + Lang.T("PadCloak installe HidHide. Suis les étapes et accepte la demande de Windows.", "PadCloak is installing HidHide. Follow the steps and accept the Windows prompt.")
        + $" & echo. & \"{winget}\" install --id Nefarius.HidHide -e --source winget --interactive & echo. & reg query \"HKLM\\{Service}\" >nul 2>&1 && echo "
        + Lang.T("HidHide est installé. Redémarre le PC pour finir.", "HidHide is installed. Restart the PC to finish.") + " || echo "
        + Lang.T("HidHide n'est pas installé. Réessaie, ou utilise « Page de téléchargement » dans PadCloak.", "HidHide is not installed. Try again, or use “Download page” in PadCloak.")
        + " & echo. & pause";

    /// <summary>Null si winget manque : il faut alors ouvrir la page de téléchargement.</summary>
    public static Process? Start() => Winget() is not { } w ? null
        : Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"), "/d /c " + Script(w)) { UseShellExecute = true, WorkingDirectory = Environment.SystemDirectory });
}
