using System;
using System.Runtime.InteropServices;

namespace PadCloak.Core;

[StructLayout(LayoutKind.Sequential)]
public struct PadState
{
    public uint Packet; public ushort Buttons; public byte LT, RT; public short LX, LY, RX, RY;
}

public static class XInput
{
    [StructLayout(LayoutKind.Sequential)] struct Bat { public byte Type, Level; }
    [DllImport("xinput1_4", EntryPoint = "XInputGetBatteryInformation")] static extern uint GetBattery(uint i, byte dev, out Bat b);
    [StructLayout(LayoutKind.Sequential)] struct Vib { public ushort L, R; }
    [DllImport("xinput1_4", EntryPoint = "XInputGetState")] static extern uint GetState(uint i, out PadState s);
    [DllImport("xinput1_4", EntryPoint = "XInputSetState")] static extern uint SetState(uint i, ref Vib v);

    /// <summary>Texte court : « filaire » ou niveau de batterie, vide si Windows ne sait pas.</summary>
    public static string Battery(int i) => GetBattery((uint)i, 0, out var b) != 0 ? "" : b.Type switch
    {
        1 => Lang.T("filaire", "wired"),
        2 or 3 => b.Level switch { 0 => Lang.T("batterie vide", "battery empty"), 1 => Lang.T("batterie faible", "battery low"), 2 => Lang.T("batterie moyenne", "battery medium"), _ => Lang.T("batterie pleine", "battery full") },
        _ => "",
    };

    /// <summary>De 0 (vide) à 3 (pleine) ; null si la manette est filaire ou si Windows ne sait pas.</summary>
    public static int? Level(int i) => GetBattery((uint)i, 0, out var b) == 0 && b.Type is 2 or 3 ? b.Level : null;

    public static PadState? Read(int i) => GetState((uint)i, out var s) == 0 ? s : null;
    public static void Vibrate(int i, bool on) { var v = new Vib { L = on ? (ushort)40000 : (ushort)0, R = on ? (ushort)40000 : (ushort)0 }; SetState((uint)i, ref v); }

    // Fonction sans nom de xinput1_4 : la seule qui donne le modèle de la manette.
    [DllImport("xinput1_4", EntryPoint = "#108")] static extern uint GetCapabilitiesEx(uint one, uint index, uint flags, byte[] caps);

    /// <summary>VID:PID annoncé par XInput pour cette place, ou null.</summary>
    public static string? Model(int i)
    {
        var b = new byte[64]; // la structure fait 32 octets ; le modèle est juste après les 20 premiers
        try { return GetCapabilitiesEx(1, (uint)i, 0, b) == 0 ? $"{BitConverter.ToUInt16(b, 20):X4}:{BitConverter.ToUInt16(b, 22):X4}" : null; }
        catch (EntryPointNotFoundException) { return null; }
    }
}
