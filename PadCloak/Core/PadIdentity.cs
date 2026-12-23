using System.Collections.Generic;
using System.Linq;

namespace PadCloak.Core;

public enum PadDesign { Xbox, Elite, Xbox360, DualSense, DualShock, SwitchPro }

/// <summary>Retrouve quelle manette branchée se cache derrière une place XInput, et quel dessin lui va.</summary>
public static class PadIdentity
{
    /// <param name="slot">Modèle (VID:PID) annoncé par XInput, ou null.</param>
    public static DeviceGroup? Pick(string? slot, IEnumerable<DeviceGroup> devices)
    {
        var pads = devices.Where(d => d.IsGaming && d.Present).ToList();
        var real = pads.Where(d => !d.Virtual).ToList();
        // Un remappeur montre une fausse manette Xbox 360 : on dessine la vraie qui est derrière.
        if (slot is null or "045E:028E" && pads.Any(d => d.Virtual) && real.Count == 1) return real[0];
        if (real.FirstOrDefault(d => d.Model == slot) is { } exact) return exact;
        // Le pilote Xbox de Windows annonce souvent un modèle générique (02FF).
        var xbox = real.Where(d => d.Model.StartsWith("045E:")).ToList();
        if (slot is null or "045E:02FF" or "0000:0000" && xbox.Count > 0) return xbox.FirstOrDefault();
        return null;
    }

    public static PadDesign Design(string? model) => model switch
    {
        "045E:0B00" or "045E:02E3" or "045E:0B05" or "045E:0B22" => PadDesign.Elite,
        "045E:028E" or "045E:0719" or "045E:0291" => PadDesign.Xbox360,
        "054C:0CE6" or "054C:0DF2" => PadDesign.DualSense,
        { } m when m.StartsWith("054C:") => PadDesign.DualShock,
        { } m when m.StartsWith("057E:") => PadDesign.SwitchPro,
        _ => PadDesign.Xbox,
    };
}
