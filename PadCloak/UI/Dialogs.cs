using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using PadCloak.Core;

namespace PadCloak;

class DialogBase : Window
{
    protected readonly DockPanel Panel = new() { Margin = new Thickness(20) };
    protected readonly Button Ok = new() { IsDefault = true }, Dismiss = new() { IsCancel = true, Margin = new Thickness(0, 0, 8, 0) };

    protected readonly StackPanel Foot;

    protected DialogBase(Window owner, string title, string ok)
    {
        Title = title; if (owner.IsVisible) Owner = owner; else WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Icon = owner.Icon; Width = 580; Height = 600; MinWidth = 420; MinHeight = 380; ShowInTaskbar = false;
        if (Owner != null) WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Res("Bg"); Foreground = Res("Text"); FontFamily = owner.FontFamily; FontSize = 14;
        SourceInitialized += (_, _) => Theme.TitleBar(this);
        Ok.Content = ok; Ok.Style = (Style)Application.Current.Resources["Primary"];
        Dismiss.Content = Lang.T("Annuler", "Cancel");
        Foot = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0), Children = { Dismiss, Ok } };
        DockPanel.SetDock(Foot, Dock.Bottom); Panel.Children.Add(Foot);
        Content = new Border { Background = Res("Bg"), Child = Panel };
    }

    protected static Brush Res(string k) => (Brush)Application.Current.Resources[k];
    protected void AddTop(UIElement e) { DockPanel.SetDock(e, Dock.Top); Panel.Children.Add(e); }
    protected static TextBlock Label(string t) => new() { Text = t, Margin = new Thickness(0, 12, 0, 6) };

    /// <summary>« Parcourir » et « Déjà ouvert » : le même duo sert au jeu et aux applis autorisées.</summary>
    protected DockPanel Pickers(UIElement fill, Action<string> chosen)
    {
        var browse = new Button { Content = Lang.T("Parcourir…", "Browse…"), Margin = new Thickness(8, 0, 0, 0) };
        browse.Click += (_, _) => { var d = new OpenFileDialog { Filter = Lang.T("Jeux et applis", "Games and apps") + "|*.exe" }; if (d.ShowDialog(this) == true) chosen(d.FileName); };
        var pick = new Button { Content = Lang.T("Déjà ouvert…", "Already open…"), Margin = new Thickness(8, 0, 0, 0) };
        pick.Click += (_, _) => { var d = PickDialog.Apps(this); if (d.ShowDialog() == true) chosen((string)d.Selected!); };
        var row = new DockPanel();
        foreach (var b in new[] { browse, pick }) { DockPanel.SetDock(b, Dock.Right); row.Children.Add(b); }
        row.Children.Add(fill);
        return row;
    }

    /// <summary>Liste d'applis à remplir ; Files suit ce qui est affiché.</summary>
    protected (StackPanel View, List<string> Files) AppList(IEnumerable<string> start)
    {
        var files = start.ToList(); var rows = new StackPanel();
        void Fill()
        {
            rows.Children.Clear();
            foreach (var a in files)
            {
                var remove = new Button { Content = Lang.T("Retirer", "Remove"), Padding = new Thickness(10, 3, 10, 3) }; DockPanel.SetDock(remove, Dock.Right);
                AutomationProperties.SetName(remove, Lang.T($"Retirer {Path.GetFileName(a)}", $"Remove {Path.GetFileName(a)}"));
                remove.Click += (_, _) => { files.Remove(a); Fill(); };
                rows.Children.Add(new DockPanel { Margin = new Thickness(0, 0, 0, 6), Children = { remove, new TextBlock { Text = Path.GetFileName(a), ToolTip = a, VerticalAlignment = VerticalAlignment.Center } } });
            }
        }
        Fill();
        return (new StackPanel { Children = { rows, Pickers(new Grid(), f => { if (!files.Contains(f, StringComparer.OrdinalIgnoreCase)) files.Add(f); Fill(); }) } }, files);
    }
}

