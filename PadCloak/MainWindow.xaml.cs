using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using PadCloak.Core;

namespace PadCloak;

public sealed record DeviceRow(DeviceGroup Group, string Name, string Glyph, string Status, Brush StatusBrush, Brush IconBrush, bool Hidden, bool Sticky, Visibility StickyVisible, bool CanEdit, Visibility ReplugVisible, Visibility KeepVisible)
{
    public string KeepName => Lang.T($"Garder seulement {Name}", $"Keep only {Name}");
    public string ToggleText => Hidden ? Lang.T("Masquée", "Hidden") : Lang.T("Visible", "Visible");
    public string ReplugText { get; } = ReplugHint();
    public static string ReplugHint() =>
        Lang.T("Pour que ça marche, éteins la manette puis rallume-la, ou débranche-la puis rebranche-la.", "For this to work, turn the controller off and on again, or unplug it and plug it back in.");
    public string RenameName => Lang.T($"Renommer {Name}", $"Rename {Name}");
    public string ToggleName => Lang.T($"Masquer {Name}", $"Hide {Name}");
}
public sealed record AppRow(string Nt, string Name, string Path, Visibility MissingVisible, bool IsSelf)
{
    public Visibility SelfVisible => IsSelf ? Visibility.Visible : Visibility.Collapsed;
    public Visibility RemoveVisible => IsSelf ? Visibility.Collapsed : Visibility.Visible;
    public string RemoveName => Lang.T($"Retirer {Name}", $"Remove {Name}"); }
public sealed record ProfileRow(string Id, string Name, string Detail, bool Enabled, string Note, Brush NoteBrush, Visibility FixVisible)
{
    public Visibility NoteVisible => Note.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
    public string EnabledName => Lang.T($"Activation automatique de {Name}", $"Turn {Name} on automatically");
}

