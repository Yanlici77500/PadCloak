using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using PadCloak.Core;

namespace PadCloak;

/// <summary>Dessin vectoriel d'une manette, animé par l'état XInput. Repère de 400 × 270, symétrique autour de x = 200.</summary>
sealed class PadDrawing : Canvas
{
    sealed record Skin(string Top, string Bottom, string Edge, string Part, string Ink);

    const double StickTravel = 13;
    readonly List<(int Mask, Action<bool> Light)> _lights = new();
    readonly TranslateTransform _left = new(), _right = new();
    readonly RectangleGeometry _lt = new(), _rt = new();
    readonly Skin _skin;
    readonly Brush _part, _ink, _edge, _accent = (Brush)Application.Current.Resources["Accent"];
    double _triggerTop, _triggerBottom;
    int _buttons = -1;

    public PadDrawing(PadDesign design)
    {
        Width = 400; Height = 270;
        _skin = design switch
        {
            PadDesign.Elite => new("#3A3F44", "#1E2225", "#8C969E", "#111416", "#E6EAEC"),
            PadDesign.Xbox360 => new("#EEF1F2", "#BCC4C9", "#8A949B", "#3A4046", "#F2F5F6"),
            PadDesign.DualSense => new("#FAFBFC", "#D3D9DD", "#98A2A9", "#262B30", "#E6EAEC"),
            PadDesign.DualShock => new("#454D55", "#262B30", "#7E8890", "#14171A", "#E6EAEC"),
            PadDesign.SwitchPro => new("#55595D", "#303336", "#878D92", "#17191B", "#E6EAEC"),
            _ => new("#50585E", "#2F353A", "#828C94", "#15191C", "#E6EAEC"),
        };
        _part = B(_skin.Part); _ink = B(_skin.Ink); _edge = B(_skin.Edge);
        if (design is PadDesign.DualSense or PadDesign.DualShock) PlayStation(design == PadDesign.DualSense);
        else if (design == PadDesign.SwitchPro) Switch();
        else Xbox(design);
        Update(default);
    }

    // --- Modèles ---

    void Xbox(PadDesign design)
    {
        TriggerPair("M 84,54 C 86,34 100,22 122,22 C 136,22 143,31 144,44 Z", 22, 54);
        Bumpers("M 72,72 C 82,46 112,38 158,42 L 158,60 L 80,76 Z");
        Body(P(200, 50), P(175, 50), P(155, 48), P(136, 50), P(110, 50), P(86, 54), P(74, 68), P(54, 94), P(26, 164), P(18, 212),
            P(12, 246), P(32, 264), P(52, 256), P(72, 248), P(84, 224), P(102, 204), P(114, 192), P(126, 190), P(142, 190), P(160, 190), P(180, 190), P(200, 190));
        Dot(200, 74, 13, design == PadDesign.Xbox360 ? "#8FBF5A" : "#F4F7F8");
        DPad(158, 150, design is PadDesign.Xbox360 or PadDesign.Elite or PadDesign.Xbox);
        Pill(177, 105, 14, 14, 0x20); Pill(223, 105, 14, 14, 0x10);
        if (design == PadDesign.Xbox) Pill(200, 116, 14, 8, 0);
        Face(286, 104, ("A", "#6CC04A"), ("B", "#F0555A"), ("X", "#4C9BF0"), ("Y", "#F5C518"));
        Stick(116, 104, _left, 0x40); Stick(242, 150, _right, 0x80);
    }

    void PlayStation(bool sense)
    {
        TriggerPair("M 64,60 C 66,40 77,27 96,27 C 112,27 119,37 120,52 Z", 27, 60);
        Bumpers("M 58,74 C 66,50 96,42 124,48 L 124,62 L 66,78 Z");
        Body(P(200, 54), P(175, 54), P(150, 54), P(126, 54), P(100, 46), P(72, 50), P(62, 66), P(42, 100), P(20, 176), P(18, 216),
            P(17, 250), P(40, 262), P(58, 248), P(76, 232), P(84, 206), P(100, 194), P(112, 188), P(124, 192), P(142, 193), P(160, 194), P(180, 194), P(200, 194));
        // Partie noire de la DualSense, barre lumineuse, pavé tactile
        if (sense) Add(new Path { Data = Half(P(200, 118), P(170, 118), P(150, 116), P(136, 120), P(112, 128), P(108, 160), P(116, 180), P(122, 190), P(140, 192), P(200, 192)), Fill = _part });
        Rect(136, 58, 128, 56, 9, sense ? B("#F4F6F7") : B("#33393F"), sense ? B("#4C9BF0") : _edge);
        if (!sense) Rect(160, 60, 80, 4, 2, B("#4C9BF0"), null);
        Pill(124, 70, 7, 16, 0x20); Pill(276, 70, 7, 16, 0x10);
        Dot(200, 158, 8, "#8A949B");
        DPad(92, 108, false);
        Face(308, 108, ("✕", _skin.Ink), ("○", _skin.Ink), ("□", _skin.Ink), ("△", _skin.Ink));
        Stick(146, 158, _left, 0x40); Stick(254, 158, _right, 0x80);
    }

