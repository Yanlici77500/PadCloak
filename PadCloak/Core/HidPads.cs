using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;

namespace PadCloak.Core;

/// <summary>
/// Lit les manettes PlayStation et Switch Pro directement, car Windows ne les montre pas dans XInput.
/// Lecture seule : rien n'est jamais envoyé à la manette.
/// </summary>
public static class HidPads
{
    public static bool Supports(DeviceGroup d) => d.IsGaming && d.Present && !d.Virtual && Known(d.Model);
    static bool Known(string model) => model is "054C:05C4" or "054C:09CC" or "054C:0CE6" or "054C:0DF2" or "057E:2009";

    /// <summary>Traduit un message brut de la manette en état XInput, ou null si ce message n'est pas connu.</summary>
    /// <param name="length">Taille des messages annoncée par Windows : elle distingue la DualSense en USB (64) du Bluetooth.</param>
    /// <param name="rough">Joysticks non étalonnés : bon pour le dessin, pas pour mesurer le drift.</param>
    public static PadState? Parse(string model, ReadOnlySpan<byte> r, int length, out bool rough)
    {
        rough = false;
        if (r.Length < 10) return null;
        switch (model)
        {
            case "054C:05C4" or "054C:09CC":
                // 0x01 : USB et Bluetooth simple. 0x11 : Bluetooth complet, décalé de deux octets.
                return r[0] == 0x01 ? Sony(r, 1, 5, 8) : r[0] == 0x11 && r.Length >= 12 ? Sony(r, 3, 7, 10) : null;
            case "054C:0CE6" or "054C:0DF2":
                if (r[0] == 0x31 && r.Length >= 12) return Sony(r, 2, 9, 6);
                return r[0] != 0x01 ? null : length == 64 && r.Length >= 11 ? Sony(r, 1, 8, 5) : Sony(r, 1, 5, 8);
            case "057E:2009":
                rough = r[0] == 0x30;
                return r[0] == 0x3F && r.Length >= 12 ? SwitchSimple(r) : rough && r.Length >= 12 ? SwitchFull(r) : null;
            default: return null;
        }
    }

    static readonly ushort[] Hat = { 1, 1 | 8, 8, 8 | 2, 2, 2 | 4, 4, 4 | 1 }; // haut, puis dans le sens des aiguilles d'une montre

    static PadState Sony(ReadOnlySpan<byte> r, int sticks, int buttons, int triggers)
    {
        int a = r[buttons], b = r[buttons + 1], m = (a & 15) < 8 ? Hat[a & 15] : 0;
        void On(int value, int bit, int mask, ref int to) { if ((value & bit) != 0) to |= mask; }
        On(a, 0x20, 0x1000, ref m); On(a, 0x40, 0x2000, ref m); On(a, 0x10, 0x4000, ref m); On(a, 0x80, 0x8000, ref m); // croix, rond, carré, triangle
        On(b, 0x01, 0x100, ref m); On(b, 0x02, 0x200, ref m); On(b, 0x10, 0x20, ref m); On(b, 0x20, 0x10, ref m); On(b, 0x40, 0x40, ref m); On(b, 0x80, 0x80, ref m);
        return new PadState { Buttons = (ushort)m, LX = Axis(r[sticks]), LY = Flip(Axis(r[sticks + 1])), RX = Axis(r[sticks + 2]), RY = Flip(Axis(r[sticks + 3])), LT = r[triggers], RT = r[triggers + 1] };
    }

    /// <summary>Un octet, centre à 128. Le demi-pas évite de voir du drift sur une manette au repos.</summary>
    static short Axis(byte v) => (short)(v == 128 ? 0 : v > 128 ? (v - 128) * 32767 / 127 : (v - 128) * 256);
    static short Flip(short v) => (short)Math.Min(32767, -(int)v);

    static PadState SwitchSimple(ReadOnlySpan<byte> r)
    {
        int a = r[1], b = r[2], m = r[3] < 8 ? Hat[r[3]] : 0;
        // Par position, comme XInput : le bouton du bas est B chez Nintendo.
        foreach (var (value, bit, mask) in new[] { (a, 1, 0x1000), (a, 2, 0x2000), (a, 4, 0x4000), (a, 8, 0x8000), (a, 0x10, 0x100), (a, 0x20, 0x200), (b, 1, 0x20), (b, 2, 0x10), (b, 4, 0x40), (b, 8, 0x80) })
            if ((value & bit) != 0) m |= mask;
        static short Wide(ReadOnlySpan<byte> r, int i) => (short)((r[i] | r[i + 1] << 8) - 0x8000);
        return new PadState { Buttons = (ushort)m, LX = Wide(r, 4), LY = Flip(Wide(r, 6)), RX = Wide(r, 8), RY = Flip(Wide(r, 10)), LT = (byte)((a & 0x40) != 0 ? 255 : 0), RT = (byte)((a & 0x80) != 0 ? 255 : 0) };
    }

