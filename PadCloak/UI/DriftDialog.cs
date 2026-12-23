using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using PadCloak.Core;

namespace PadCloak;

/// <summary>Toutes les mesures du drift d'une manette : la courbe, puis la liste.</summary>
sealed class DriftDialog : DialogBase
{
    public DriftDialog(Window owner, string name, IReadOnlyList<DriftRecord> all) : base(owner, Lang.T("Historique du drift", "Drift history"), "")
    {
        Ok.Visibility = Visibility.Collapsed; Dismiss.Content = Lang.T("Fermer", "Close"); Dismiss.Margin = default;
        AddTop(new TextBlock { Text = name, FontSize = 18, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 4, 0, 4) });
        AddTop(new TextBlock { Foreground = Res("Dim"), Margin = new Thickness(0, 0, 0, 14), Text = all.Count > 1
            ? Lang.T("Plus c'est bas, mieux c'est. Si ça monte au fil des mois, le joystick s'use.", "Lower is better. If it climbs over the months, the stick is wearing out.")
            : Lang.T("Mesure encore le drift dans quelques semaines : la courbe apparaîtra ici.", "Measure the drift again in a few weeks: the curve will show up here.") });
        if (all.Count > 1) AddTop(new DriftChart(all) { Height = 230, Margin = new Thickness(0, 0, 0, 14) });

        // La liste reprend chaque valeur : le graphique n'est jamais la seule façon de les lire.
        var table = new Grid();
        foreach (var w in new[] { 1.4, 1, 1 }) table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w, GridUnitType.Star) });
        void Row(string brush, params string[] cells)
        {
            table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (int i = 0; i < cells.Length; i++)
            {
                var c = new TextBlock { Text = cells[i], Foreground = Res(brush), Margin = new Thickness(0, 5, 8, 5) };
                Grid.SetRow(c, table.RowDefinitions.Count - 1); Grid.SetColumn(c, i); table.Children.Add(c);
            }
        }
        Row("Dim", Lang.T("Date", "Date"), Lang.T("Gauche", "Left"), Lang.T("Droit", "Right"));
        foreach (var r in all.Reverse()) Row("Text", r.Date.ToString("g"), $"{r.Left:0.0} %", $"{r.Right:0.0} %");
        Panel.Children.Add(new ScrollViewer { Content = table, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
    }
}

/// <summary>Deux courbes, un point par mesure. Les lignes de repère sont les seuils de DriftTest : 10 et 24 %.</summary>
sealed class DriftChart : Canvas
{
    const double Left0 = 44, Top0 = 30, Bottom0 = 24, Right0 = 10;
    readonly IReadOnlyList<DriftRecord> _all;

    public DriftChart(IReadOnlyList<DriftRecord> all)
    {
        _all = all; SizeChanged += (_, _) => Draw();
        AutomationProperties.SetName(this, Lang.T("Courbe du drift, détaillée dans la liste en dessous", "Drift curve, detailed in the list below"));
    }

    static Brush Res(string k) => (Brush)Application.Current.Resources[k];
    static Brush Hex(string c) => new SolidColorBrush((Color)ColorConverter.ConvertFromString(c));
    T At<T>(T e, double x, double y) where T : UIElement { SetLeft(e, x); SetTop(e, y); Children.Add(e); return e; }
    static TextBlock Small(string t) => new() { Text = t, FontSize = 12, Foreground = Res("Dim"), TextWrapping = TextWrapping.NoWrap };

    void Draw()
    {
        Children.Clear();
        double w = ActualWidth - Left0 - Right0, h = ActualHeight - Top0 - Bottom0;
        if (w <= 0 || h <= 0) return;
        double max = Math.Max(15, Math.Ceiling(_all.Max(r => Math.Max(r.Left, r.Right)) / 5) * 5);
        double X(int i) => Left0 + w * i / (_all.Count - 1);
        double Y(double v) => Top0 + h * (1 - Math.Min(v, max) / max);

        foreach (var v in new[] { 0.0, 10, 24 }.Where(v => v < max).Append(max))
        {
            Children.Add(new Line { X1 = Left0, X2 = Left0 + w, Y1 = Y(v), Y2 = Y(v), Stroke = Res("Line"), StrokeThickness = 1 });
            if (v is not 24 || max - 24 > max * 0.09) At(Small($"{v:0} %"), 0, Y(v) - 9);
        }
        At(Small(_all[0].Date.ToString("d")), Left0, Top0 + h + 6);
        var last = Small(_all[^1].Date.ToString("d")); last.Measure(new Size(200, 50)); At(last, Left0 + w - last.DesiredSize.Width, Top0 + h + 6);

        // Bleu et orange : distingués même par les daltoniens, dans les deux thèmes.
        double legend = Left0;
        foreach (var (name, color, value) in new (string, string, Func<DriftRecord, double>)[]
        {
            (Lang.T("Joystick gauche", "Left stick"), Theme.Light ? "#2A78D6" : "#3987E5", r => r.Left), (Lang.T("Joystick droit", "Right stick"), Theme.Light ? "#EB6834" : "#D95926", r => r.Right),
        })
        {
            var brush = Hex(color);
            At(new Ellipse { Width = 9, Height = 9, Fill = brush }, legend, 5);
            var label = At(Small(name), legend + 15, 0); label.Measure(new Size(300, 50)); legend += 15 + label.DesiredSize.Width + 22;
            Children.Add(new Polyline { Stroke = brush, StrokeThickness = 2, StrokeLineJoin = PenLineJoin.Round, Points = new PointCollection(_all.Select((r, i) => new Point(X(i), Y(value(r))))) });
            for (int i = 0; i < _all.Count; i++) At(new Ellipse { Width = 10, Height = 10, Fill = brush, Stroke = Res("Bg"), StrokeThickness = 2 }, X(i) - 5, Y(value(_all[i])) - 5);
        }

        // Une bande invisible par mesure : plus facile à viser que le point.
        double band = w / (_all.Count - 1);
        for (int i = 0; i < _all.Count; i++)
        {
            double from = Math.Max(Left0, X(i) - band / 2), to = Math.Min(Left0 + w, X(i) + band / 2);
            var hit = At(new Rectangle { Width = to - from, Height = h, Fill = Brushes.Transparent, ToolTip = DriftTest.Last(_all[i]) }, from, Top0);
            ToolTipService.SetInitialShowDelay(hit, 0);
        }
    }
}
