using System;

namespace PadCloak.Core;

/// <summary>
/// Surveille une manette posée, pour attraper un drift qui n'arrive que de temps en temps.
/// Un mouvement compte quand un joystick s'éloigne de sa position de repos, et finit quand il y revient.
/// </summary>
public sealed class DriftWatch
{
    public static readonly TimeSpan Length = TimeSpan.FromMinutes(5);
    const double Leave = 8, Back = 5, Held = 50; // en % de la course
    static readonly TimeSpan Calm = TimeSpan.FromSeconds(2), Impatient = TimeSpan.FromSeconds(15), Quiet = TimeSpan.FromSeconds(0.5);

    public sealed class Stick
    {
        public int Moves { get; private set; }
        /// <summary>Plus grande distance au centre atteinte pendant un mouvement.</summary>
        public double Peak { get; private set; }
        public TimeSpan First { get; private set; }
        internal double X, Y;
        bool _away; TimeSpan _lastAway;

        internal double From(short x, short y) => Math.Sqrt((x - X) * (x - X) + (y - Y) * (y - Y)) / 32767 * 100;

        internal void Add(short x, short y, TimeSpan at)
        {
            double d = From(x, y);
            if (!_away && d >= Leave) { _away = true; if (Moves++ == 0) First = at; }
            if (!_away) return;
            Peak = Math.Max(Peak, DriftTest.Percent(x, y));
            if (d >= Back) _lastAway = at; else if (at - _lastAway >= Quiet) _away = false;
        }
    }

    public Stick Left { get; } = new();
    public Stick Right { get; } = new();
    /// <summary>Faux tant que la manette n'est pas posée et calme.</summary>
    public bool Started { get; private set; }
    public bool Done { get; private set; }
    /// <summary>Un bouton ou une gâchette a servi : quelqu'un tenait sans doute la manette.</summary>
    public bool Touched { get; private set; }
    public TimeSpan Elapsed { get; private set; }

    DateTime? _begin, _calmSince;
    DateTime _start;

    public void Add(PadState s, DateTime now)
    {
        if (Done) return;
        if (!Started)
        {
            _begin ??= now;
            bool held = DriftTest.Percent(s.LX, s.LY) >= Held || DriftTest.Percent(s.RX, s.RY) >= Held || s.Buttons != 0;
            if (held || _calmSince == null || Left.From(s.LX, s.LY) >= Back || Right.From(s.RX, s.RY) >= Back)
            {
                _calmSince = now; Left.X = s.LX; Left.Y = s.LY; Right.X = s.RX; Right.Y = s.RY;
                // Jamais calme : le joystick bouge sans arrêt, on compte alors depuis le vrai centre.
                if (now - _begin < Impatient) return;
                Left.X = Left.Y = Right.X = Right.Y = 0;
            }
            else if (now - _calmSince < Calm) return;
            Started = true; _start = now;
        }
        Elapsed = now - _start;
        if (Elapsed >= Length) { Elapsed = Length; Done = true; return; }
        Touched |= s.Buttons != 0 || s.LT > 30 || s.RT > 30;
        Left.Add(s.LX, s.LY, Elapsed); Right.Add(s.RX, s.RY, Elapsed);
    }

    /// <summary>Arrêt avant la fin : ce qui a été vu reste valable.</summary>
    public void Stop() => Done = true;

    static string Clock(TimeSpan t) => $"{(int)t.TotalMinutes}:{t.Seconds:00}";

    public string Progress()
    {
        if (!Started) return Lang.T("Pose la manette et ne la touche plus…", "Put the controller down and don't touch it…");
        int n = Left.Moves + Right.Moves;
        return Lang.T($"Encore {Clock(Length - Elapsed)}. Ne touche pas la manette et reste sur cette page.\n", $"{Clock(Length - Elapsed)} left. Don't touch the controller and stay on this page.\n")
            + (n == 0 ? Lang.T("Rien n'a bougé pour l'instant.", "Nothing has moved so far.") : n == 1 ? Lang.T("1 mouvement vu.", "1 movement seen.") : Lang.T($"{n} mouvements vus.", $"{n} movements seen."));
    }

    public string Result()
    {
        string touched = Touched ? Lang.T("\nUn bouton a été touché : recommence sans tenir la manette pour être sûr.", "\nA button was pressed: try again without holding the controller to be sure.") : "";
        if (Left.Moves + Right.Moves == 0) return Lang.T($"Rien n'a bougé tout seul en {Clock(Elapsed)}.", $"Nothing moved by itself in {Clock(Elapsed)}.") + touched;
        string Line(string fr, string en, Stick s) => Lang.T(fr, en) + (s.Moves == 0 ? Lang.T("rien", "nothing")
            : (s.Moves == 1 ? Lang.T("1 mouvement", "1 movement") : Lang.T($"{s.Moves} mouvements", $"{s.Moves} movements"))
              + Lang.T($", jusqu'à {s.Peak:0} %, le premier à {Clock(s.First)}", $", up to {s.Peak:0}%, the first at {Clock(s.First)}"));
        int zone = DriftTest.DeadZone(Left.Peak, Right.Peak);
        return Line("Joystick gauche : ", "Left stick: ", Left) + "\n" + Line("Joystick droit : ", "Right stick: ", Right) + "\n"
            + (zone < 50 ? Lang.T($"Zone morte pour les cacher : {zone} % (0,{zone:00} si le jeu compte de 0 à 1).", $"Dead zone to hide them: {zone}% (0.{zone:00} if the game counts from 0 to 1).")
                : Lang.T("C'est trop fort pour une zone morte : le joystick est à nettoyer ou à réparer.", "That is too strong for a dead zone: the stick needs cleaning or repair.")) + touched;
    }
}
