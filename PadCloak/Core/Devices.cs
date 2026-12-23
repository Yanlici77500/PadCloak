using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace PadCloak.Core;

public enum DeviceKind { Gamepad, KeyboardMouse, Audio, Other }
public enum Visibility3 { Visible, Blocked, Unknown }

/// <summary>Un appareil physique, avec tous les nœuds Windows à masquer pour le cacher vraiment.</summary>
public sealed record DeviceGroup(string Key, string Name, string Model, DeviceKind Kind, bool Present, bool Virtual,
    IReadOnlyList<string> HidNodes, IReadOnlyList<string> ExtraNodes)
{
    /// <summary>Date du dernier branchement selon Windows ; change à chaque rebranchement.</summary>
    public long Arrived { get; init; }
    /// <summary>Batterie en %, quand Windows la connaît (Bluetooth surtout).</summary>
    public int? Battery { get; init; }
    public bool IsGaming => Kind == DeviceKind.Gamepad;
    public IEnumerable<string> AllNodes => HidNodes.Concat(ExtraNodes).Distinct(StringComparer.OrdinalIgnoreCase);

    /// <summary>Une entrée du pilote peut se terminer par « !session » ; ce suffixe ne fait pas partie du nœud.</summary>
    public static string NodeOf(string entry) { int i = entry.IndexOf('!'); return i > 0 ? entry[..i] : entry; }

    public bool IsHiddenIn(IEnumerable<string> hidden)
    {
        var set = new HashSet<string>(hidden.Select(NodeOf), StringComparer.OrdinalIgnoreCase);
        return HidNodes.Count > 0 && HidNodes.All(set.Contains);
    }

    public bool Owns(string entry) => AllNodes.Contains(NodeOf(entry), StringComparer.OrdinalIgnoreCase);
}

public static class DeviceScanner
{
    const string HidClass = "{745a17a0-74d3-11d0-b6fe-00a0c90f57da}";
    static readonly Guid XusbClass = new("d61ca365-5af4-4486-998b-9db4734c6ca3");
    static Guid HidInterface = new("4d1e55b2-f16f-11cf-88cb-001111000030");
    static Guid XusbInterface = new("ec87f1e3-c13b-4100-b5f7-8b84d54260cb");
    static readonly Guid SystemContainer = new("00000000-0000-0000-ffff-ffffffffffff");

    static DevPropKey Desc = new("a45c254e-df1c-4efd-8020-67d146a850e0", 2), HwIds = new("a45c254e-df1c-4efd-8020-67d146a850e0", 3),
        ClassGuid = new("a45c254e-df1c-4efd-8020-67d146a850e0", 10), Friendly = new("a45c254e-df1c-4efd-8020-67d146a850e0", 14),
        BusDesc = new("540b947e-8b40-45bc-a8a2-6a0b894cbda2", 4), Container = new("8c7ed206-3f8a-4827-b3ab-ae9e1faefc6c", 2),
        ParentKey = new("4340a6c5-93fa-4706-972c-7b648008a5a7", 8), LastParent = new("83da6326-97a6-4088-9453-a1923f573b29", 10),
        LastArrival = new("83da6326-97a6-4088-9453-a1923f573b29", 102),
        BatteryKey = new("104ea319-6ee2-4701-bd47-8ddbf425bbe5", 2);