public partial class MainWindow : Window
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    [DllImport("user32", SetLastError = true)] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint vk);
    [DllImport("user32")] static extern bool UnregisterHotKey(IntPtr h, int id);

    readonly Engine _engine;
    readonly Tray _tray;
    readonly DispatcherTimer _toast = new() { Interval = TimeSpan.FromSeconds(6) };
    readonly DispatcherTimer _replug = new() { Interval = TimeSpan.FromMilliseconds(800) };
    readonly DispatcherTimer _pads = new() { Interval = TimeSpan.FromMilliseconds(33) };
    readonly DispatcherTimer _tick = new() { Interval = TimeSpan.FromSeconds(1.5) };
    readonly string _version;
    readonly HidPadReader _hid = new();
    readonly DeviceGroup?[] _hidPads = new DeviceGroup?[4];
    DateTime _nextHid, _nextDouble, _nextBattery;
    readonly BatteryWatch _battery = new();
    DoubleHint? _double;
    PadView[] _views = Array.Empty<PadView>();
    bool _quitting, _ticking;
    readonly ReplugTracker _replugs = new();
    int _renderVersion;
    PendingLaunch? _pending;
    UpdateInfo? _update;
    DateTime _nextUpdateCheck;
    bool _installing, _hidHideInstalled;
    (string? Id, DateTime At) _launched;

    public MainWindow(Engine engine)
    {
        _engine = engine;
        InitializeComponent();
        // Le numéro vient de <Version> dans PadCloak.csproj : un seul endroit à changer.
        _version = typeof(App).Assembly.GetName().Version!.ToString(2);
        Title = "PadCloak " + _version;
        BuildPads();
        _tray = new Tray(ShowFromTray, () => _ = Do(() => _engine.SetActive(!_engine.State.Active)), Quit);
        _engine.Changed += () => _ = RenderAsync();
        _toast.Tick += (_, _) => { _toast.Stop(); Toast.Visibility = Visibility.Collapsed; };
        _replug.Tick += (_, _) => { _replug.Stop(); _ = Do(() => { _engine.Refresh(); return true; }); };
        _pads.Tick += (_, _) =>
        {
            var slots = Enumerable.Range(0, 4).Select(XInput.Read).ToArray();
            if (DateTime.UtcNow >= _nextHid) { _nextHid = DateTime.UtcNow.AddSeconds(2); SyncHid(slots); }
            ShowPads(slots.Concat(_hidPads.Select(d => d == null ? null : _hid.Read(d.Key)?.State)).ToArray());
        };
        _tick.Tick += async (_, _) =>
        {
            if (_ticking) return;
            _ticking = true;
            // Pilote pris par la fenêtre HidHide : on réessaie tout seul.
            try { await Task.Run(() => { if (_engine.Status != DriverStatus.Ok) _engine.Refresh(false, true); _engine.Tick(); }); }
            finally { _ticking = false; }
            if (DateTime.UtcNow >= _nextDouble)
            {
                _nextDouble = DateTime.UtcNow.AddSeconds(5);
                var hint = await Task.Run(() => DoublePad.Find(_engine));
                if (hint == null ? _double != null : !hint.SameAs(_double)) { _double = hint; Render(); }
            }
            if (_engine.Config.BatteryAlert && DateTime.UtcNow >= _nextBattery) { _nextBattery = DateTime.UtcNow.AddSeconds(60); await CheckBatteries(); }
            if (_engine.Config.CheckUpdates && DateTime.UtcNow >= _nextUpdateCheck) await CheckUpdate(false);
            // HidHide vient d'être installé ou enlevé : l'état du pilote, lui, n'a pas encore changé.
            if (_engine.Status == DriverStatus.Missing && HidHideSetup.IsInstalled() != _hidHideInstalled) Render();
        };
        Activated += (_, _) => { if (_engine.Status == DriverStatus.Ok) _ = Do(() => { _engine.Refresh(false); return true; }); };
        Closing += OnClosing;

        var src = HwndSource.FromHwnd(new WindowInteropHelper(this).EnsureHandle());
        src.AddHook(Hook);
        Theme.TitleBar(this);
        if (_engine.Config.Hotkey) ApplyHotkey();
        LoadSettings();
        _tick.Start();
        _ = Do(() => { _engine.Refresh(); return true; });
    }

    IntPtr Hook(IntPtr h, int msg, IntPtr w, IntPtr l, ref bool handled)
    {
        if (msg == 0x0219) { _replug.Stop(); _replug.Start(); } // appareil branché ou débranché
        if (msg == 0x0312 && _engine.Status == DriverStatus.Ok) _ = HotkeyAsync();
        return IntPtr.Zero;
    }

    async Task HotkeyAsync()
    {
        bool on = !_engine.State.Active;
        if (await Do(() => _engine.SetActive(on)) && !IsVisible) _tray.Balloon((on ? Lang.T("Masquage activé.", "Hiding is on.") : Lang.T("Masquage coupé.", "Hiding is off."))
            + (_engine.Devices.Any(d => d.IsGaming && d.Present && !d.Virtual && d.IsHiddenIn(_engine.State.Hidden))
                ? Lang.T(" Pour que ça marche, débranche puis rebranche ta manette.", " For this to work, unplug your controller and plug it back in.") : ""));
    }

    /// <summary>Exécute hors du fil de l'interface et explique les échecs.</summary>
    async Task<bool> Do(Func<bool> action)
    {
        bool ok = await Task.Run(action);
        if (!ok) Notify(_engine.Status switch
        {
            DriverStatus.Busy => Lang.T("Changement non appliqué : le pilote est occupé. Ferme la fenêtre de HidHide et réessaie.", "Change not applied: the driver is busy. Close the HidHide window and try again."),
            DriverStatus.Missing => Lang.T("Changement non appliqué : le pilote HidHide est introuvable.", "Change not applied: the HidHide driver was not found."),
            _ => Lang.T("Changement non appliqué. ", "Change not applied. ") + _engine.Error,
        });
        return ok;
    }

    public void Notify(string text)
    {
        ToastText.Text = text; Toast.Visibility = Visibility.Visible;
        _toast.Stop(); _toast.Start();
    }

    void BuildPads()
    {
        PadGrid.Children.Clear();
        _views = Enumerable.Range(0, 8).Select(i => new PadView(i, _engine, Identify)).ToArray();
        foreach (var v in _views) PadGrid.Children.Add(v);
    }

    void ShowPads(PadState?[] states)
    {
        int count = states.Count(s => s != null), n = 0;
        for (int i = 0; i < _views.Length; i++)
        {
            var state = i < states.Length ? states[i] : null;
            _views[i].Number = state != null && count > 1 ? ++n : 0; _views[i].Update(state);
        }
        PadGrid.Columns = count > 1 ? 2 : 1;
        PadsEmpty.Visibility = count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>Lit directement les manettes que XInput ne montre pas. Chacune garde sa place tant qu'elle est là.</summary>
    void SyncHid(PadState?[] slots)
    {
        var shown = Enumerable.Range(0, 4).Where(i => slots[i] != null).Select(i => Identify(i).Key).ToHashSet();
        var wanted = _engine.Devices.Where(d => HidPads.Supports(d) && !shown.Contains(d.Key)).ToList();
        for (int i = 0; i < 4; i++) _hidPads[i] = wanted.FirstOrDefault(d => d.Key == _hidPads[i]?.Key);
        foreach (var d in wanted.Where(d => _hidPads.All(p => p?.Key != d.Key))) { int free = Array.IndexOf(_hidPads, null); if (free < 0) break; _hidPads[free] = d; }
        _hid.Sync(_hidPads.OfType<DeviceGroup>().ToList());
    }

    /// <summary>Le pourcentage de Windows s'il existe, sinon le niveau donné par XInput.</summary>
    async Task CheckBatteries()
    {
        bool Known(DeviceGroup d) => d.IsGaming && d.Present && !d.Virtual && d.Battery != null;
        // Windows ne prévient pas quand le pourcentage change : on relit.
        if (_engine.Devices.Any(Known)) { await Task.Run(() => _engine.Refresh(true, true)); Render(); }
        var pads = _engine.Devices.Where(Known).Select(d => (d.Key, Name: _engine.NameOf(d), Low: BatteryWatch.IsLow(d.Battery, null))).ToList();
        foreach (var i in Enumerable.Range(0, 4))
            if (XInput.Level(i) is { } level && Identify(i) is var pad && pads.All(p => p.Key != pad.Key)) pads.Add((pad.Key, pad.Name, BatteryWatch.IsLow(null, level)));
        foreach (var (key, name, low) in pads)
            if (_battery.Tell(key, low)) TellBattery(name);
    }

    void TellBattery(string name)
    {
        var text = Lang.T($"Batterie faible : {name}. Pense à la recharger.", $"Low battery: {name}. Time to recharge it.");
        if (IsActive) Notify(text); else _tray.Balloon(text);
    }

    PadInfo Identify(int slot)
    {
        if (slot >= 4)
            return _hidPads[slot - 4] is not { } h ? new("", "", PadDesign.Xbox)
                : new(h.Key, _engine.NameOf(h), PadIdentity.Design(h.Model), h.Battery is { } b ? Lang.T($"batterie {b} %", $"battery {b}%") : "", _hid.Read(h.Key)?.Rough == true);
        var model = XInput.Model(slot); var d = PadIdentity.Pick(model, _engine.Devices);
        return new(d?.Key ?? model ?? "", d != null ? _engine.NameOf(d) : DeviceScanner.KnownName(model ?? "") ?? Lang.T("Manette Xbox", "Xbox controller"), PadIdentity.Design(d?.Model ?? model));
    }

    /// <summary>Une seule fois après une mise à jour, jamais au tout premier lancement.</summary>
    public void AnnounceUpdate()
    {
        if (_engine.Config.LastVersion == null && !_engine.Config.GuideSeen && (!App.Demo || App.Sample)) Dispatcher.BeginInvoke(() => OnGuide(this, new RoutedEventArgs()));
        if (_engine.Config.LastVersion == _version) return;
        if (_engine.Config.Original != null) Notify(Lang.T($"PadCloak {_version} est installé. Tout est expliqué dans « Nouveautés ».", $"PadCloak {_version} is installed. See “What's new” for details."));
        _engine.Config.LastVersion = _version; _engine.SaveConfig();
    }

    // --- Affichage ---

    async Task RenderAsync()
    {
        int version = Interlocked.Increment(ref _renderVersion);
        await Dispatcher.InvokeAsync(() => { if (version == _renderVersion) { Render(); CheckReplugs(); } });
    }

    Brush Res(string k) => (Brush)FindResource(k);

    /// <summary>Ne recrée la liste que si elle a changé, pour garder le focus clavier.</summary>
    static void Set<T>(ItemsControl c, List<T> rows) { if (c.ItemsSource is not List<T> old || !old.SequenceEqual(rows)) c.ItemsSource = rows; }

    void Render()
    {
        var s = _engine.State; bool ok = _engine.Status == DriverStatus.Ok;
        var active = _engine.ActiveProfile;

        ActiveSwitch.IsChecked = s.Active; ActiveSwitch.IsEnabled = ok;
        int hidden = _engine.Devices.Count(d => d.IsGaming && d.Present && d.IsHiddenIn(s.Hidden));
        DevicesSub.Text = !ok ? Lang.T("Réglages du pilote indisponibles pour le moment.", "Driver settings are unavailable right now.") : active != null ? Lang.T($"Profil en cours : {active.Name}", $"Active profile: {active.Name}")
            : !s.Active ? Lang.T("Le masquage est coupé : les jeux voient tout.", "Hiding is off: games see everything.") : hidden == 0 ? Lang.T("Aucune manette branchée n'est masquée.", "No connected controller is hidden.") : hidden == 1 ? Lang.T("1 manette masquée aux jeux.", "1 controller hidden from games.") : Lang.T($"{hidden} manettes masquées aux jeux.", $"{hidden} controllers hidden from games.");
        bool all = ShowAll.IsChecked == true;
        Set(DeviceList, _engine.Devices.Where(d => all || (d.IsGaming && d.Present)).Select(d => Row(d, s, ok)).ToList());

        AppsTitle.Text = s.Inverse ? Lang.T("Applis bloquées", "Blocked apps") : Lang.T("Applis autorisées", "Allowed apps");
        AppsSub.Text = s.Inverse ? Lang.T("Mode inversé : seules ces applis ne voient pas les manettes masquées.", "Inverse mode: only these apps can't see hidden controllers.") : Lang.T("Ces applis voient les manettes masquées. Ajoute ici ton remappeur (DS4Windows, reWASD…) ou un jeu qui doit garder l'accès direct.", "These apps can see hidden controllers. Add your remapper (DS4Windows, reWASD…) or a game that needs direct access.");
        Set(AppList, s.Apps.Select(a => { var p = AppPaths.ToDos(a); return new AppRow(a, Path.GetFileName(p), p, File.Exists(p) ? Visibility.Collapsed : Visibility.Visible, a.Equals(_engine.Self, StringComparison.OrdinalIgnoreCase)); }).OrderBy(a => a.IsSelf).ThenBy(a => a.Name).ToList());
        var needs = ok ? _engine.Devices.Where(d => _replugs.Needs(d, s)).ToList() : new List<DeviceGroup>();
        AppsReplugText.Text = DeviceRow.ReplugHint();
        AppsReplug.Visibility = needs.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        AppsEmpty.Visibility = ok && !s.Apps.Any(a => !a.Equals(_engine.Self, StringComparison.OrdinalIgnoreCase)) ? Visibility.Visible : Visibility.Collapsed;

        Set(ProfileList, _engine.Config.Profiles.Select(p =>
        {
            bool allowed = ok && _engine.Conflict(p) != null;
            var note = allowed ? Lang.T("Ce jeu est dans les applis autorisées : il voit quand même les manettes masquées.", "This game is in the allowed apps, so it still sees hidden controllers.") : active?.Id == p.Id ? Lang.T("En cours", "Active") : !File.Exists(p.Exe) ? Lang.T("Fichier du jeu introuvable.", "Game file not found.") : "";
            return new ProfileRow(p.Id, p.Name, p.Devices.Count == 0 ? Lang.T("Aucune manette masquée", "No controllers hidden") : Lang.T("Masque : ", "Hides: ") + string.Join(", ", p.Devices.Select(_engine.NameOf)) + (p.Apps.Count == 0 ? "" : Lang.T("  ·  Autorise : ", "  ·  Allows: ") + string.Join(", ", p.Apps.Select(Path.GetFileNameWithoutExtension))), p.Enabled, note,
                active?.Id == p.Id && !allowed ? Res("Accent") : Res("Warm"), allowed ? Visibility.Visible : Visibility.Collapsed);
        }).ToList());
        ProfilesEmpty.Visibility = _engine.Config.Profiles.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        DoubleCard.Visibility = _double != null ? Visibility.Visible : Visibility.Collapsed;
        if (_double is { } dbl)
        {
            var names = string.Join(", ", dbl.Pads.Select(_engine.NameOf));
            DoubleText.Text = Lang.T($"{dbl.Tool} crée une copie de ta manette, mais la vraie est encore visible : {names}. Un jeu peut donc en voir deux. PadCloak peut cacher la vraie à tout le monde, sauf à {dbl.Tool}.", $"{dbl.Tool} creates a copy of your controller, but the real one is still visible: {names}. A game may therefore see two. PadCloak can hide the real one from everything except {dbl.Tool}.");
        }
        Set(NewsList, News.Rows());
        LangText.Text = Lang.Instance.Name; VersionText.Text = Lang.T($"Version {_version}", $"Version {_version}");
        if (_update is { } u && UpdateBtn.IsEnabled) UpdateText.Text = Lang.T($"PadCloak {u.Version.ToString(2)} est disponible.", $"PadCloak {u.Version.ToString(2)} is available.");
        ThemeIcon.Text = Theme.Light ? "\uE708" : "\uE706"; ThemeText.Text = Theme.Light ? Lang.T("Thème sombre", "Dark theme") : Lang.T("Thème clair", "Light theme");
        var desk = Path.GetPathRoot(Shortcuts.Desktop)!.TrimEnd('\\'); var menu = Path.GetPathRoot(Shortcuts.StartMenu)!.TrimEnd('\\');
        ShortcutInfo.Text = Lang.T($"Chaque raccourci est un tout petit fichier : Bureau sur {desk}, menu Démarrer sur {menu}.", $"Each shortcut is a tiny file: desktop on {desk}, Start menu on {menu}.");
        SetInverse.IsChecked = s.Inverse; SetInverse.IsEnabled = ok;
        int orphans = ok ? _engine.Orphans().Count : 0;
        OrphanBtn.Content = Lang.T($"Nettoyer {orphans} ancien(s) appareil(s)", $"Clean up {orphans} old device(s)"); OrphanBtn.Visibility = orphans > 0 ? Visibility.Visible : Visibility.Collapsed;
        OriginalBtn.IsEnabled = ok && _engine.Config.Original != null;
        UndoBtn.IsEnabled = ok && _engine.CanUndo;

        bool missing = _engine.Status == DriverStatus.Missing, installed = _hidHideInstalled = HidHideSetup.IsInstalled();
        (string Title, string Text) banner = _engine.Status switch
        {
            DriverStatus.Missing when _installing => (Lang.T("Installation de HidHide en cours", "Installing HidHide"), Lang.T("Suis les étapes dans les fenêtres qui s'ouvrent. Enregistre ton travail : il faudra redémarrer le PC à la fin.", "Follow the steps in the windows that open. Save your work: the PC will need a restart at the end.")),
            DriverStatus.Missing when installed => (Lang.T("Redémarre le PC pour finir", "Restart the PC to finish"), Lang.T("HidHide est installé, mais il ne se met en marche qu'après un redémarrage. Si ce message revient ensuite, réinstalle-le.", "HidHide is installed, but it only starts working after a restart. If this message comes back afterwards, reinstall it.")),
            DriverStatus.Missing => (Lang.T("Il manque HidHide", "HidHide is missing"), Lang.T("HidHide est le petit pilote gratuit qui masque les manettes. Sans lui, PadCloak ne peut rien masquer. Installe-le une seule fois, redémarre le PC et garde-le : tu n'auras pas besoin d'ouvrir son appli.", "HidHide is the small free driver that hides controllers. Without it, PadCloak can't hide anything. Install it once, restart the PC, and keep it: you won't need to open its app.")),
            DriverStatus.Busy => ("", Lang.T("Une autre appli occupe le pilote, sans doute la fenêtre de HidHide. Ferme-la : PadCloak reprendra tout seul.", "Another app is using the driver, probably the HidHide window. Close it and PadCloak will carry on by itself.")),
            DriverStatus.Error => ("", Lang.T("Le pilote HidHide a répondu par une erreur : ", "The HidHide driver returned an error: ") + _engine.Error),
            _ => ("", App.Demo && !App.Staged ? Lang.T("Mode démo : rien n'est réellement masqué.", "Demo mode: nothing is really hidden.") : ""),
        };
        Banner.Visibility = banner.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        BannerTitle.Text = banner.Title; BannerText.Text = banner.Text;
        BannerTitle.Visibility = missing ? Visibility.Visible : Visibility.Collapsed;
        BannerButtons.Visibility = missing && !_installing ? Visibility.Visible : Visibility.Collapsed;
        InstallBtn.Style = (Style)FindResource(installed ? typeof(Button) : "Primary");
        InstallBtn.Content = installed ? Lang.T("Réinstaller HidHide", "Reinstall HidHide") : Lang.T("Installer HidHide", "Install HidHide");
        HidHideInfo.Text = !missing ? Lang.T("Installé. Garde-le : c'est lui qui masque les manettes, PadCloak ne marche pas sans. Tu n'as pas besoin d'ouvrir son appli. Pilote gratuit de Nefarius Software Solutions.", "Installed. Keep it: it is what hides the controllers, and PadCloak doesn't work without it. You don't need to open its app. Free driver by Nefarius Software Solutions.")
            : installed ? Lang.T("Installé, en attente d'un redémarrage du PC.", "Installed, waiting for a PC restart.") : Lang.T("Pas installé. Clique sur « Installer HidHide » en haut de la fenêtre.", "Not installed. Click “Install HidHide” at the top of the window.");
        _tray.Update(s.Active, ok, active?.Name);
    }

    DeviceRow Row(DeviceGroup d, DriverState s, bool ok)
    {
        bool inList = ok && d.IsHiddenIn(s.Hidden);
        bool hidden = inList;
        var (text, brush) = !d.Present ? (inList ? Lang.T("Débranchée. Sera masquée au branchement.", "Unplugged. Will be hidden when plugged in.") : Lang.T("Débranchée", "Unplugged"), "Dim")
            : !ok ? (Lang.T("État inconnu : le pilote ne répond pas", "Unknown state: the driver is not responding"), "Dim")
            : inList && !s.Active ? (Lang.T("En pause : le masquage est coupé", "Paused: hiding is off"), "Warm")
            : inList && App.Demo && !App.Staged ? (Lang.T("Masquée (démo)", "Hidden (demo)"), "Accent")
            : inList && s.Inverse ? (Lang.T("Masquée aux applis de la liste", "Hidden from the apps in the list"), "Accent")
            : inList ? (Lang.T("Masquée aux jeux", "Hidden from games"), "Accent")
            : (Lang.T("Visible par tous les jeux", "Visible to all games"), "Dim");
        var glyph = d.Kind switch { DeviceKind.Gamepad => "\uE7FC", DeviceKind.KeyboardMouse => "\uE765", DeviceKind.Audio => "\uE95B", _ => "\uE772" };
        bool replug = ok && _replugs.Needs(d, s);
        bool sticky = _engine.Config.StickyModels.Contains(d.Model);
        if (d.Battery is { } battery) text += Lang.T($"  ·  Batterie {battery} %", $"  ·  Battery {battery}%");
        return new(d, _engine.NameOf(d) + (d.Virtual ? Lang.T(" (virtuelle)", " (virtual)") : ""), glyph, text, Res(brush), hidden ? Res("Accent") : Res("Dim"), hidden, sticky,
            inList && d.IsGaming && !d.Virtual && d.Model.Length > 0 ? Visibility.Visible : Visibility.Collapsed, ok, replug ? Visibility.Visible : Visibility.Collapsed,
            ok && _engine.CanKeepOnly(d) ? Visibility.Visible : Visibility.Collapsed);
    }

    void OnNav(object sender, RoutedEventArgs e)
    {
        if (PageSettings == null) return; // pendant InitializeComponent
        foreach (var (nav, page) in new (RadioButton, UIElement)[] { (NavDevices, PageDevices), (NavApps, PageApps), (NavProfiles, PageProfiles), (NavTest, PageTest), (NavNews, PageNews), (NavSettings, PageSettings) })
            page.Visibility = nav.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (NavTest.IsChecked == true) _pads.Start(); else { _pads.Stop(); _hid.Dispose(); _nextHid = default; }
    }

    // --- Manettes ---

    static T Item<T>(object sender) => (T)((FrameworkElement)sender).DataContext;

    async void OnActive(object sender, RoutedEventArgs e) { bool on = ActiveSwitch.IsChecked == true; await Do(() => _engine.SetActive(on)); Render(); }

    async void OnHide(object sender, RoutedEventArgs e)
    {
        var row = Item<DeviceRow>(sender); var box = (CheckBox)sender; bool hide = box.IsChecked == true;
        if (hide && !row.Group.IsGaming && !Ask(Lang.T($"« {row.Name} » n'est pas une manette. Ses touches spéciales ou son logiciel peuvent ne plus marcher tant qu'il est masqué. Le masquer quand même ?", $"“{row.Name}” is not a controller. Its special keys or software may stop working while it is hidden. Hide it anyway?"))) { box.IsChecked = row.Hidden; return; }
        if (await Do(() => _engine.SetHidden(row.Group, hide))) { if (row.Group.IsGaming && row.Group.Present && !row.Group.Virtual) TellReplug(); }
        else box.IsChecked = row.Hidden;
    }

    async void OnKeepOnly(object sender, RoutedEventArgs e) { var d = Item<DeviceRow>(sender).Group; if (await Do(() => _engine.KeepOnly(d))) TellReplug(); }

    void TellReplug() => Notify(Lang.T("Pour que ça marche, reconnecte la manette comme indiqué en orange. Si le jeu est ouvert, redémarre-le aussi.",
        "For this to work, reconnect the controller as shown in orange. If the game is open, restart it too."));

    /// <summary>Une manette branchée est masquée en ce moment : changer les applis change donc qui la voit.</summary>
    bool PadHidden => _engine.State.Active && _engine.Devices.Any(d => d.IsGaming && d.Present && !d.Virtual && d.IsHiddenIn(_engine.State.Hidden));

    // --- Guide, manette en double, signalement ---

    async void OnGuide(object sender, RoutedEventArgs e)
    {
        var d = new GuideDialog(this, _engine, () => OnInstallHidHide(this, new RoutedEventArgs()));
        bool done = d.ShowDialog() == true;
        _engine.Config.GuideSeen = true; _engine.SaveConfig();
        if (done && d.Pads.Count + d.Files.Count > 0) await HideFor(d.Pads, d.Files);
    }

    async void OnFixDouble(object sender, RoutedEventArgs e)
    {
        if (_double is not { } hint) return;
        var pads = hint.Pads;
        if (pads.Count > 1)
        {
            var d = PickDialog.Pads(this, _engine, pads);
            if (d.ShowDialog() != true) return;
            pads = new[] { (DeviceGroup)d.Selected! };
        }
        if (await HideFor(pads, hint.Apps)) { _double = null; Render(); }
    }

    void OnIgnoreDouble(object sender, RoutedEventArgs e) { _engine.Config.IgnoreDouble = true; _engine.SaveConfig(); _double = null; Render(); }

    async Task<bool> HideFor(IReadOnlyList<DeviceGroup> pads, IReadOnlyList<string> files)
    {
        var bad = new List<string>();
        if (!await Do(() => _engine.HideFor(pads, files, out bad))) return false;
        if (bad.Count > 0) Notify(Lang.T($"Impossible d'ajouter (introuvable ou sur le réseau) : {string.Join(", ", bad.Select(Path.GetFileName))}", $"Couldn't add (not found or on the network): {string.Join(", ", bad.Select(Path.GetFileName))}"));
        else if (PadHidden) TellReplug();
        return true;
    }

    async void OnReport(object sender, RoutedEventArgs e)
    {
        var needs = Needs();
        var text = await Task.Run(() => Report.Text(_engine, needs, _version));
        Process.Start(new ProcessStartInfo(Report.Url(text)) { UseShellExecute = true })?.Dispose();
        Notify(Lang.T("Relis le message sur la page GitHub avant de l'envoyer : il sera public. Il faut un compte GitHub, c'est gratuit.", "Read the message on the GitHub page before you send it: it will be public. You need a GitHub account, which is free."));
    }

    void OnRename(object sender, RoutedEventArgs e)
    {
        var g = Item<DeviceRow>(sender).Group;
        var d = new RenameDialog(this, _engine.NameOf(g), g.Name);
        if (d.ShowDialog() == true) _engine.Rename(g, d.Value);
    }

    void OnSticky(object sender, RoutedEventArgs e) => _engine.SetSticky(Item<DeviceRow>(sender).Group, ((CheckBox)sender).IsChecked == true);
    void OnShowAll(object sender, RoutedEventArgs e) => Render();
    async void OnUndo(object sender, RoutedEventArgs e) => await Do(_engine.Undo);

    // --- Applis ---

    async Task AddApps(IEnumerable<string> files)
    {
        var list = files.ToList(); if (list.Count == 0) return;
        var bad = await Task.Run(() => _engine.AddApps(list));
        if (bad.Count > 0) Notify(Lang.T("Impossible d'ajouter (introuvable ou sur le réseau) : ", "Couldn't add (not found or on the network): ") + string.Join(", ", bad.Select(Path.GetFileName)));
        else if (_engine.Status != DriverStatus.Ok) await Do(() => false);
        else if (PadHidden) TellReplug();
    }

    async void OnBrowseApp(object sender, RoutedEventArgs e)
    {
        var d = new OpenFileDialog { Filter = "Applications|*.exe", Multiselect = true };
        if (d.ShowDialog(this) == true) await AddApps(d.FileNames);
    }

    async void OnPickApp(object sender, RoutedEventArgs e) { var d = PickDialog.Apps(this); if (d.ShowDialog() == true) await AddApps(new[] { (string)d.Selected! }); }
    async void OnRemoveApp(object sender, RoutedEventArgs e) { var a = Item<AppRow>(sender); if (await Do(() => _engine.RemoveApp(a.Nt)) && PadHidden) TellReplug(); }

    async void OnDrop(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is not string[] files) return;
        var exe = files.Where(f => f.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)).ToList();
        if (exe.Count == 0) { Notify(Lang.T("Glisse un fichier .exe (pas un raccourci).", "Drop an .exe file (not a shortcut).")); return; }
        NavApps.IsChecked = true; await AddApps(exe);
    }

    // --- Profils ---

    Profile? Find(object sender) => _engine.Config.Profiles.FirstOrDefault(p => p.Id == Item<ProfileRow>(sender).Id);

    async void Edit(Profile? p)
    {
        var d = new ProfileDialog(this, p, _engine);
        if (d.ShowDialog() == true) await Task.Run(() => _engine.SaveProfile(d.Result));
    }

    void OnLibrary(object sender, RoutedEventArgs e)
    {
        var d = PickDialog.Library(this);
        if (d.ShowDialog() != true || d.Selected is not Game g) return;
        // Déjà un profil pour ce jeu : on l'ouvre plutôt que d'en créer un second.
        Edit(_engine.Config.Profiles.FirstOrDefault(p => p.Exe.Equals(g.Exe, StringComparison.OrdinalIgnoreCase)) ?? new Profile { Name = g.Name, Exe = g.Exe, Launch = g.Launch });
    }

    async void OnFix(object sender, RoutedEventArgs e)
    {
        if (Find(sender) is not { } p || _engine.Conflict(p) is not { } nt) return;
        var pads = string.Join(", ", p.Devices.Select(_engine.NameOf));
        if (Ask(Lang.T($"Retirer « {p.Name} » des applis autorisées ?\n\nLe jeu ne verra plus : {pads}. Il te faut donc une autre manette ou un remappeur pour jouer.",
                $"Remove “{p.Name}” from the allowed apps?\n\nThe game will no longer see: {pads}. You will need another controller or a remapper to play."))
            && await Do(() => _engine.RemoveApp(nt))) TellReplug();
    }

    void OnNewProfile(object sender, RoutedEventArgs e) => Edit(null);
    void OnEditProfile(object sender, RoutedEventArgs e) { if (Find(sender) is { } p) Edit(p); }
    async void OnDeleteProfile(object sender, RoutedEventArgs e) { if (Find(sender) is { } p && Ask(Lang.T($"Supprimer le profil « {p.Name} » ?", $"Delete the profile “{p.Name}”?"))) await Task.Run(() => _engine.DeleteProfile(p.Id)); }

    async void OnProfileEnabled(object sender, RoutedEventArgs e)
    {
        if (Find(sender) is not { } p) return;
        p.Enabled = ((CheckBox)sender).IsChecked == true;
        await Task.Run(() => _engine.SaveProfile(p));
    }

    async void OnPlay(object sender, RoutedEventArgs e) { if (Find(sender) is { } p) await Play(p); }

    /// <summary>Masque, puis lance le jeu, ou attend d'abord que les manettes concernées soient rebranchées.</summary>
    async Task Play(Profile p)
    {
        SetPending(null);
        if (await AlreadyOpen(p)) return;
        if (!await Do(() => _engine.Prepare(p, TimeSpan.FromMinutes(10)))) return;
        var pads = _engine.Devices.Where(d => _replugs.Needs(d, _engine.State)).ToList();
        if (pads.Count == 0) await Launch(p); else SetPending(new PendingLaunch(p, pads));
    }

    /// <summary>Jeu déjà ouvert, ou en train de s'ouvrir : on ne le lance pas une deuxième fois.</summary>
    async Task<bool> AlreadyOpen(Profile p)
    {
        if (!await Task.Run(() => _engine.IsRunning(p)))
        {
            if (_launched.Id != p.Id || DateTime.UtcNow - _launched.At > TimeSpan.FromSeconds(20)) return false;
            Notify(Lang.T($"« {p.Name} » est en train de s'ouvrir.", $"“{p.Name}” is starting."));
            return true;
        }
        if (_engine.ActiveProfile?.Id != p.Id && !await Do(() => _engine.Prepare(p, TimeSpan.Zero))) return true;
        var pads = _engine.Devices.Where(d => _replugs.Needs(d, _engine.State)).Select(_engine.NameOf).ToList();
        if (pads.Count > 0)
            Notify(Lang.T($"« {p.Name} » est déjà ouvert. Débranche puis rebranche {string.Join(", ", pads)}, et redémarre le jeu.", $"“{p.Name}” is already open. Unplug {string.Join(", ", pads)}, plug it back in, and restart the game."));
        else
        {
            Notify(Lang.T($"« {p.Name} » est déjà ouvert.", $"“{p.Name}” is already open."));
            AppPaths.BringToFront(p.Exe);
        }
        return true;
    }

    async Task Launch(Profile p)
    {
        if (await AlreadyOpen(p)) return;
        _launched = (p.Id, DateTime.UtcNow);
        // Délai large : certains jeux passent par un launcher avant de démarrer.
        if (!await Do(() => _engine.Prepare(p, TimeSpan.FromSeconds(90)))) { _launched = default; return; }
        try { Process.Start(p.HasStoreLaunch ? new ProcessStartInfo(p.Launch) { UseShellExecute = true } : new ProcessStartInfo(p.Exe) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(p.Exe)! })?.Dispose(); }
        catch (Win32Exception x)
        {
            _launched = default;
            await Task.Run(() => _engine.Prepare(p, TimeSpan.Zero)); // plus de délai : Tick remet les réglages
            Notify(Lang.T("Le jeu n'a pas démarré : ", "The game didn't start: ") + x.Message);
        }
    }

    void SetPending(PendingLaunch? w)
    {
        _pending = w;
        WaitBar.Visibility = w != null ? Visibility.Visible : Visibility.Collapsed;
        if (w == null) return;
        Toast.Visibility = Visibility.Collapsed;
        ShowWait(w);
    }

    void ShowWait(PendingLaunch w)
    {
        // Les noms viennent du dernier balayage : ils suivent la langue et les changements de nom.
        var names = string.Join(", ", w.Pads.Select(p => _engine.NameOf(_engine.Devices.FirstOrDefault(d => d.Key == p.Key) ?? p)));
        WaitText.Text = Lang.T($"Débranche {names}, puis rebranche-la sur la même prise. « {w.Profile.Name} » se lancera tout seul.", $"Unplug {names}, then plug it back into the same port. “{w.Profile.Name}” will start by itself.");
    }

    async void OnPlayNow(object sender, RoutedEventArgs e) { if (_pending is not { } w) return; SetPending(null); await Launch(w.Profile); }

    async void OnCancelPlay(object sender, RoutedEventArgs e)
    {
        if (_pending is not { } w) return;
        SetPending(null);
        await Task.Run(() => _engine.Prepare(w.Profile, TimeSpan.Zero)); // Tick remet les réglages
    }

    /// <summary>Après chaque changement : dit « C'est bon » au retour d'une manette et lance le jeu qui l'attendait.</summary>
    void CheckReplugs()
    {
        if (_engine.Status != DriverStatus.Ok) return;
        var s = _engine.State;
        foreach (var d in _replugs.TakeDone(_engine.Devices, s))
        {
            var name = _engine.NameOf(d);
            var text = !s.Active || !d.IsHiddenIn(s.Hidden) ? Lang.T($"C'est bon : « {name} » est rebranchée et visible par les jeux.", $"All good: “{name}” is plugged back in and visible to games.")
                : !s.Inverse ? Lang.T($"C'est bon : « {name} » est rebranchée et masquée aux jeux.", $"All good: “{name}” is plugged back in and hidden from games.")
                : Lang.T($"C'est bon : « {name} » est rebranchée, le changement est pris en compte.", $"All good: “{name}” is plugged back in and the change is applied.");
            Notify(text);
            if (!IsActive) _tray.Balloon(text);
        }
        if (_pending is not { } w) return;
        if (_engine.ActiveProfile?.Id != w.Profile.Id) { SetPending(null); Notify(Lang.T($"Lancement de « {w.Profile.Name} » annulé.", $"“{w.Profile.Name}” was not started.")); }
        // On repasse par Play : si la manette est revenue avec d'autres nœuds, il faut encore attendre.
        else if (w.Ready(_engine.Devices)) _ = Play(w.Profile);
        else ShowWait(w);
    }

    void OnWhy(object sender, RoutedEventArgs e) => new WhyDialog(this, Diagnose, () => OnReport(this, new RoutedEventArgs())).ShowDialog();

    HashSet<string> Needs() => _engine.Devices.Where(d => _replugs.Needs(d, _engine.State)).Select(d => d.Key).ToHashSet();

    async Task<List<Finding>> Diagnose()
    {
        await Task.Run(() => _engine.Refresh());
        var needs = Needs();
        return await Task.Run(() => Diagnosis.Run(_engine, needs));
    }

    // --- Mises à jour ---

    /// <param name="asked">L'utilisateur a cliqué : il attend une réponse, même s'il n'y a rien.</param>
    async Task CheckUpdate(bool asked)
    {
        _nextUpdateCheck = DateTime.UtcNow.AddDays(1);
        if (!Updater.Enabled) return;
        try
        {
            _update = await Updater.Check(typeof(App).Assembly.GetName().Version!);
            if (_update == null) { if (asked) Notify(Lang.T("Tu as déjà la dernière version.", "You already have the latest version.")); return; }
            UpdateBar.Visibility = Visibility.Visible; Render();
        }
        catch (Exception x) when (x is HttpRequestException or TaskCanceledException or JsonException)
        {
            if (asked) Notify(Lang.T("Impossible de vérifier. Regarde ta connexion Internet et réessaie plus tard.", "Couldn't check. Look at your Internet connection and try again later."));
        }
    }

    async void OnCheckUpdate(object sender, RoutedEventArgs e) => await CheckUpdate(true);
    void OnUpdateLater(object sender, RoutedEventArgs e) => UpdateBar.Visibility = Visibility.Collapsed;

    async void OnUpdate(object sender, RoutedEventArgs e)
    {
        if (_update is not { } u) return;
        var exe = Environment.ProcessPath!;
        UpdateBtn.IsEnabled = LaterBtn.IsEnabled = false;
        UpdateText.Text = Lang.T("Téléchargement… PadCloak va redémarrer tout seul.", "Downloading… PadCloak will restart by itself.");
        try
        {
            var staged = await Updater.Download(u, exe);
            await Task.Run(() => Updater.Install(staged, exe));
            Process.Start(new ProcessStartInfo(exe, $"--after {Environment.ProcessId}" + (App.Demo ? " --demo" : "")) { UseShellExecute = false })?.Dispose();
            Quit();
        }
        catch (Exception x) when (x is HttpRequestException or TaskCanceledException or IOException or UnauthorizedAccessException or InvalidDataException or Win32Exception)
        {
            UpdateBtn.IsEnabled = LaterBtn.IsEnabled = true; Render();
            Notify(Lang.T("Mise à jour impossible, ta version n'a pas changé : ", "Couldn't update, your version is unchanged: ") + x.Message);
        }
    }

    // --- Réglages ---

    void LoadSettings()
    {
        UpdateCard.Visibility = Updater.Enabled ? Visibility.Visible : Visibility.Collapsed; SetUpdates.IsChecked = _engine.Config.CheckUpdates;
        SetTray.IsChecked = _engine.Config.CloseToTray; SetHotkey.IsChecked = _engine.Config.Hotkey; SetBattery.IsChecked = _engine.Config.BatteryAlert;
        using var k = Registry.CurrentUser.OpenSubKey(RunKey);
        SetAutostart.IsChecked = k?.GetValue("PadCloak") is string v && v.Contains(Environment.ProcessPath!, StringComparison.OrdinalIgnoreCase);
        SetAutostart.IsEnabled = !App.Demo;
        SetDesktop.IsChecked = File.Exists(Shortcuts.Desktop); SetStartMenu.IsChecked = File.Exists(Shortcuts.StartMenu);
        SetDesktop.IsEnabled = SetStartMenu.IsEnabled = !App.Demo;
    }

    void OnAutostart(object sender, RoutedEventArgs e)
    {
        using var k = Registry.CurrentUser.CreateSubKey(RunKey);
        if (SetAutostart.IsChecked == true) k.SetValue("PadCloak", $"\"{Environment.ProcessPath}\" --tray"); else k.DeleteValue("PadCloak", false);
    }

    void OnShortcut(object sender, RoutedEventArgs e)
    {
        var box = (CheckBox)sender; bool on = box.IsChecked == true;
        try { Shortcuts.Set(sender == SetDesktop ? Shortcuts.Desktop : Shortcuts.StartMenu, Environment.ProcessPath!, on); }
        catch (Exception x) when (x is IOException or UnauthorizedAccessException or COMException)
        {
            box.IsChecked = !on; Notify(Lang.T("Raccourci non modifié : ", "Shortcut not changed: ") + x.Message);
        }
    }

    void OnTheme(object sender, RoutedEventArgs e)
    {
        Theme.Apply(!Theme.Light);
        _engine.Config.Light = Theme.Light; _engine.SaveConfig();
        BuildPads(); Render();
    }

    void OnLanguage(object sender, RoutedEventArgs e) => LanguageMenu().IsOpen = true;

    ContextMenu LanguageMenu()
    {
        var menu = new ContextMenu { PlacementTarget = LangBtn, Placement = System.Windows.Controls.Primitives.PlacementMode.Top };
        foreach (var (code, name) in Lang.All)
        {
            var item = new MenuItem { Header = name, IsChecked = code == Lang.Instance.Code };
            item.Click += (_, _) => SetLanguage(code);
            menu.Items.Add(item);
        }
        return menu;
    }

    async void SetLanguage(string code)
    {
        Lang.Instance.Code = code;
        _engine.Config.Language = code;
        Toast.Visibility = Visibility.Collapsed; // le message affiché est dans l'ancienne langue
        Render(); if (_pending != null) ShowWait(_pending);
        // Nouveau balayage : les noms des manettes changent aussi de langue.
        await Task.Run(() => { _engine.SaveConfig(); _engine.Refresh(); });
    }

    void OnSetting(object sender, RoutedEventArgs e)
    {
        _engine.Config.CheckUpdates = SetUpdates.IsChecked == true;
        _engine.Config.CloseToTray = SetTray.IsChecked == true;
        _engine.Config.Hotkey = SetHotkey.IsChecked == true;
        _engine.Config.BatteryAlert = SetBattery.IsChecked == true;
        if (sender == SetHotkey) ApplyHotkey();
        _engine.SaveConfig();
    }

    void ApplyHotkey()
    {
        if (App.Demo) return;
        var h = new WindowInteropHelper(this).Handle;
        UnregisterHotKey(h, 1);
        if (_engine.Config.Hotkey && !RegisterHotKey(h, 1, 0x4003, 0x48)) Notify(Lang.T("Ctrl + Alt + H est déjà pris par une autre appli.", "Ctrl + Alt + H is already used by another app."));
    }

    async void OnInverse(object sender, RoutedEventArgs e) { bool on = SetInverse.IsChecked == true; bool done = await Do(() => _engine.SetInverse(on)); Render(); if (done && PadHidden) TellReplug(); }
    async void OnOrphans(object sender, RoutedEventArgs e) => await Do(_engine.RemoveOrphans);
    async void OnOriginal(object sender, RoutedEventArgs e) { if (Ask(Lang.T("Remettre le pilote comme il était au premier lancement de PadCloak ?", "Put the driver back as it was when PadCloak first ran?"))) await Do(_engine.RestoreOriginal); }

    void OnExport(object sender, RoutedEventArgs e)
    {
        var d = new SaveFileDialog { Filter = Lang.T("Sauvegarde PadCloak", "PadCloak backup") + "|*.json", FileName = "padcloak.json" };
        if (d.ShowDialog(this) == true) { _engine.Export(d.FileName); Notify(Lang.T("Sauvegarde enregistrée.", "Backup saved.")); }
    }

    async void OnImport(object sender, RoutedEventArgs e)
    {
        var d = new OpenFileDialog { Filter = Lang.T("Sauvegarde PadCloak", "PadCloak backup") + "|*.json" };
        if (d.ShowDialog(this) != true || !Ask(Lang.T("Remplacer tes réglages et profils actuels par ceux de ce fichier ?", "Replace your current settings and profiles with the ones in this file?"))) return;
        if (await Do(() => _engine.Import(d.FileName))) Notify(Lang.T("Sauvegarde importée.", "Backup imported."));
    }

    async void OnInstallHidHide(object sender, RoutedEventArgs e)
    {
        try
        {
            using var p = HidHideSetup.Start();
            if (p == null) { Notify(Lang.T("Windows n'a pas l'outil d'installation automatique. Prends le fichier .exe sur la page qui s'ouvre.", "Windows doesn't have the automatic install tool. Get the .exe file from the page that opens.")); OnHidHidePage(sender, e); return; }
            _installing = true; Render();
            await p.WaitForExitAsync();
        }
        catch (Win32Exception x) { Notify(Lang.T("L'installation n'a pas démarré : ", "The installation didn't start: ") + x.Message); }
        finally { _installing = false; }
        await Task.Run(() => _engine.Refresh());
    }

    void OnHidHidePage(object sender, RoutedEventArgs e) => Process.Start(new ProcessStartInfo(HidHideSetup.Page) { UseShellExecute = true })?.Dispose();

    bool Ask(string q) => MessageBox.Show(this, q, "PadCloak", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;

    // --- Fenêtre ---

    public void ShowFromTray() { Show(); if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal; Activate(); }

    void OnClosing(object? sender, CancelEventArgs e)
    {
        if (_quitting) return;
        if (!_engine.Config.CloseToTray) { Dispatcher.BeginInvoke(Quit); return; }
        e.Cancel = true; NavDevices.IsChecked = true; Hide();
        if (_engine.Config.TrayHintShown) return;
        _engine.Config.TrayHintShown = true; _engine.SaveConfig();
        _tray.Balloon(Lang.T("PadCloak continue ici. Clic droit sur l'icône pour quitter.", "PadCloak keeps running here. Right-click the icon to quit."));
    }

    void Quit() { _quitting = true; _tick.Stop(); _pads.Stop(); _hid.Dispose(); _tray.Dispose(); Application.Current.Shutdown(); }

#if DEBUG
    public static List<DeviceGroup> SampleDevices() => new[] { "045E:0B12", "054C:0CE6" }.Select(m => new DeviceGroup(m, DeviceScanner.KnownName(m)!, m, DeviceKind.Gamepad, true, false, new[] { @"HID\EXEMPLE\" + m }, Array.Empty<string>())).ToList();

    /// <summary>Captures pour la page de présentation : manettes d'exemple, en double résolution, dans les deux langues.</summary>
    public async void CaptureReadme(string dir)
    {
        Directory.CreateDirectory(dir);
        ShowInTaskbar = false; ShowActivated = false; WindowStartupLocation = WindowStartupLocation.Manual; Left = -20000; Top = 0;
        Lang.Instance.Code = "fr";
        Show(); await Task.Delay(1500);
        _tick.Stop();
        async Task Shot(FrameworkElement el, string name)
        {
            await Task.Delay(400);
            var b = new System.Windows.Media.Imaging.RenderTargetBitmap((int)el.ActualWidth * 2, (int)el.ActualHeight * 2, 192, 192, PixelFormats.Pbgra32); b.Render(el);
            var enc = new System.Windows.Media.Imaging.PngBitmapEncoder(); enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(b));
            using var f = File.Create(Path.Combine(dir, name + ".png")); enc.Save(f);
        }
        ProfileDevice Dev(int i) => SampleDevices()[i] is var d ? new ProfileDevice { Key = d.Key, Name = d.Name, Model = d.Model, Nodes = d.AllNodes.ToList() } : null!;
        _engine.SaveProfile(new Profile { Name = "Rocket League", Exe = @"C:\Windows\notepad.exe", Enabled = false, Devices = { Dev(1) }, Apps = { @"C:\DS4Windows.exe" } });
        _engine.SaveProfile(new Profile { Name = "Fortnite", Exe = @"C:\Windows\explorer.exe", Enabled = false, Devices = { Dev(0) } });
        foreach (var l in new[] { "fr", "en" })
        {
            if (l == "en") { SetLanguage("en"); await Task.Delay(1200); }
            NavDevices.IsChecked = true; await Shot(Root, l + "-1");
            NavProfiles.IsChecked = true; SetPending(new PendingLaunch(_engine.Config.Profiles[0], new[] { _engine.Devices[1] })); await Shot(Root, l + "-2"); SetPending(null);
            // Contrôle visuel des nouveautés, avec les manettes d'exemple (images « x- », pas publiées)
            _nextDouble = DateTime.MaxValue; _double = new("DS4Windows", Array.Empty<string>(), _engine.Devices.Take(1).ToList()); NavDevices.IsChecked = true; Render(); await Shot(Root, "x-double-" + l); _double = null; Render();
            foreach (var (w, n) in new (Window, string)[] { (new GuideDialog(this, _engine, () => { }), "x-guide-"), (PickDialog.Pads(this, _engine, _engine.Devices), "x-choix-") })
            { w.WindowStartupLocation = WindowStartupLocation.Manual; w.Left = -20000; w.Top = 0; w.ShowActivated = false; w.Show(); await Task.Delay(800); await Shot((FrameworkElement)w.Content, n + l); w.Close(); }
            var menu = LanguageMenu(); menu.IsOpen = true; await Task.Delay(500); await Shot(menu, "x-langues-" + l); menu.IsOpen = false;
            NavSettings.IsChecked = true; await Shot(PageSettings, "x-reglages-" + l);
            NavTest.IsChecked = true; _pads.Stop();
            if (l == "fr") { SyncHid(new PadState?[4]); ShowPads(new PadState?[] { null, null, null, null, new PadState { LX = -30000, RT = 200, Buttons = 0x1000 | 1 }, null, null, null }); await Shot(Root, "x-playstation"); }
            if (l == "fr")
                foreach (var c in new[] { "it", "pl", "ru", "tr", "fr" })
                {
                    SetLanguage(c); await Task.Delay(700); NavDevices.IsChecked = true; await Shot(Root, "x-manettes-" + c);
                    NavTest.IsChecked = true; _pads.Stop();
                    var held = new PadState?[] { null, null, null, null, new PadState { LT = 255, Buttons = 0x1000 | 1 }, null, null, null };
                    ShowPads(held); _views[4].StartButtons(); ShowPads(held); await Shot(Root, "x-boutons-" + c);
                }
            PadGrid.Children.Clear();
            _views = Enumerable.Range(0, 4).Select(i => new PadView(i, _engine, _ => new("demo", DeviceScanner.KnownName("045E:0B12")!, PadDesign.Xbox))).ToArray();
            foreach (var v in _views) PadGrid.Children.Add(v);
            _engine.SaveDrift("demo", new DriftRecord { Date = DateTime.Today, Left = 2.4, Right = 2.8 });
            ShowPads(new PadState?[] { new PadState { LX = -24000, LY = 12000, RX = 14000, RY = -9000, RT = 160, Buttons = 0x1000 | 0x200 }, null, null, null }); await Shot(Root, l + "-3");
        }
        Quit();
    }

    /// <summary>Contrôle visuel : enregistre chaque page en PNG puis quitte.</summary>
    public async void CapturePages(string dir)
    {
        Directory.CreateDirectory(dir);
        ShowInTaskbar = false; ShowActivated = false; WindowStartupLocation = WindowStartupLocation.Manual; Left = -20000; Top = 0;
        Show(); await Task.Delay(2500);
        async Task Shot(FrameworkElement el, string name)
        {
            await Task.Delay(350);
            var b = new System.Windows.Media.Imaging.RenderTargetBitmap((int)el.ActualWidth, (int)el.ActualHeight, 96, 96, PixelFormats.Pbgra32); b.Render(el);
            var enc = new System.Windows.Media.Imaging.PngBitmapEncoder(); enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(b));
            using var f = File.Create(Path.Combine(dir, name + ".png")); enc.Save(f);
        }
        if (App.Demo)
        {
            var pad = _engine.Devices.FirstOrDefault(d => d.IsGaming && d.Present);
            if (pad != null) _engine.SetHidden(pad, true);
            _engine.AddApps(new[] { Environment.ProcessPath!, @"C:\Windows\notepad.exe" });
            _engine.SaveProfile(new Profile { Name = "Exemple", Apps = { Environment.ProcessPath! }, Exe = @"C:\Windows\notepad.exe", Enabled = false, Devices = pad == null ? new() : new() { new ProfileDevice { Key = pad.Key, Name = pad.Name, Model = pad.Model, Nodes = pad.AllNodes.ToList() } } });
        }
        var pads = _engine.Devices.Where(d => d.IsGaming && d.Present).Take(1).ToList();
        var drift = new[] { (2.4, 2.8), (3.1, 2.6), (4.8, 3.0), (7.9, 2.9), (13.6, 3.4) }.Select((v, i) => new DriftRecord { Date = DateTime.Today.AddMonths(i - 4), Left = v.Item1, Right = v.Item2 }).ToList();
        foreach (var l in new[] { "a-", "b-", "c-" })
        {
            SetLanguage(l == "b-" ? "en" : "fr"); await Task.Delay(1200);
            if (l == "c-") OnTheme(this, new RoutedEventArgs());
            NavDevices.IsChecked = true;
            await Shot(Root, l + "1-manettes");
            ShowAll.IsChecked = true; Render(); await Shot(Root, l + "1b-tout"); ShowAll.IsChecked = false;
            NavApps.IsChecked = true; await Shot(Root, l + "2-applis");
            NavProfiles.IsChecked = true; await Shot(Root, l + "3-profils");
            NavTest.IsChecked = true; await Shot(Root, l + "4-test");
            NavSettings.IsChecked = true; await Shot(Root, l + "5-reglages");
            NavNews.IsChecked = true; await Shot(Root, l + "8-nouveautes");
            if (_engine.Config.Profiles.FirstOrDefault() is { } wp && pads.Count > 0) { NavProfiles.IsChecked = true; SetPending(new PendingLaunch(wp, pads)); await Shot(Root, l + "10-attente"); SetPending(null); }
            foreach (var (d, name) in new (Window, string)[] { (new ProfileDialog(this, _engine.Config.Profiles.FirstOrDefault(), _engine), l + "6-profil"), (PickDialog.Library(this), l + "7-jeux"), (new RenameDialog(this, "Salon", "Manette"), l + "9-nom"), (new WhyDialog(this, Diagnose, () => { }), l + "11-pourquoi"), (new GuideDialog(this, _engine, () => { }), l + "12-guide"), (new DriftDialog(this, "Xbox", drift), l + "13-historique") })
            { d.WindowStartupLocation = WindowStartupLocation.Manual; d.Left = -20000; d.Top = 0; d.ShowActivated = false; d.Show(); await Task.Delay(1200); await Shot((FrameworkElement)d.Content, name); d.Close(); }
        }
        // Autres langues : les textes sont plus longs, surtout en allemand
        var pages = new[] { (NavDevices, "1"), (NavApps, "2"), (NavProfiles, "3"), (NavTest, "4"), (NavSettings, "5"), (NavNews, "8") };
        foreach (var l in Lang.All.Select(x => x.Code).Where(c => c is not ("fr" or "en")))
        {
            SetLanguage(l); await Task.Delay(1200); _double = new("DS4Windows", Array.Empty<string>(), pads); Render();
            foreach (var (nav, n) in pages) { nav.IsChecked = true; await Shot(Root, "g-" + l + "-" + n); }
            foreach (var (d, n) in new (Window, string)[] { (new GuideDialog(this, _engine, () => { }), "12"), (new WhyDialog(this, Diagnose, () => { }), "11") })
            { d.WindowStartupLocation = WindowStartupLocation.Manual; d.Left = -20000; d.Top = 0; d.ShowActivated = false; d.Show(); await Task.Delay(1000); await Shot((FrameworkElement)d.Content, "g-" + l + "-" + n); d.Close(); }
        }
        SetLanguage("fr"); await Task.Delay(1200); _double = new("DS4Windows", Array.Empty<string>(), pads); NavDevices.IsChecked = true; Render(); await Shot(Root, "g-fr-double"); _double = null;
        // Tous les dessins, au repos puis avec tout qui bouge
        OnTheme(this, new RoutedEventArgs()); NavTest.IsChecked = true; _pads.Stop();
        var busy = new PadState { Buttons = 0x1000 | 0x8000 | 1 | 8 | 0x100 | 0x80 | 0x10, LT = 140, RT = 255, LX = -32768, LY = 0, RX = 20000, RY = 24000 };
        var designs = Enum.GetValues<PadDesign>();
        foreach (var (from, name) in new[] { (0, "e-dessins-1"), (2, "e-dessins-2") })
        {
            PadGrid.Children.Clear();
            _views = Enumerable.Range(0, 4).Select(i => new PadView(i, _engine, _ => new(from + "-" + i, designs[from + i].ToString(), designs[from + i]))).ToArray();
            foreach (var v in _views) PadGrid.Children.Add(v);
            ShowPads(new PadState?[] { default(PadState), busy, busy, default(PadState) }); await Shot(Root, name);
            ShowPads(new PadState?[] { null, busy, null, null }); await Shot(Root, name + "-seul");
        }
        // Mesure du drift, avec une horloge simulée : deux passages pour voir « avant »
        var clock = DateTime.UtcNow.AddHours(1); var one = _views[1];
        void Feed(PadState s, double seconds) { for (double t = 0; t < seconds; t += 0.1) { clock = clock.AddSeconds(0.1); one.Update(s, clock); } }
        foreach (var (rest, name) in new[] { ((short)5000, "e-drift-1"), ((short)1500, "e-drift-2") })
        {
            one.StartTest();
            for (int round = 0; round < DriftTest.Rounds; round++)
            {
                Feed(default, 0.3); if (round == 1) await Shot(Root, name + "-consigne");
                Feed(new PadState { LX = 32767, RY = 32767 }, 0.3); Feed(new PadState { LX = rest, LY = 1000, RX = 700 }, 3);
            }
            await Shot(Root, name);
        }
        one.StartWatch(); Feed(default, 60); await Shot(Root, "e-surveille-1");
        Feed(new PadState { LX = 7000 }, 1); Feed(default, 70); Feed(new PadState { LX = 5000, LY = 3000 }, 1); Feed(default, 200); await Shot(Root, "e-surveille-2");
        BuildPads();
        // HidHide absent, puis installé sans redémarrage
        App.DemoDriver!.Fail = new DriverMissingException(); _tick.Stop();
        foreach (var (there, name) in new[] { (false, "f-hidhide-absent"), (true, "f-hidhide-redemarrer") })
        {
            HidHideSetup.IsInstalled = () => there; NavDevices.IsChecked = true;
            _engine.Refresh(); await Shot(Root, name);
            NavSettings.IsChecked = true; await Shot(Root, name + "-reglages");
        }
        Theme.Apply(true); _installing = true; NavDevices.IsChecked = true; Render(); await Shot(Root, "f-hidhide-en-cours"); _installing = false;
        App.DemoDriver.Fail = null; _engine.Refresh(); _tick.Start();
        // « Jouer » sur un jeu déjà ouvert, puis en cours d'ouverture : aucun nouveau processus.
        int Count(string name) => Process.GetProcessesByName(name).Length;
        var open = new Profile { Name = "Ouvert", Exe = Environment.ProcessPath! }; var starting = new Profile { Name = "Lent", Exe = @"C:\Windows\System32\charmap.exe" };
        int a = Count("PadCloak"), b1 = Count("charmap");
        await Play(open); await Launch(open); NavProfiles.IsChecked = true; await Shot(Root, "d-deja-ouvert");
        _launched = (starting.Id, DateTime.UtcNow); await Play(starting); await Launch(starting); await Shot(Root, "d-en-cours");
        await Task.Delay(1500);
        File.WriteAllText(Path.Combine(dir, "jouer.txt"), $"PadCloak {a} -> {Count("PadCloak")}, charmap {b1} -> {Count("charmap")}");
        Quit();
    }
#endif
}