/// <summary>Liste avec recherche ; le contenu se charge en arrière-plan.</summary>
sealed class PickDialog : DialogBase
{
    sealed record Row(string Title, string Detail, object Value);
    public object? Selected { get; private set; }

    PickDialog(Window owner, string title, string empty, Func<List<Row>> load) : base(owner, title, Lang.T("Choisir", "Choose"))
    {
        List<Row>? all = null;
        var search = new TextBox(); AutomationProperties.SetName(search, Lang.T("Rechercher", "Search"));
        var list = new ListBox();
        var info = new TextBlock { Text = Lang.T("Recherche en cours…", "Searching…"), Foreground = Res("Dim"), Margin = new Thickness(0, 12, 0, 8) };
        void Fill()
        {
            list.Items.Clear(); Ok.IsEnabled = false;
            if (all == null) return;
            foreach (var r in all.Where(r => (r.Title + r.Detail).Contains(search.Text, StringComparison.CurrentCultureIgnoreCase)))
                list.Items.Add(new ListBoxItem { Tag = r.Value, Content = new StackPanel { Children = {
                    new TextBlock { Text = r.Title, TextTrimming = TextTrimming.CharacterEllipsis, TextWrapping = TextWrapping.NoWrap },
                    new TextBlock { Text = r.Detail, FontSize = 12, Opacity = 0.75, TextTrimming = TextTrimming.CharacterEllipsis, TextWrapping = TextWrapping.NoWrap } } } });
            info.Text = empty; info.Visibility = list.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        void Accept() { if (list.SelectedItem is ListBoxItem i) { Selected = i.Tag; DialogResult = true; } }
        search.TextChanged += (_, _) => Fill();
        list.SelectionChanged += (_, _) => Ok.IsEnabled = list.SelectedItem != null;
        list.MouseDoubleClick += (_, _) => Accept();
        Ok.Click += (_, _) => Accept(); Ok.IsEnabled = false;
        AddTop(Label(Lang.T("Rechercher", "Search"))); AddTop(search); AddTop(info); Panel.Children.Add(list);
        Loaded += async (_, _) => { search.Focus(); all = await Task.Run(load); Fill(); };
    }

    public static PickDialog Apps(Window owner) => new(owner, Lang.T("Applis ouvertes", "Running apps"), Lang.T("Aucune appli trouvée.", "No apps found."), () => AppPaths.RunningApps()
        .Select(a => new Row(Path.GetFileNameWithoutExtension(a.Path) + (a.Title.Length > 0 ? "  ·  " + a.Title : ""), a.Path, a.Path)).ToList());

    public static PickDialog Pads(Window owner, Engine engine, IEnumerable<DeviceGroup> pads) => new(owner, Lang.T("Quelle manette est en double ?", "Which controller shows up twice?"), "",
        () => pads.Select(d => new Row(engine.NameOf(d), d.Model, d)).ToList());

    public static PickDialog Library(Window owner) => new(owner, Lang.T("Mes jeux Steam et Epic", "My Steam and Epic games"),
        Lang.T("Aucun jeu trouvé. Utilise « Nouveau profil » et choisis le fichier du jeu.", "No games found. Use “New profile” and choose the game's file."),
        () => Games.Find().Select(g => new Row(g.Name + "  ·  " + g.Source, g.Exe, g)).ToList());
}

/// <summary>« Pourquoi ça marche pas ? » : une phrase en grand, puis le détail des contrôles.</summary>
sealed class WhyDialog : DialogBase
{
    public WhyDialog(Window owner, Func<Task<List<Finding>>> check, Action report) : base(owner, Lang.T("Pourquoi ça marche pas ?", "Why isn't it working?"), Lang.T("Vérifier encore", "Check again"))
    {
        Dismiss.Content = Lang.T("Fermer", "Close");
        var tell = new Button { Content = Lang.T("Signaler un problème", "Report a problem"), Margin = new Thickness(0, 0, 8, 0) };
        tell.Click += (_, _) => report(); Foot.Children.Insert(0, tell);
        var verdict = new TextBlock { FontSize = 18, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 4, 0, 16) }; AutomationProperties.SetLiveSetting(verdict, AutomationLiveSetting.Polite);
        var list = new StackPanel();
        static string Key(FindingLevel l) => l == FindingLevel.Ok ? "Accent" : l == FindingLevel.Problem ? "Warm" : "Dim";
        async Task Run()
        {
            Ok.IsEnabled = false; list.Children.Clear(); verdict.Foreground = Res("Dim"); verdict.Text = Lang.T("Vérification…", "Checking…");
            try
            {
                var all = await check(); var v = Diagnosis.Verdict(all);
                verdict.Text = v.Text; verdict.Foreground = Res(v.Level == FindingLevel.Info ? "Text" : Key(v.Level));
                // La phrase du haut n'est pas répétée dans la liste.
                foreach (var f in all.Where(f => f != v))
                {
                    var icon = new TextBlock { Text = f.Level switch { FindingLevel.Ok => "\uE73E", FindingLevel.Problem => "\uE7BA", _ => "\uE946" }, FontFamily = (FontFamily)Application.Current.Resources["Icons"], FontSize = 16, Foreground = Res(Key(f.Level)), Width = 30, Margin = new Thickness(0, 2, 0, 0) };
                    AutomationProperties.SetName(icon, f.Level switch { FindingLevel.Ok => "OK", FindingLevel.Problem => Lang.T("Problème", "Problem"), _ => Lang.T("Remarque", "Note") });
                    DockPanel.SetDock(icon, Dock.Left);
                    list.Children.Add(new DockPanel { Margin = new Thickness(0, 0, 0, 12), Children = { icon, new TextBlock { Text = f.Text } } });
                }
            }
            finally { Ok.IsEnabled = true; }
        }
        Ok.Click += async (_, _) => await Run();
        Loaded += async (_, _) => await Run();
        AddTop(verdict);
        Panel.Children.Add(new ScrollViewer { Content = list, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
    }
}

sealed class RenameDialog : DialogBase
{
    public string Value { get; private set; } = "";

