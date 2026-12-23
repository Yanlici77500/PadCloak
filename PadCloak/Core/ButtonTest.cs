using System.Collections.Generic;
using System.Linq;

namespace PadCloak.Core;

/// <summary>Vérifie que chaque bouton, gâchette et joystick répond, et garde ce qui n'a pas encore bougé.</summary>
public sealed class ButtonTest
{
    // Du bouton du bas au clic du joystick droit, dans l'ordre d'affichage.
    static readonly int[] Masks = { 0x1000, 0x2000, 0x4000, 0x8000, 0x100, 0x200, 0, 0, 0x20, 0x10, 0x40, 0x80, 1, 2, 4, 8 };
    const int Full = 230, Far = 20000;
    readonly HashSet<string> _seen = new();
    int _left, _right;

    public ButtonTest(PadDesign design) => Names = Labels(design);

    public IReadOnlyList<string> Names { get; }
    public bool Stopped { get; private set; }
    public bool Done => Stopped || Missing().Count == 0;

    static string[] Labels(PadDesign d) => (d switch
    {
        PadDesign.DualSense => "✕ ○ □ △ L1 R1 L2 R2 Create Options L3 R3",
        PadDesign.DualShock => "✕ ○ □ △ L1 R1 L2 R2 Share Options L3 R3",
        PadDesign.SwitchPro => "B A Y X L R ZL ZR − + LS RS",
        PadDesign.Xbox360 => "A B X Y LB RB LT RT Back Start LS RS",
        _ => "A B X Y LB RB LT RT View Menu LS RS",
    } + " ↑ ↓ ← →").Split(' ');

    public void Add(PadState s)
    {
        if (Done) return;
        for (int i = 0; i < Masks.Length; i++)
            if (i == 6 ? s.LT >= Full : i == 7 ? s.RT >= Full : (s.Buttons & Masks[i]) != 0) _seen.Add(Names[i]);
        _left |= Sides(s.LX, s.LY); _right |= Sides(s.RX, s.RY);
    }

    static int Sides(int x, int y) => (x > Far ? 1 : 0) | (x < -Far ? 2 : 0) | (y > Far ? 4 : 0) | (y < -Far ? 8 : 0);

    public void Stop() => Stopped = true;

    public List<string> Missing()
    {
        var l = Names.Where(n => !_seen.Contains(n)).ToList();
        if (_left != 15) l.Add(Lang.T("Joystick gauche", "Left stick"));
        if (_right != 15) l.Add(Lang.T("Joystick droit", "Right stick"));
        return l;
    }

    public string Text()
    {
        var m = Missing(); var list = string.Join(",  ", m);
        return m.Count == 0 ? Lang.T("Tout marche : chaque bouton, gâchette et joystick répond.", "Everything works: every button, trigger and stick responds.")
            : Stopped ? Lang.T($"Pas de réponse : {list}\nSi tu as bien appuyé dessus, il y a un problème.", $"No response: {list}\nIf you did press them, there is a problem.")
            : Lang.T($"Appuie sur tous les boutons, enfonce les gâchettes à fond et fais tourner les joysticks.\nIl reste : {list}", $"Press every button, pull the triggers all the way and rotate the sticks.\nLeft to test: {list}");
    }
}
