using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace PadCloak.Core;

/// <summary>Photo complète de la configuration du pilote.</summary>
public sealed record DriverState(bool Active, bool Inverse, IReadOnlyList<string> Hidden, IReadOnlyList<string> Apps)
{
    public static readonly DriverState Empty = new(false, false, Array.Empty<string>(), Array.Empty<string>());

    public static bool SameList(IEnumerable<string> a, IEnumerable<string> b) =>
        new HashSet<string>(a, StringComparer.OrdinalIgnoreCase).SetEquals(b);

    public bool SameAs(DriverState o) =>
        Active == o.Active && Inverse == o.Inverse && SameList(Hidden, o.Hidden) && SameList(Apps, o.Apps);
}

public sealed class DriverMissingException : Exception { }
public sealed class DriverBusyException : Exception { }

public interface IHideDriver
{
    /// <summary>Lit l'état puis, si <paramref name="change"/> est fourni, applique le nouvel état dans la même ouverture.</summary>
    (DriverState Before, DriverState After) Transact(Func<DriverState, DriverState>? change = null);
}

/// <summary>
/// Accès au pilote HidHide. Il n'accepte qu'un client à la fois : on l'ouvre donc
/// quelques millisecondes par opération, sans jamais le garder.
/// </summary>
public sealed class HidHideDriver : IHideDriver
{
    const string DevicePath = @"\\.\HidHide";

    static uint Ctl(uint function) => (32769u << 16) | (1u << 14) | (function << 2);
    static readonly uint GetApps = Ctl(2048), SetApps = Ctl(2049), GetHidden = Ctl(2050), SetHidden = Ctl(2051),
        GetActive = Ctl(2052), SetActive = Ctl(2053), GetInverse = Ctl(2054), SetInverse = Ctl(2055);

    public (DriverState Before, DriverState After) Transact(Func<DriverState, DriverState>? change = null)
    {
        using var h = Open();
        var before = Read(h);
        if (change == null) return (before, before);
        var next = change(before);
        // Les applis autorisées d'abord : elles ne perdent jamais l'accès, même un instant.
        if (!DriverState.SameList(before.Apps, next.Apps)) WriteList(h, SetApps, next.Apps);
        if (before.Inverse != next.Inverse) WriteBool(h, SetInverse, next.Inverse);
        if (!DriverState.SameList(before.Hidden, next.Hidden)) WriteList(h, SetHidden, next.Hidden);
        if (before.Active != next.Active) WriteBool(h, SetActive, next.Active);
        var after = Read(h);
        if (!after.SameAs(next)) throw new InvalidOperationException(Lang.T("Le pilote n'a pas enregistré tous les réglages demandés.", "The driver did not save all the requested settings."));
        return (before, after);
    }

    static SafeFileHandle Open()
    {
        for (int attempt = 0; ; attempt++)
        {
            var h = Native.CreateFileW(DevicePath, 0x80000000, 7, IntPtr.Zero, 3, 0x80, IntPtr.Zero);
            if (!h.IsInvalid) return h;
            int err = Marshal.GetLastWin32Error();
            h.Dispose();
            if (err is 2 or 3) throw new DriverMissingException();
            if (err is not (5 or 32 or 170)) throw new Win32Exception(err);
            if (attempt >= 9) throw new DriverBusyException();
            Thread.Sleep(60);
        }
    }

    static DriverState Read(SafeFileHandle h) =>
        new(ReadBool(h, GetActive), ReadBool(h, GetInverse), ReadList(h, GetHidden), ReadList(h, GetApps));

    static bool ReadBool(SafeFileHandle h, uint code)
    {
        var b = new byte[1];
        Io(h, code, null, b);
        return b[0] != 0;
    }

    static void WriteBool(SafeFileHandle h, uint code, bool v) => Io(h, code, new[] { v ? (byte)1 : (byte)0 }, null);

    static List<string> ReadList(SafeFileHandle h, uint code)
    {
        uint size = Io(h, code, null, null);
        if (size == 0) return new();
        var b = new byte[size];
        uint got = Io(h, code, null, b);
        return MultiSz.Decode(b, (int)Math.Min(got, size));
    }

    static void WriteList(SafeFileHandle h, uint code, IEnumerable<string> items) => Io(h, code, MultiSz.Encode(items), null);

    static uint Io(SafeFileHandle h, uint code, byte[]? input, byte[]? output)
    {
        if (!Native.DeviceIoControl(h, code, input, (uint)(input?.Length ?? 0), output, (uint)(output?.Length ?? 0), out uint n, IntPtr.Zero))
            throw new Win32Exception(Marshal.GetLastWin32Error());
        return n;
    }
}

/// <summary>Pilote en mémoire : mode démo et tests. Ne touche à rien.</summary>
public sealed class MemoryDriver : IHideDriver
{
    public DriverState State = DriverState.Empty;
    public Exception? Fail;

    public (DriverState Before, DriverState After) Transact(Func<DriverState, DriverState>? change = null)
    {
        if (Fail != null) throw Fail;
        var before = State;
        if (change != null) State = change(before);
        return (before, State);
    }
}

public static class MultiSz
{
    public static byte[] Encode(IEnumerable<string> items)
    {
        var sb = new StringBuilder();
        foreach (var s in items.Where(s => !string.IsNullOrEmpty(s)).Distinct(StringComparer.OrdinalIgnoreCase)) sb.Append(s).Append('\0');
        if (sb.Length == 0) sb.Append('\0');
        return Encoding.Unicode.GetBytes(sb.Append('\0').ToString());
    }

    public static List<string> Decode(byte[] b, int length) =>
        Encoding.Unicode.GetString(b, 0, length & ~1).Split('\0', StringSplitOptions.RemoveEmptyEntries).ToList();
}