    void Switch()
    {
        TriggerPair("M 78,58 C 82,39 95,28 118,28 C 134,28 141,35 142,46 Z", 28, 58);
        Bumpers("M 66,78 C 76,50 108,40 158,42 L 158,58 L 74,82 Z");
        Body(P(200, 48), P(170, 48), P(140, 46), P(116, 48), P(92, 50), P(72, 62), P(62, 84), P(44, 124), P(24, 176), P(24, 214),
            P(24, 246), P(44, 260), P(62, 248), P(84, 232), P(94, 204), P(116, 196), P(130, 192), P(142, 192), P(156, 192), P(170, 192), P(185, 192), P(200, 192));
        Pill(166, 78, 15, 15, 0x20, "−"); Pill(234, 78, 15, 15, 0x10, "+");
        Rect(171, 101, 12, 12, 2, _part, null); Dot(223, 107, 7, "#878D92");
        DPad(154, 152, false);
        // Mêmes positions que sur Xbox, mais Nintendo inverse les lettres.
        Face(290, 104, ("B", _skin.Ink), ("A", _skin.Ink), ("Y", _skin.Ink), ("X", _skin.Ink));
        Stick(112, 104, _left, 0x40); Stick(246, 152, _right, 0x80);
    }

    // --- Pièces ---

