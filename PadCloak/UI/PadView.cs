using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Threading;
using PadCloak.Core;

namespace PadCloak;

/// <summary>Ce que PadCloak sait de la manette d'une place. Key sert à retrouver ses mesures.</summary>
/// <param name="Rough">Joysticks non étalonnés : pas de mesure du drift.</param>
public sealed record PadInfo(string Key, string Name, PadDesign Design, string Battery = "", bool Rough = false);

/// <summary>Une place : les quatre premières viennent de XInput, les autres sont lues directement. Le dessin de la manette branchée, en direct, et la mesure du drift.</summary>
sealed class PadView : Border
{
    readonly int _index;
    readonly Engine _engine;
    readonly Func<int, PadInfo> _identify;
    readonly TextBlock _title = new() { FontWeight = FontWeights.SemiBold, FontSize = 16 };
    readonly TextBlock _drift = new() { TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 12, 0, 0), LineHeight = 22 };
    readonly Viewbox _box = new() { MaxWidth = 430, Margin = new Thickness(0, 12, 0, 0) };
    static readonly Thickness Gap = new(4, 8, 4, 0);
    readonly Button _vibrate = new() { Margin = Gap }, _measure = new() { Margin = Gap }, _observe = new() { Margin = Gap }, _history = new() { Margin = Gap }, _check = new() { Margin = Gap };
    bool XInputSlot => _index < 4;
    /// <summary>Numéro affiché quand il y a plusieurs manettes ; 0 : aucun.</summary>
    public int Number { get; set; }
    PadDrawing? _drawing;
    PadInfo _pad = new("", "", PadDesign.Xbox);
    string _battery = "";
    DateTime _next;
    DriftTest? _test;
    DriftWatch? _watch;
    ButtonTest? _buttons;
    DriftRecord? _before;

    public PadView(int index, Engine engine, Func<int, PadInfo> identify)
    {
        _index = index; _engine = engine; _identify = identify;
        Style = (Style)Application.Current.Resources["CardBox"]; Margin = new Thickness(0, 0, 8, 8); Visibility = Visibility.Collapsed;
        _vibrate.SetBinding(ContentControl.ContentProperty, TExtension.Bind("Faire vibrer", "Vibrate"));
        _vibrate.SetBinding(AutomationProperties.NameProperty, TExtension.Bind($"Faire vibrer la manette {index + 1}", $"Vibrate controller {index + 1}"));
        _vibrate.Click += (_, _) =>
        {
            XInput.Vibrate(_index, true);
            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            t.Tick += (_, _) => { t.Stop(); XInput.Vibrate(_index, false); };
            t.Start();
        };
        AutomationProperties.SetLiveSetting(_drift, AutomationLiveSetting.Polite);
        _observe.SetBinding(ContentControl.ContentProperty, TExtension.Bind("Surveiller 5 min", "Watch for 5 min"));
        _history.SetBinding(ContentControl.ContentProperty, TExtension.Bind("Historique", "History"));
        _history.Click += (_, _) => new DriftDialog(Window.GetWindow(this)!, _pad.Name, _engine.HistoryOf(_pad.Key)).ShowDialog();
        _check.SetBinding(ContentControl.ContentProperty, TExtension.Bind("Tester les boutons", "Test the buttons"));
        _check.Click += (_, _) => StartButtons();
        _measure.Click += (_, _) => { if (Running) Stop(); else StartTest(); };
        _observe.Click += (_, _) => StartWatch();
        // Page quittée : les joysticks ne sont plus lus.
        IsVisibleChanged += (_, _) => { if (!IsVisible && Running) Stop(); };
        var buttons = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0), Children = { _vibrate, _check, _measure, _observe, _history } };
        Child = new StackPanel { Children = { _title, _box, _drift, buttons } };
    }

    bool Running => _test is { Phase: not DriftPhase.Done } || _watch is { Done: false } || _buttons is { Done: false };

    public void StartTest() { _watch = null; _buttons = null; _before = _engine.DriftOf(_pad.Key); _test = new DriftTest(); }
    public void StartWatch() { _test = null; _buttons = null; _watch = new DriftWatch(); }
    public void StartButtons() { _test = null; _watch = null; _buttons = new ButtonTest(_pad.Design); }

    /// <summary>Une mesure coupée en deux ne vaut rien ; une surveillance ou un test des boutons garde ce qu'il a vu.</summary>
    void Stop() { _test = null; _buttons?.Stop(); if (_watch is { Started: true }) _watch.Stop(); else _watch = null; }

    public void Update(PadState? state) => Update(state, DateTime.UtcNow);

    public void Update(PadState? state, DateTime now)
    {
        Visibility = state == null ? Visibility.Collapsed : Visibility.Visible;
        if (state is not { } s) { _next = default; _test = null; _watch = null; _buttons = null; return; }
        // Nom et batterie : inutile de les relire à chaque image.
        if (now >= _next)
        {
            _next = now.AddSeconds(2);
            var pad = _identify(_index); _battery = XInputSlot ? XInput.Battery(_index) : pad.Battery;
            if (pad.Key != _pad.Key) { _test = null; _watch = null; _buttons = null; }
            if (_drawing == null || pad.Design != _pad.Design) _box.Child = _drawing = new PadDrawing(pad.Design);
            _pad = pad;
        }
        _title.Text = (Number > 0 ? $"{Number}.  " : "") + _pad.Name + (_battery.Length > 0 ? "  ·  " + _battery : "");
        _drawing!.Update(s);

        _watch?.Add(s, now); _buttons?.Add(s);
        if (_test is { Phase: not DriftPhase.Done })
        {
            _test.Add(s, now);
            if (!Running && !_test.Stuck) _engine.SaveDrift(_pad.Key, new DriftRecord { Date = DateTime.Now, Left = _test.Left, Right = _test.Right });
        }
        _drift.Text = _buttons != null ? _buttons.Text() : _watch != null ? (_watch.Done ? _watch.Result() : _watch.Progress()) : _pad.Rough ? Lang.T("Avec cette connexion, la position des joysticks est approximative : le drift ne peut pas être mesuré.", "With this connection, stick positions are approximate, so drift can't be measured.") : _test == null ? (_engine.DriftOf(_pad.Key) is { } last ? DriftTest.Last(last) : "") : Running ? _test.Instruction() : _test.Result(_before);
        _drift.Visibility = _drift.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        var label = Running ? Lang.T("Arrêter", "Stop") : Lang.T("Mesurer le drift", "Measure drift");
        if (!label.Equals(_measure.Content)) _measure.Content = label;
        // Vibrer ferait bouger les joysticks.
        static Visibility If(bool on) => on ? Visibility.Visible : Visibility.Collapsed;
        _vibrate.IsEnabled = !Running; _vibrate.Visibility = If(XInputSlot);
        _measure.Visibility = If(!_pad.Rough || Running); _check.Visibility = If(!Running); _observe.Visibility = If(!Running && !_pad.Rough);
        _history.Visibility = If(!Running && _engine.DriftOf(_pad.Key) != null);
    }
}
