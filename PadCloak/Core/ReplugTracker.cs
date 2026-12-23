using System.Collections.Generic;
using System.Linq;

namespace PadCloak.Core;

/// <summary>
/// Dit si une manette doit être rebranchée : les applis qui peuvent la voir ne sont plus les mêmes qu'à son dernier branchement.
/// Revenir au réglage de départ, ou rebrancher la manette, efface le rappel.
/// </summary>
public sealed class ReplugTracker
{
    readonly Dictionary<string, (long Arrived, string Access)> _atArrival = new();

    readonly Dictionary<string, long> _waiting = new();

    /// <summary>La manette vient d'être reconnectée par PadCloak.</summary>
    public void Forget(string key) => _atArrival.Remove(key);

    /// <summary>Qui voit la manette. Tant qu'elle est visible par tous, la liste des applis ne compte pas.</summary>
    static string Access(DeviceGroup d, DriverState s) => !s.Active || !d.IsHiddenIn(s.Hidden) ? "tous"
        : (s.Inverse ? "sauf|" : "seulement|") + string.Join("|", s.Apps.Select(a => a.ToUpperInvariant()).Distinct().OrderBy(a => a, System.StringComparer.Ordinal));

    public bool Needs(DeviceGroup d, DriverState s)
    {
        if (!d.IsGaming || d.Virtual) return false;
        if (!d.Present) { _atArrival.Remove(d.Key); return false; }
        var now = Access(d, s);
        if (!_atArrival.TryGetValue(d.Key, out var a) || a.Arrived != d.Arrived) _atArrival[d.Key] = a = (d.Arrived, now);
        return a.Access != now;
    }

    /// <summary>Manettes qui attendaient un rebranchement et viennent de revenir. Chacune n'est donnée qu'une fois.</summary>
    public List<DeviceGroup> TakeDone(IEnumerable<DeviceGroup> devices, DriverState s)
    {
        var done = new List<DeviceGroup>();
        foreach (var d in devices)
            if (Needs(d, s)) _waiting[d.Key] = d.Arrived;
            else if (d.Present && _waiting.Remove(d.Key, out var before) && before != d.Arrived) done.Add(d);
        return done;
    }
}
