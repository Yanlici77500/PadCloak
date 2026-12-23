using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Threading;
using PadCloak.Core;

namespace PadCloak;

/// <summary>Ce que PadCloak sait de la manette d'une place XInput. Key sert à retrouver sa dernière mesure.</summary>
public sealed record PadInfo(string Key, string Name, PadDesign Design);

/// <summary>Une des quatre places XInput : le dessin de la manette branchée, en direct, et la mesure du drift.</summary>
sealed class PadView : Border
{
    readonly int _index;
    readonly Engine _engine;
    readonly Func<int, PadInfo> _identify;
    readonly TextBlock _title = new() { FontWeight = FontWeights.SemiBold, FontSize = 16 };
    readonly TextBlock _drift = new() { TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 12, 0, 0), LineHeight = 22 };
    readonly Viewbox _box = new() { MaxWidth = 430, Margin = new Thickness(0, 12, 0, 0) };
    readonly Button _vibrate = new(), _measure = new() { Margin = new Thickness(8, 0, 0, 0) }, _observe = new() { Margin = new Thickness(8, 0, 0, 0) };
    PadDrawing? _drawing;
    PadInfo _pad = new("", "", PadDesign.Xbox);
    string _battery = "";
    DateTime _next;
    DriftTest? _test;
    DriftWatch? _watch;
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
        _measure.Click += (_, _) => { if (Running) Stop(); else StartTest(); };
        _observe.Click += (_, _) => StartWatch();
        // Page quittée : les joysticks ne sont plus lus.
        IsVisibleChanged += (_, _) => { if (!IsVisible && Running) Stop(); };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 12, 0, 0), Children = { _vibrate, _measure, _observe } };
        Child = new StackPanel { Children = { _title, _box, _drift, buttons } };
    }

    bool Running => _test is { Phase: not DriftPhase.Done } || _watch is { Done: false };

    public void StartTest() { _watch = null; _before = _engine.DriftOf(_pad.Key); _test = new DriftTest(); }
    public void StartWatch() { _test = null; _watch = new DriftWatch(); }

    /// <summary>Une mesure coupée en deux ne vaut rien ; une surveillance garde ce qu'elle a vu.</summary>
    void Stop() { _test = null; if (_watch is { Started: true }) _watch.Stop(); else _watch = null; }

    public void Update(PadState? state, bool numbered) => Update(state, numbered, DateTime.UtcNow);

    public void Update(PadState? state, bool numbered, DateTime now)
    {
        Visibility = state == null ? Visibility.Collapsed : Visibility.Visible;
        if (state is not { } s) { _next = default; _test = null; _watch = null; return; }
        // Nom et batterie : inutile de les relire à chaque image.
        if (now >= _next)
        {
            _next = now.AddSeconds(2);
            var pad = _identify(_index); _battery = XInput.Battery(_index);
            if (pad.Key != _pad.Key) { _test = null; _watch = null; }
            if (_drawing == null || pad.Design != _pad.Design) _box.Child = _drawing = new PadDrawing(pad.Design);
            _pad = pad;
        }
        _title.Text = (numbered ? $"{_index + 1}.  " : "") + _pad.Name + (_battery.Length > 0 ? "  ·  " + _battery : "");
        _drawing!.Update(s);

        _watch?.Add(s, now);
        if (_test is { Phase: not DriftPhase.Done })
        {
            _test.Add(s, now);
            if (!Running && !_test.Stuck) _engine.SaveDrift(_pad.Key, new DriftRecord { Date = DateTime.Now, Left = _test.Left, Right = _test.Right });
        }
        _drift.Text = _watch != null ? (_watch.Done ? _watch.Result() : _watch.Progress()) : _test == null ? (_engine.DriftOf(_pad.Key) is { } last ? DriftTest.Last(last) : "") : Running ? _test.Instruction() : _test.Result(_before);
        _drift.Visibility = _drift.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        var label = Running ? Lang.T("Arrêter", "Stop") : Lang.T("Mesurer le drift", "Measure drift");
        if (!label.Equals(_measure.Content)) _measure.Content = label;
        // Vibrer ferait bouger les joysticks.
        _vibrate.IsEnabled = !Running; _observe.Visibility = Running ? Visibility.Collapsed : Visibility.Visible;
    }
}
