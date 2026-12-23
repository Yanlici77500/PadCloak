using System.Collections.Generic;
using System.Linq;

namespace PadCloak.Core;

/// <summary>Un jeu qui attend, pour démarrer, que ses manettes aient été débranchées puis rebranchées.</summary>
public sealed record PendingLaunch(Profile Profile, IReadOnlyList<DeviceGroup> Pads)
{
    public bool Ready(IReadOnlyList<DeviceGroup> now) => Pads.All(p => IsBack(p, now.FirstOrDefault(d => d.Key == p.Key)));
    public static bool IsBack(DeviceGroup before, DeviceGroup? now) => now is { Present: true } && now.Arrived != before.Arrived;
}
