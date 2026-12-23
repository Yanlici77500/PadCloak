using System.Collections.Generic;

namespace PadCloak.Core;

/// <summary>Prévient une seule fois quand une batterie devient faible, puis attend une recharge.</summary>
public sealed class BatteryWatch
{
    readonly Dictionary<string, int> _low = new();

    /// <summary>true : faible, false : rechargée, null : entre les deux ou inconnue.</summary>
    /// <param name="percent">Pourcentage donné par Windows, s'il existe.</param>
    /// <param name="level">Sinon, niveau XInput de 0 (vide) à 3 (pleine).</param>
    public static bool? IsLow(int? percent, int? level) =>
        percent is { } p ? p <= 15 ? true : p >= 30 ? false : null
        : level is { } l ? l <= 1 ? true : l >= 3 ? false : null : null;

    /// <summary>Vrai à la deuxième lecture faible de suite : une manette qui vient de se connecter annonce parfois « vide ».</summary>
    public bool Tell(string key, bool? low)
    {
        if (low == false) _low.Remove(key);
        if (low != true) { if (_low.TryGetValue(key, out var n) && n < 2) _low.Remove(key); return false; }
        return (_low[key] = _low.TryGetValue(key, out var seen) ? seen + 1 : 1) == 2;
    }
}
