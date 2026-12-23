using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace PadCloak.Core;

public enum ReconnectResult { Ok, Cancelled, NotBack, Failed }

/// <summary>
/// Reconnecter une manette sans la débrancher. DÉSACTIVÉ : essayé trois fois sur une Xbox Series filaire (23/12/2026),
/// la manette disparaît et ne revient qu'une fois rebranchée, alors que Windows répond « OK » :
/// pnputil /restart-device sur la manette, coupure du port USB par le hub, pnputil sur le parent du nœud HID.
/// </summary>
public static class Reconnector
{
    /// <summary>Ne passer à true qu'avec une méthode validée sur une vraie manette ; false cache le bouton.</summary>
    public static readonly bool Ready = false;

    public static ReconnectResult Restart(DeviceGroup d)
    {
        if (!d.CanReconnect || d.Root.Contains('"')) return ReconnectResult.Failed;
        try
        {
            using var p = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "pnputil.exe"), $"/restart-device \"{d.Root}\"")
                { UseShellExecute = true, Verb = "runas", WindowStyle = ProcessWindowStyle.Hidden });
            if (p == null || !p.WaitForExit(30000) || p.ExitCode != 0) return ReconnectResult.Failed;
        }
        catch (Win32Exception e) { return e.NativeErrorCode == 1223 ? ReconnectResult.Cancelled : ReconnectResult.Failed; }
        // Le « OK » de pnputil ne prouve rien : on attend de revoir vraiment la manette.
        for (int i = 0; i < 15; i++)
        {
            Thread.Sleep(1000);
            if (IsBack(d, DeviceScanner.Scan().FirstOrDefault(x => x.Key == d.Key))) return ReconnectResult.Ok;
        }
        return ReconnectResult.NotBack;
    }

    public static bool IsBack(DeviceGroup before, DeviceGroup? now) => now is { Present: true } && now.Arrived != before.Arrived;
}
