using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using PadCloak.Core;

namespace PadCloak;

public partial class App : Application
{
    Mutex? _mutex;
    EventWaitHandle? _show;
    public static bool Demo { get; private set; }
    /// <summary>Démo avec manettes d'exemple, comme un tout premier lancement (essais).</summary>
    public static bool Sample { get; private set; }
    public static MemoryDriver? DemoDriver { get; private set; }
    /// <summary>Captures de présentation : mode démo, mais sans ses mentions.</summary>
    public static bool Staged { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        Demo = e.Args.Contains("--demo");
        // Relancé par une mise à jour : l'ancienne version doit d'abord avoir rendu la main.
        int after = Array.IndexOf(e.Args, "--after");
        if (after >= 0 && after + 1 < e.Args.Length && int.TryParse(e.Args[after + 1], out int pid))
            try { using var old = Process.GetProcessById(pid); old.WaitForExit(15000); } catch (ArgumentException) { } // déjà fermée
#if DEBUG
        // Essai de mise à jour avec un faux GitHub sur ce PC
        if (Environment.GetEnvironmentVariable("PADCLOAK_MAJ") is { Length: > 0 } fake) { Updater.Enabled = true; Updater.Api = fake + "latest.json"; Updater.Prefix = fake; }
#endif
        if (!Demo)
        {
            _mutex = new Mutex(true, @"Local\PadCloak", out bool first);
            _show = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\PadCloak.Show");
            if (!first) { _show.Set(); Shutdown(); return; }
        }

        Updater.Clean(Environment.ProcessPath!);
        // Portable : les réglages restent à côté de l'exe, jamais dans le profil Windows.
        var folder = Path.Combine(Path.GetDirectoryName(Environment.ProcessPath)!, "Reglages");
        ConfigStore store;
        Lang.Init(null);
        try
        {
            // La toute première version écrivait dans le profil Windows.
            if (!Demo) ConfigStore.Migrate(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PadCloak"), folder);
            store = new ConfigStore(Demo ? null : folder);
            Lang.Init(store.Data.Language);
        }
        catch (Exception x) when (x is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(Lang.T($"PadCloak ne peut pas écrire ses réglages dans :\n{folder}\n\nDéplace PadCloak.exe dans un dossier où tu as le droit d'écrire.",
                $"PadCloak can't write its settings to:\n{folder}\n\nMove PadCloak.exe to a folder you can write to."), "PadCloak");
            Shutdown(1); return;
        }
        Theme.Apply(store.Data.Light);
        IHideDriver driver = Demo ? DemoDriver = new MemoryDriver() : new HidHideDriver();
        Func<List<DeviceGroup>>? scan = null;
#if DEBUG
        if (Demo && e.Args.Contains("--sample")) { Sample = true; scan = () => PadCloak.MainWindow.SampleDevices().Append(new DeviceGroup("copie", "Xbox 360", "045E:028E", DeviceKind.Gamepad, true, true, new[] { @"HID\EXEMPLE\COPIE" }, Array.Empty<string>())).ToList(); }
        int readme = Array.IndexOf(e.Args, "--readme");
        if (Demo && readme >= 0)
        {
            Staged = true; scan = PadCloak.MainWindow.SampleDevices;
            DemoDriver!.State = new DriverState(true, false, PadCloak.MainWindow.SampleDevices()[0].AllNodes.ToList(), new List<string>());
        }
#endif
        var engine = new Engine(driver, store, scan, self: AppPaths.ToNt(Environment.ProcessPath!));
        var win = new MainWindow(engine);
        DispatcherUnhandledException += (_, x) => { x.Handled = true; win.Notify(Lang.T("Erreur : ", "Error: ") + x.Exception.Message); };
        // Windows s'éteint pendant un jeu : on remet les réglages d'avant.
        SessionEnding += (_, _) => engine.Shutdown();
        Exit += (_, _) => engine.Shutdown();

        if (_show != null)
            ThreadPool.RegisterWaitForSingleObject(_show, (_, _) => Dispatcher.BeginInvoke(win.ShowFromTray), null, -1, false);
#if DEBUG
        if (Staged) { win.CaptureReadme(e.Args[readme + 1]); return; }
        int shot = Array.IndexOf(e.Args, "--screenshots");
        if (shot >= 0) { win.CapturePages(e.Args[shot + 1]); return; }
#endif
        if (!e.Args.Contains("--tray")) { win.Show(); win.AnnounceUpdate(); }
    }
}