    static PadState SwitchFull(ReadOnlySpan<byte> r)
    {
        int a = r[3], c = r[4], b = r[5], m = 0;
        foreach (var (value, bit, mask) in new[] { (a, 4, 0x1000), (a, 8, 0x2000), (a, 1, 0x4000), (a, 2, 0x8000), (a, 0x40, 0x200), (b, 0x40, 0x100), (c, 1, 0x20), (c, 2, 0x10), (c, 8, 0x40), (c, 4, 0x80), (b, 2, 1), (b, 1, 2), (b, 8, 4), (b, 4, 8) })
            if ((value & bit) != 0) m |= mask;
        static short Raw(int v) => (short)Math.Clamp((v - 2048) * 32767 / 1500, -32767, 32767); // course habituelle ; l'étalonnage reste dans la manette
        static (short X, short Y) Stick(ReadOnlySpan<byte> r, int i) => (Raw(r[i] | (r[i + 1] & 15) << 8), Raw(r[i + 1] >> 4 | r[i + 2] << 4));
        var (left, right) = (Stick(r, 6), Stick(r, 9));
        return new PadState { Buttons = (ushort)m, LX = left.X, LY = left.Y, RX = right.X, RY = right.Y, LT = (byte)((b & 0x80) != 0 ? 255 : 0), RT = (byte)((a & 0x80) != 0 ? 255 : 0) };
    }
}

/// <summary>Garde ouvertes les manettes demandées et retient leur dernier état.</summary>
public sealed class HidPadReader : IDisposable
{
    [DllImport("hid")] static extern bool HidD_GetPreparsedData(SafeFileHandle h, out IntPtr data);
    [DllImport("hid")] static extern bool HidD_FreePreparsedData(IntPtr data);
    [DllImport("hid")] static extern int HidP_GetCaps(IntPtr data, [Out] ushort[] caps);

    sealed class Pad
    {
        public readonly CancellationTokenSource Stop = new();
        public PadState? State; public bool Rough; public volatile bool Dead;
    }

    readonly Dictionary<string, Pad> _pads = new();

    /// <summary>Ouvre les nouvelles manettes et ferme celles qui ne sont plus demandées.</summary>
    public void Sync(IReadOnlyList<DeviceGroup> wanted)
    {
        foreach (var key in _pads.Where(p => p.Value.Dead || wanted.All(d => d.Key != p.Key)).Select(p => p.Key).ToList()) { _pads[key].Stop.Cancel(); _pads.Remove(key); }
        foreach (var d in wanted.Where(d => !_pads.ContainsKey(d.Key)))
            if (Open(d) is var (stream, length))
            {
                var pad = _pads[d.Key] = new Pad();
                _ = Task.Run(() => Pump(pad, d.Model, stream, length));
            }
    }

    public (PadState State, bool Rough)? Read(string key)
    {
        if (!_pads.TryGetValue(key, out var p)) return null;
        lock (p) return p.Dead || p.State is not { } s ? null : (s, p.Rough);
    }

    public void Dispose() { foreach (var p in _pads.Values) p.Stop.Cancel(); _pads.Clear(); }

    /// <param name="any">Accepte aussi ce qui n'est pas une manette (essais).</param>
    /// <summary>Null si la manette est prise par une autre appli, comme DS4Windows en mode exclusif.</summary>
    public static (FileStream Stream, int Length)? Open(DeviceGroup d, bool any = false)
    {
        foreach (var link in DeviceScanner.HidLinks(d))
        {
            var h = Native.CreateFileW(link, 0x80000000, 3, IntPtr.Zero, 3, 0x40000000, IntPtr.Zero);
            if (!h.IsInvalid && HidD_GetPreparsedData(h, out var data))
            {
                var caps = new ushort[32]; HidP_GetCaps(data, caps); HidD_FreePreparsedData(data); // usage, page, puis taille des messages reçus
                if (caps[2] > 0 && (any || caps[1] == 1 && caps[0] is 4 or 5)) return (new FileStream(h, FileAccess.Read, 1, true), caps[2]);
            }
            h.Dispose();
        }
        return null;
    }

    static async Task Pump(Pad pad, string model, FileStream stream, int length)
    {
        var buffer = new byte[length];
        try
        {
            while (await stream.ReadAsync(buffer, pad.Stop.Token) is var n and > 0)
                if (HidPads.Parse(model, buffer.AsSpan(0, n), length, out bool rough) is { } s) lock (pad) { pad.State = s; pad.Rough = rough; }
        }
        catch (Exception e) when (e is IOException or OperationCanceledException or ObjectDisposedException or UnauthorizedAccessException) { } // débranchée, ou page quittée
        finally { pad.Dead = true; stream.Dispose(); }
    }
}