    public RenameDialog(Window owner, string current, string original) : base(owner, Lang.T("Renommer", "Rename"), Lang.T("Enregistrer", "Save"))
    {
        Height = 240; MinHeight = 240;
        var box = new TextBox { Text = current, MaxLength = 40 }; AutomationProperties.SetName(box, Lang.T("Nom de l'appareil", "Device name"));
        Ok.Click += (_, _) => { Value = box.Text; DialogResult = true; };
        AddTop(Label(Lang.T("Nom", "Name"))); AddTop(box);
        AddTop(new TextBlock { Text = Lang.T($"Laisse vide pour revenir à « {original} ».", $"Leave empty to go back to “{original}”."), Foreground = Res("Dim"), Margin = new Thickness(0, 8, 0, 0) });
        Panel.Children.Add(new Grid());
        Loaded += (_, _) => { box.Focus(); box.SelectAll(); };
    }
}

sealed class ProfileDialog : DialogBase
{
    public Profile Result { get; private set; }

    /// <param name="draft">Profil existant, ou brouillon prérempli depuis la bibliothèque de jeux.</param>
    public ProfileDialog(Window owner, Profile? draft, Engine engine)
        : base(owner, draft != null && engine.Config.Profiles.Any(p => p.Id == draft.Id) ? Lang.T("Modifier le profil", "Edit profile") : Lang.T("Nouveau profil", "New profile"), Lang.T("Enregistrer", "Save"))
    {
        Result = draft ?? new Profile();
        bool isNew = !engine.Config.Profiles.Any(p => p.Id == Result.Id);
        var name = new TextBox { Text = Result.Name }; AutomationProperties.SetName(name, Lang.T("Nom du profil", "Profile name"));
        var exe = new TextBox { Text = Result.Exe }; AutomationProperties.SetName(exe, Lang.T("Fichier du jeu", "Game file"));
        void SetExe(string f) { exe.Text = f; if (name.Text.Trim().Length == 0) name.Text = Path.GetFileNameWithoutExtension(f); }

        // Manettes connues + celles déjà dans le profil mais absentes aujourd'hui.
        var boxes = new List<(CheckBox Box, ProfileDevice Device)>();
        var stack = new StackPanel();
        void Add(ProfileDevice d, string label, bool on)
        {
            var c = new CheckBox { Content = label, IsChecked = on, Margin = new Thickness(0, 5, 0, 5) };
            boxes.Add((c, d)); stack.Children.Add(c);
        }
        stack.Children.Add(Label(Lang.T("Manettes à masquer pendant ce jeu (les autres seront visibles)", "Controllers to hide during this game (the others will be visible)")));
        foreach (var d in engine.Devices.Where(d => d.IsGaming))
            Add(new ProfileDevice { Key = d.Key, Name = d.Name, Model = d.Model, Nodes = d.AllNodes.ToList() },
                engine.NameOf(d) + (d.Virtual ? Lang.T(" (virtuelle)", " (virtual)") : "") + (d.Present ? "" : Lang.T(" (débranchée)", " (unplugged)")),
                isNew ? d.IsHiddenIn(engine.State.Hidden) : Result.Devices.Any(x => x.Key == d.Key));
        foreach (var d in Result.Devices.Where(x => !engine.Devices.Any(g => g.Key == x.Key))) Add(d, engine.NameOf(d) + Lang.T(" (inconnue de Windows)", " (unknown to Windows)"), true);
        if (boxes.Count == 0) stack.Children.Add(new TextBlock { Text = Lang.T("Aucune manette connue. Branche-en une puis recommence.", "No known controllers. Plug one in and try again."), Foreground = Res("Dim") });

        stack.Children.Add(Label(Lang.T("Applis autorisées pendant ce jeu, par exemple un remappeur", "Apps allowed during this game, such as a remapper")));
        var (appView, apps) = AppList(Result.Apps);
        stack.Children.Add(appView);

        var error = new TextBlock { Foreground = Res("Warm"), Margin = new Thickness(0, 10, 0, 0) };
        Ok.Click += (_, _) =>
        {
            var path = exe.Text.Trim().Trim('"');
            if (!File.Exists(path) || !path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) { error.Text = Lang.T("Choisis le fichier .exe du jeu.", "Choose the game's .exe file."); exe.Focus(); return; }
            path = Path.GetFullPath(path);
            if (apps.Contains(path, StringComparer.OrdinalIgnoreCase)) { error.Text = Lang.T("Le jeu lui-même est dans les applis autorisées : il verrait la manette. Retire-le de cette liste.", "The game itself is in the allowed apps, so it would see the controller. Remove it from that list."); return; }
            Result = new Profile { Id = Result.Id, Enabled = Result.Enabled, Exe = path, Apps = apps,
                // Autre fichier choisi : l'adresse de la boutique ne correspond plus.
                Launch = path.Equals(Result.Exe, StringComparison.OrdinalIgnoreCase) ? Result.Launch : "",
                Name = name.Text.Trim().Length > 0 ? name.Text.Trim() : Path.GetFileNameWithoutExtension(path),
                Devices = boxes.Where(b => b.Box.IsChecked == true).Select(b => b.Device).ToList() };
            DialogResult = true;
        };
        AddTop(Label(Lang.T("Jeu", "Game"))); AddTop(Pickers(exe, SetExe)); AddTop(Label(Lang.T("Nom", "Name"))); AddTop(name);
        DockPanel.SetDock(error, Dock.Bottom); Panel.Children.Add(error);
        Panel.Children.Add(new ScrollViewer { Content = stack, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
    }
}