    static Point P(double x, double y) => new(x, y);
    static Brush B(string color) { var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)); b.Freeze(); return b; }
    static Transform Mirror => new ScaleTransform(-1, 1, 200, 0);
    T Add<T>(T e) where T : UIElement { Children.Add(e); return e; }

    /// <summary>Contour complet à partir de sa moitié gauche (départ, puis courbes de Bézier), du haut vers le bas.</summary>
    static Geometry Half(params Point[] left)
    {
        var right = left.Reverse().Skip(1).Select(p => P(400 - p.X, p.Y));
        var g = new PathGeometry(new[] { new PathFigure(left[0], new PathSegment[] { new PolyBezierSegment(left.Skip(1).Concat(right), true) }, true) });
        g.Freeze(); return g;
    }

    void Body(params Point[] left)
    {
        var top = (Color)ColorConverter.ConvertFromString(_skin.Top); var bottom = (Color)ColorConverter.ConvertFromString(_skin.Bottom);
        Add(new Path { Data = Half(left), Fill = new LinearGradientBrush(top, bottom, 90), Stroke = _edge, StrokeThickness = 1.5 });
    }

    void TriggerPair(string data, double top, double bottom)
    {
        _triggerTop = top; _triggerBottom = bottom;
        foreach (var (clip, mirror) in new[] { (_lt, false), (_rt, true) })
            foreach (bool fill in new[] { false, true })
            {
                var p = Add(new Path { Data = Geometry.Parse(data), Fill = fill ? _accent : _part, Stroke = fill ? null : _edge, StrokeThickness = 1.5 });
                if (fill) p.Clip = clip;
                if (mirror) p.RenderTransform = Mirror;
            }
    }

    void Bumpers(string data)
    {
        foreach (var (mask, mirror) in new[] { (0x100, false), (0x200, true) })
        {
            var p = Add(new Path { Data = Geometry.Parse(data), Fill = _part, Stroke = _edge, StrokeThickness = 1.5 });
            if (mirror) p.RenderTransform = Mirror;
            _lights.Add((mask, on => p.Fill = on ? _accent : _part));
        }
    }

    void Rect(double x, double y, double w, double h, double r, Brush fill, Brush? edge)
    {
        var e = Add(new Rectangle { Width = w, Height = h, RadiusX = r, RadiusY = r, Fill = fill, Stroke = edge, StrokeThickness = 1.2 });
        SetLeft(e, x); SetTop(e, y);
    }

    Ellipse Circle(double x, double y, double r, Brush fill, Brush? edge = null, double thick = 1.2)
    {
        var e = Add(new Ellipse { Width = 2 * r, Height = 2 * r, Fill = fill, Stroke = edge, StrokeThickness = thick });
        SetLeft(e, x - r); SetTop(e, y - r); return e;
    }

    void Dot(double x, double y, double r, string color) => Circle(x, y, r, B(color), _part, 2);

    TextBlock Letter(double x, double y, string text, double size, Brush color)
    {
        var t = new TextBlock { Text = text, FontSize = size, FontWeight = FontWeights.Bold, Foreground = color, FontFamily = new FontFamily("Segoe UI, Segoe UI Symbol"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        var box = Add(new Grid { Width = 30, Height = 30, Children = { t } });
        SetLeft(box, x - 15); SetTop(box, y - 15); return t;
    }

    /// <summary>Petit bouton rond ou allongé ; mask 0 : dessiné, mais Windows ne donne pas son état.</summary>
    void Pill(double x, double y, double w, double h, int mask, string text = "")
    {
        var e = Add(new Rectangle { Width = w, Height = h, RadiusX = Math.Min(w, h) / 2, RadiusY = Math.Min(w, h) / 2, Fill = _part, Stroke = _edge, StrokeThickness = 1 });
        SetLeft(e, x - w / 2); SetTop(e, y - h / 2);
        if (text.Length > 0) Letter(x, y - 1, text, 12, _ink);
        if (mask != 0) _lights.Add((mask, on => e.Fill = on ? _accent : _part));
    }

    void Face(double x, double y, params (string Text, string Color)[] b)
    {
        var places = new[] { (0, 20, 0x1000), (20, 0, 0x2000), (-20, 0, 0x4000), (0, -20, 0x8000) };
        for (int i = 0; i < 4; i++)
        {
            var (dx, dy, mask) = places[i]; var color = B(b[i].Color);
            var lit = b[i].Color == _skin.Ink ? _accent : color;
            var c = Circle(x + dx, y + dy, 11, _part, _edge);
            var t = Letter(x + dx, y + dy - 0.5, b[i].Text, 12.5, color);
            _lights.Add((mask, on => { c.Fill = on ? lit : _part; t.Foreground = on ? _part : color; }));
        }
    }

    void DPad(double x, double y, bool dish)
    {
        if (dish) Circle(x, y, 25, _part, _edge);
        var arm = dish ? B(_skin.Edge) : _part;
        Rect(x - 7, y - 20, 14, 40, 3, arm, null); Rect(x - 20, y - 7, 40, 14, 3, arm, null);
        foreach (var (dx, dy, mask) in new[] { (0, -13, 1), (0, 13, 2), (-13, 0, 4), (13, 0, 8) })
        {
            var e = Add(new Rectangle { Width = 14, Height = 14, RadiusX = 3, RadiusY = 3, Fill = Brushes.Transparent });
            SetLeft(e, x + dx - 7); SetTop(e, y + dy - 7);
            _lights.Add((mask, on => e.Fill = on ? _accent : Brushes.Transparent));
        }
    }

    void Stick(double x, double y, TranslateTransform move, int mask)
    {
        Circle(x, y, 27, _part, _edge);
        var cap = Circle(x, y, 19, B("#2B3136"), _accent, 2.5); var dish = Circle(x, y, 12, B("#1B1F22"));
        cap.RenderTransform = dish.RenderTransform = move;
        _lights.Add((mask, on => dish.Fill = on ? _accent : B("#1B1F22")));
    }

    // --- Animation ---

    public void Update(PadState s)
    {
        Move(_left, s.LX, s.LY); Move(_right, s.RX, s.RY);
        Fill(_lt, s.LT); Fill(_rt, s.RT);
        if (_buttons == s.Buttons) return;
        _buttons = s.Buttons;
        foreach (var (mask, light) in _lights) light((s.Buttons & mask) != 0);
    }

    static void Move(TranslateTransform t, short x, short y) { t.X = x / 32768.0 * StickTravel; t.Y = -y / 32768.0 * StickTravel; }
    void Fill(RectangleGeometry g, byte v) { double h = v / 255.0 * (_triggerBottom - _triggerTop); g.Rect = new Rect(0, _triggerBottom - h, 400, h); }
}
