using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace PadCloak.Core;

/// <summary>Un remappeur montre une copie de la manette : si la vraie reste visible, les jeux en voient deux.</summary>
/// <param name="Apps">Fichiers du remappeur, à autoriser pour qu'il garde l'accès à la vraie manette.</param>
/// <param name="Pads">Vraies manettes encore visibles.</param>
public sealed record DoubleHint(string Tool, IReadOnlyList<string> Apps, IReadOnlyList<DeviceGroup> Pads)
{
    public bool SameAs(DoubleHint? o) => o != null && Tool == o.Tool && Apps.SequenceEqual(o.Apps) && Pads.Select(p => p.Key).SequenceEqual(o.Pads.Select(p => p.Key));
}

public static class DoublePad
{
    /// <summary>Début du nom de leurs programmes, et modèles qu'ils servent à convertir (vide : tous).</summary>
    static readonly (string Tool, string Process, string[] Makes)[] Tools =
    {
        ("DS4Windows", "DS4Windows", new[] { "054C:", "057E:" }), ("DualSenseX", "DSX", new[] { "054C:" }), ("DualSenseX", "DualSenseX", new[] { "054C:" }),
        ("BetterJoy", "BetterJoy", new[] { "057E:" }), ("reWASD", "reWASD", Array.Empty<string>()),
    };

    /// <summary>Remappeurs ouverts, avec tous leurs programmes : certains en ont plusieurs.</summary>
    public static List<(string Tool, List<string> Files)> Running(IEnumerable<string>? files = null) =>
        (files ?? OpenFiles()).Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(f => (File: f, Tools.FirstOrDefault(t => Path.GetFileName(f).StartsWith(t.Process, StringComparison.OrdinalIgnoreCase)).Tool))
            .Where(x => x.Tool != null).GroupBy(x => x.Tool).Select(g => (g.Key, g.Select(x => x.File).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList())).ToList();

    static IEnumerable<string> OpenFiles()
    {
        foreach (var p in Process.GetProcesses())
            using (p)
                if (Tools.Any(t => p.ProcessName.StartsWith(t.Process, StringComparison.OrdinalIgnoreCase)) && AppPaths.OfProcess(p.Id) is { } f) yield return f;
    }

    public static DoubleHint? Find(Engine e, Func<List<(string Tool, List<string> Files)>>? running = null)
    {
        var s = e.State;
        if (e.Status != DriverStatus.Ok || s.Inverse || e.Config.IgnoreDouble || e.ActiveProfile != null || e.Config.Restore != null) return null;
        var pads = e.Devices.Where(d => d.IsGaming && d.Present).ToList();
        if (!pads.Any(d => d.Virtual)) return null;
        var seen = pads.Where(d => !d.Virtual && !(s.Active && d.IsHiddenIn(s.Hidden))).ToList();
        if (seen.Count == 0) return null;
        foreach (var (tool, files) in (running ?? (() => Running()))())
        {
            var makes = Tools.First(t => t.Tool == tool).Makes;
            var mine = seen.Where(d => makes.Length == 0 || makes.Any(m => d.Model.StartsWith(m))).ToList();
            if (mine.Count > 0) return new(tool, files, mine);
        }
        return null;
    }
}