    public static List<DeviceGroup> Scan()
    {
        var nodes = IdList(HidClass, 0x200)
            .Where(id => id.StartsWith(@"HID\", StringComparison.OrdinalIgnoreCase))
            .Select(id => (Id: id, Container: Guid_(id, ref Container), Present: IsPresent(id)))
            .ToList();

        // Les vrais nœuds clavier/souris sont dans une autre classe Windows ; ils servent juste à reconnaître l'appareil.
        var inputs = new[] { "{4d36e96b-e325-11ce-bfc1-08002be10318}", "{4d36e96f-e325-11ce-bfc1-08002be10318}" }
            .SelectMany(c => IdList(c, 0x200)).Select(id => Guid_(id, ref Container))
            .Where(c => c != Guid.Empty && c != SystemContainer).ToHashSet();

        var result = new List<DeviceGroup>();
        foreach (var g in nodes.GroupBy(n => n.Container == Guid.Empty || n.Container == SystemContainer ? n.Id : n.Container.ToString("B")))
        {
            // Quand l'appareil est branché, ses anciens nœuds (autre port) ne comptent plus.
            bool present = g.Any(n => n.Present);
            var ids = g.Where(n => n.Present == present).Select(n => n.Id).ToList();
            var d = Build(g.Key, ids, present, g.First().Container);
            result.Add(d.Kind == DeviceKind.Other && inputs.Contains(g.First().Container) ? d with { Kind = DeviceKind.KeyboardMouse } : d);
        }
        return result.OrderByDescending(d => d.IsGaming).ThenByDescending(d => d.Present)
            .ThenBy(d => d.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(d => d.Key, StringComparer.Ordinal).ToList();
    }

    static DeviceGroup Build(string key, List<string> ids, bool present, Guid container)
    {
        var hw = ids.SelectMany(id => Strings(id, ref HwIds)).ToList();
        var extra = new List<string>();
        var top = ids[0];
        bool isVirtual = false;
        foreach (var id in ids)
        {
            var chain = Ancestors(id).ToList();
            if (chain.FirstOrDefault(c => HasInterface(c, ref XusbInterface)) is { } xusb) extra.Add(xusb);
            var last = chain.FirstOrDefault(c => !Regex.IsMatch(c, @"^(HID|USB|BTH\w*|VHF)\\", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));
            if (last != null && Regex.IsMatch(last, @"^(ROOT|SWD)\\", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)) isVirtual = true;
        }
        if (container != Guid.Empty && container != SystemContainer)
        {
            foreach (var a in Ancestors(ids[0])) { if (Guid_(a, ref Container) == container) top = a; else break; }
            // Le parent n'est masqué que si tout ce qu'il porte est déjà dans la liste.
            var cls = Guid_(top, ref ClassGuid);
            if (top != ids[0] && (cls == new Guid(HidClass) || cls == XusbClass) && ChildCount(top) == ids.Count) extra.Add(top);
        }
        var kind = Classify(hw);
        var model = ModelOf(top) ?? ids.Select(ModelOf).FirstOrDefault(m => m != null) ?? "";
        return new(key, NameOf(top, ids[0], model), model, kind, present, isVirtual, ids,
            extra.Except(ids, StringComparer.OrdinalIgnoreCase).Distinct(StringComparer.OrdinalIgnoreCase).ToList())
            { Arrived = ids.Max(id => Prop(id, ref LastArrival) is { Length: 8 } b ? BitConverter.ToInt64(b) : 0), Battery = present ? BatteryOf(ids[0], top) : null };
    }

    static int? BatteryOf(string id, string top)
    {
        foreach (var a in Ancestors(id))
        {
            if (Prop(a, ref BatteryKey) is { Length: 1 } b && b[0] <= 100) return b[0];
            if (a == top) break;
        }
        return null;
    }

    public static DeviceKind Classify(IEnumerable<string> hardwareIds)
    {
        var hw = string.Join("\n", hardwareIds).ToUpperInvariant();
        if (hw.Contains("HID_DEVICE_SYSTEM_GAME") || Regex.IsMatch(hw, @"UP:0001_U:000[45]\b|UP:0005_")
            || Regex.IsMatch(hw, "VID_28DE&PID_(1205|1142)")) return DeviceKind.Gamepad;
        if (Regex.IsMatch(hw, @"UP:0001_U:000[26]\b")) return DeviceKind.KeyboardMouse;
        if (Regex.IsMatch(hw, @"UP:000B_")) return DeviceKind.Audio;
        return DeviceKind.Other;
    }

    /// <summary>VID:PID, en USB (VID_045E&amp;PID_0B12) comme en Bluetooth (VID&amp;02045E_PID&amp;0B13).</summary>
    public static string? ModelOf(string id)
    {
        var m = Regex.Match(id, @"VID[_&][0-9A-F]{0,4}?([0-9A-F]{4})[&_]PID[_&]([0-9A-F]{4})", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        return m.Success ? $"{m.Groups[1].Value}:{m.Groups[2].Value}".ToUpperInvariant() : null;
    }

    static readonly Dictionary<string, string> Known = new()
    {
        ["045E:028E"] = "Manette Xbox 360", ["045E:0719"] = "Manette Xbox 360 sans fil", ["045E:02D1"] = "Manette Xbox One",
        ["045E:02DD"] = "Manette Xbox One", ["045E:02EA"] = "Manette Xbox One S", ["045E:02FD"] = "Manette Xbox One S (Bluetooth)",
        ["045E:0B00"] = "Manette Xbox Elite 2", ["045E:0B12"] = "Manette Xbox Series", ["045E:0B13"] = "Manette Xbox Series (Bluetooth)",
        ["054C:0268"] = "DualShock 3", ["054C:05C4"] = "DualShock 4", ["054C:09CC"] = "DualShock 4", ["054C:0CE6"] = "DualSense",
        ["054C:0DF2"] = "DualSense Edge", ["057E:2009"] = "Manette Switch Pro", ["057E:2006"] = "Joy-Con gauche", ["057E:2007"] = "Joy-Con droit",
        ["28DE:1205"] = "Steam Deck", ["28DE:1142"] = "Steam Controller",
    };

    /// <summary>Nom d'un modèle connu, dans la langue choisie.</summary>
    public static string? KnownName(string model)
    {
        if (!Known.TryGetValue(model, out var n)) return null;
        // Même ordre partout : « Manette », « sans fil », « gauche », « droit ».
        var w = Lang.Instance.Code switch
        {
            "fr" => null,
            "es" => new[] { "Mando ", " inalámbrico", "izquierdo", "derecho" },
            "pt" => new[] { "Controle ", " sem fio", "esquerdo", "direito" },
            "it" => new[] { "Controller ", " wireless", "sinistro", "destro" },
            "pl" => new[] { "Kontroler ", " bezprzewodowy", "(lewy)", "(prawy)" },
            "ru" => new[] { "Геймпад ", " (беспроводной)", "(левый)", "(правый)" },
            "tr" => new[] { "", " Kablosuz", "(sol)", "(sağ)" },
            var c => new[] { "", " Wireless", c == "de" ? "(links)" : "(left)", c == "de" ? "(rechts)" : "(right)" },
        };
        if (w == null) return n;
        bool pad = n.StartsWith("Manette ");
        n = n.Replace("Manette ", w[0]).Replace(" sans fil", w[1]).Replace("gauche", w[2]).Replace("droit", w[3]);
        if (!pad || w[0].Length > 0) return n;
        var word = Lang.Instance.Code switch { "de" => " Controller", "tr" => " kolu", _ => " controller" }; int bt = n.IndexOf(" (Bluetooth)");
        return bt < 0 ? n + word : n.Insert(bt, word);
    }

    static string NameOf(string top, string child, string model)
    {
        if (KnownName(model) is { } known) return known;
        var names = new[] { Text(top, ref Friendly), Text(top, ref BusDesc), Text(child, ref BusDesc), Text(top, ref Desc), Text(child, ref Desc) }
            .Where(n => n.Length > 0).ToList();
        return names.FirstOrDefault(n => !Regex.IsMatch(n, "^(controller|game ?pad|usb.*(device|composite)|p.riph.rique|hid|appareil hid|contr.leur syst.me)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            ?? names.FirstOrDefault() ?? Lang.T("Appareil inconnu", "Unknown device");
    }

    /// <summary>Adresses à ouvrir pour lire l'appareil directement.</summary>
    public static List<string> HidLinks(DeviceGroup d) => d.HidNodes.SelectMany(id => Interfaces(id, ref HidInterface)).ToList();

    /// <summary>Essaie réellement d'ouvrir l'appareil, comme le ferait un jeu.</summary>
    public static Visibility3 Probe(DeviceGroup d)
    {
        if (!d.Present) return Visibility3.Unknown;
        bool opened = false, blocked = false;
        foreach (var id in d.HidNodes)
            foreach (var link in Interfaces(id, ref HidInterface))
            {
                using var h = Native.CreateFileW(link, 0, 7, IntPtr.Zero, 3, 0, IntPtr.Zero);
                if (!h.IsInvalid) opened = true;
                else if (Marshal.GetLastWin32Error() == 5) blocked = true;
            }
        return opened ? Visibility3.Visible : blocked ? Visibility3.Blocked : Visibility3.Unknown;
    }

    // --- Accès au gestionnaire de configuration Windows ---

    static List<string> IdList(string filter, uint flags)
    {
        if (Native.CM_Get_Device_ID_List_SizeW(out uint len, filter, flags) != 0) return new();
        var buf = new char[len + 1024];
        if (Native.CM_Get_Device_ID_ListW(filter, buf, (uint)buf.Length, flags) != 0) return new();
        return new string(buf).Split('\0', StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    static List<string> Interfaces(string id, ref Guid cls)
    {
        if (Native.CM_Get_Device_Interface_List_SizeW(out uint len, ref cls, id, 0) != 0 || len <= 1) return new();
        var buf = new char[len];
        return Native.CM_Get_Device_Interface_ListW(ref cls, id, buf, len, 0) != 0 ? new()
            : new string(buf).Split('\0', StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    static bool HasInterface(string id, ref Guid cls) => Interfaces(id, ref cls).Count > 0;
    static bool IsPresent(string id) => Native.CM_Locate_DevNodeW(out _, id, 0) == 0;

    static IEnumerable<string> Ancestors(string id)
    {
        yield return id;
        for (int i = 0; i < 12; i++)
        {
            var p = Text(id, ref ParentKey);
            if (p.Length == 0) p = Text(id, ref LastParent);
            if (p.Length == 0) yield break;
            yield return id = p;
        }
    }

    static int ChildCount(string id)
    {
        if (Native.CM_Locate_DevNodeW(out uint n, id, 0) != 0 || Native.CM_Get_Child(out uint c, n, 0) != 0) return 0;
        int count = 1;
        while (Native.CM_Get_Sibling(out c, c, 0) == 0) count++;
        return count;
    }

    static byte[] Prop(string id, ref DevPropKey key)
    {
        if (Native.CM_Locate_DevNodeW(out uint n, id, 1) != 0) return Array.Empty<byte>();
        uint size = 0;
        Native.CM_Get_DevNode_PropertyW(n, ref key, out _, null, ref size, 0);
        if (size == 0) return Array.Empty<byte>();
        var b = new byte[size];
        return Native.CM_Get_DevNode_PropertyW(n, ref key, out _, b, ref size, 0) == 0 ? b : Array.Empty<byte>();
    }

    static string[] Strings(string id, ref DevPropKey key) =>
        Encoding.Unicode.GetString(Prop(id, ref key)).Split('\0', StringSplitOptions.RemoveEmptyEntries);
    static string Text(string id, ref DevPropKey key) => (Strings(id, ref key).FirstOrDefault() ?? "").Trim();
    static Guid Guid_(string id, ref DevPropKey key) { var b = Prop(id, ref key); return b.Length == 16 ? new Guid(b) : Guid.Empty; }
}
