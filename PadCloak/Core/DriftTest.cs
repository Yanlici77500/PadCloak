using System;

namespace PadCloak.Core;

public enum DriftPhase { Move, Release, Measure, Done }

/// <summary>Résultat gardé pour comparer avant et après un recalibrage. Valeurs en % de la course du joystick.</summary>
public sealed class DriftRecord
{
    public DateTime Date { get; set; }
    public double Left { get; set; }
    public double Right { get; set; }
}

/// <summary>
/// Mesure où les joysticks s'arrêtent quand on les lâche. Trois essais, on garde le pire :
/// un joystick usé ne revient pas chaque fois au même endroit.
/// </summary>
public sealed class DriftTest
{
    public const int Rounds = 3;
    const double Moved = 60, Held = 50;
    static readonly TimeSpan Settle = TimeSpan.FromSeconds(1), Length = TimeSpan.FromSeconds(1.5), GiveUp = TimeSpan.FromSeconds(12);

    public DriftPhase Phase { get; private set; } = DriftPhase.Move;
    public int Round { get; private set; } = 1;
    public double Left { get; private set; }
    public double Right { get; private set; }
    /// <summary>Un joystick est resté loin du centre : cassé, ou tenu par le joueur.</summary>
    public bool Stuck { get; private set; }

    bool _leftMoved, _rightMoved;
    double _left, _right;
    DateTime _since, _start;

    /// <summary>Distance au centre, de 0 à 100.</summary>
    public static double Percent(short x, short y) => Math.Min(100, Math.Sqrt((double)x * x + (double)y * y) / 32767 * 100);

    public void Add(PadState s, DateTime now)
    {
        double l = Percent(s.LX, s.LY), r = Percent(s.RX, s.RY);
        bool held = l >= Held || r >= Held;
        switch (Phase)
        {
            case DriftPhase.Move:
                _leftMoved |= l >= Moved; _rightMoved |= r >= Moved;
                if (_leftMoved && _rightMoved) { Phase = DriftPhase.Release; _since = _start = now; }
                break;
            case DriftPhase.Release:
                if (!held) { if (now - _since >= Settle) { Phase = DriftPhase.Measure; _since = now; _left = l; _right = r; } break; }
                _since = now;
                if (now - _start >= GiveUp) { Left = Math.Max(Left, l); Right = Math.Max(Right, r); Stuck = true; Phase = DriftPhase.Done; }
                break;
            case DriftPhase.Measure:
                if (held) { Phase = DriftPhase.Release; _since = _start = now; break; } // retouché : on attend de nouveau
                _left = Math.Max(_left, l); _right = Math.Max(_right, r);
                if (now - _since < Length) break;
                Left = Math.Max(Left, _left); Right = Math.Max(Right, _right);
                if (Round == Rounds) { Phase = DriftPhase.Done; break; }
                Round++; Phase = DriftPhase.Move; _leftMoved = _rightMoved = false;
                break;
        }
    }

    public string Instruction() => Phase == DriftPhase.Move
        ? Lang.T($"Essai {Round} sur {Rounds} : fais faire un grand tour aux deux joysticks, puis lâche-les.", $"Try {Round} of {Rounds}: move both sticks in a full circle, then let go.")
        : Lang.T($"Essai {Round} sur {Rounds} : lâche tout, ne touche plus à la manette…", $"Try {Round} of {Rounds}: let go and don't touch the controller…");

    // Repères : beaucoup de jeux ignorent d'eux-mêmes les 24 premiers % (valeur conseillée par Microsoft pour XInput).
    public static string Verdict(double p) => p < 10 ? Lang.T("normal", "normal") : p < 24 ? Lang.T("un peu de drift", "slight drift") : Lang.T("drift important", "strong drift");

    /// <summary>Zone morte qui couvre le pire des deux joysticks, avec une petite marge.</summary>
    public static int DeadZone(double left, double right) => (int)Math.Ceiling(Math.Max(left, right)) + 3;

    public string Result(DriftRecord? before)
    {
        if (Stuck) return Lang.T("Un joystick est resté loin du centre. Si tu le tenais, recommence. Sinon, il est à réparer.", "A stick stayed far from the center. If you were holding it, try again. Otherwise, it needs repair.");
        string Line(string fr, string en, double now, double? old) => Lang.T(fr, en) + $"{now:0} %, " + Verdict(now) + (old is { } o ? Lang.T($" (avant : {o:0} %)", $" (before: {o:0} %)") : "");
        int zone = DeadZone(Left, Right);
        return Line("Joystick gauche : ", "Left stick: ", Left, before?.Left) + "\n" + Line("Joystick droit : ", "Right stick: ", Right, before?.Right) + "\n"
            + Lang.T($"Zone morte conseillée dans le jeu : {zone} % (0,{zone:00} si le jeu compte de 0 à 1).", $"Suggested dead zone in the game: {zone}% (0.{zone:00} if the game counts from 0 to 1).");
    }

    public static string Last(DriftRecord r) => Lang.T($"Dernière mesure, le {r.Date:dd/MM/yyyy} : gauche {r.Left:0} %, droit {r.Right:0} %.", $"Last measured on {r.Date:yyyy-MM-dd}: left {r.Left:0}%, right {r.Right:0}%.");
}
