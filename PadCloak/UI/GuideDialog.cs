using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Threading;
using PadCloak.Core;

namespace PadCloak;

/// <summary>Guide de départ : installer HidHide, choisir la manette à cacher, choisir qui peut la voir. Suit l'état du PC en direct.</summary>
sealed class GuideDialog : DialogBase
{
    /// <summary>Manettes cochées et applis choisies, à appliquer en fermant.</summary>
    public IReadOnlyList<DeviceGroup> Pads { get; private set; } = Array.Empty<DeviceGroup>();
    public IReadOnlyList<string> Files { get; }

    public GuideDialog(Window owner, Engine engine, Action install) : base(owner, Lang.T("Bien démarrer", "Getting started"), Lang.T("Terminer", "Finish"))
    {
        Height = 660; Dismiss.Content = Lang.T("Plus tard", "Later");
        var stack = new StackPanel();
        void Step(int n, string title, string text, params UIElement[] content)
        {
            var body = new StackPanel { Children = { new TextBlock { Text = $"{n}.  {title}", FontSize = 16, FontWeight = FontWeights.SemiBold }, new TextBlock { Text = text, Foreground = Res("Dim"), Margin = new Thickness(0, 4, 0, 10) } } };
            foreach (var c in content) body.Children.Add(c);
            stack.Children.Add(new Border { Style = (Style)Application.Current.Resources["CardBox"], Child = body });
        }

        var state = new TextBlock(); AutomationProperties.SetLiveSetting(state, AutomationLiveSetting.Polite);
        var setup = new Button { Content = Lang.T("Installer HidHide", "Install HidHide"), Style = (Style)Application.Current.Resources["Primary"], HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 10, 0, 0) };
        setup.Click += (_, _) => install();
        Step(1, "HidHide", Lang.T("Le petit pilote gratuit qui masque les manettes. Il s'installe une seule fois et doit rester installé.", "The small free driver that hides controllers. You install it once and it must stay installed."), state, setup);

        var pads = new StackPanel(); var boxes = new List<(CheckBox Box, DeviceGroup Pad)>();
        Step(2, Lang.T("La manette à cacher", "The controller to hide"), Lang.T("Coche la manette que les jeux ne doivent plus voir.", "Tick the controller that games should no longer see."), pads);

        var (view, files) = AppList(Array.Empty<string>()); Files = files;
        Step(3, Lang.T("Qui peut encore la voir ?", "Who can still see it?"), Lang.T("Ajoute ton remappeur (DS4Windows, reWASD…) ou le jeu qui doit garder cette manette. Tu peux laisser vide et le faire plus tard.", "Add your remapper (DS4Windows, reWASD…) or the game that should keep this controller. You can leave this empty and do it later."), view);

        string shown = "?";
        void Refresh()
        {
            bool ok = engine.Status == DriverStatus.Ok, missing = engine.Status == DriverStatus.Missing, waiting = missing && HidHideSetup.IsInstalled();
            state.Text = ok ? Lang.T("C'est bon, il est installé et il marche.", "All good, it is installed and working.") : waiting ? Lang.T("Installé. Redémarre le PC, puis rouvre PadCloak : ce guide est aussi dans Réglages.", "Installed. Restart the PC, then open PadCloak again: this guide is also in Settings.")
                : missing ? Lang.T("Il n'est pas encore installé.", "It is not installed yet.") : Lang.T("Il est occupé. Ferme la fenêtre de HidHide.", "It is busy. Close the HidHide window.");
            state.Foreground = Res(ok ? "Accent" : "Warm");
            setup.Visibility = missing && !waiting ? Visibility.Visible : Visibility.Collapsed;
            Ok.IsEnabled = ok;

            var now = engine.Devices.Where(d => d.IsGaming && d.Present && !d.Virtual).ToList();
            var key = string.Join("|", now.Select(d => d.Key + engine.NameOf(d)));
            if (key == shown) return;
            shown = key;
            // Une manette branchée pendant le guide apparaît sans perdre ce qui est déjà coché.
            var ticked = boxes.Where(b => b.Box.IsChecked == true).Select(b => b.Pad.Key).ToHashSet();
            boxes.Clear(); pads.Children.Clear();
            foreach (var d in now)
            {
                var box = new CheckBox { Content = engine.NameOf(d), IsChecked = ticked.Contains(d.Key) || d.IsHiddenIn(engine.State.Hidden), Margin = new Thickness(0, 4, 0, 4) };
                boxes.Add((box, d)); pads.Children.Add(box);
            }
            if (now.Count == 0) pads.Children.Add(new TextBlock { Text = Lang.T("Branche ta manette : elle apparaîtra ici.", "Plug in your controller: it will show up here."), Foreground = Res("Warm") });
        }
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) }; timer.Tick += (_, _) => Refresh();
        Loaded += (_, _) => { Refresh(); timer.Start(); }; Closed += (_, _) => timer.Stop();
        Ok.Click += (_, _) => { Pads = boxes.Where(b => b.Box.IsChecked == true).Select(b => b.Pad).ToList(); DialogResult = true; };

        AddTop(new TextBlock { Text = Lang.T("Trois étapes, et c'est prêt.", "Three steps and you're ready."), FontSize = 18, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 4, 0, 14) });
        Panel.Children.Add(new ScrollViewer { Content = stack, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
    }
}
