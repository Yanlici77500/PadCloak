using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace PadCloak.Core;

/// <summary>
/// Message prêt pour la page « Issues » de GitHub. Public, donc sans rien de personnel :
/// ni nom donné aux manettes, ni nom de jeu ou de profil, ni chemin de fichier.
/// </summary>
public static class Report
{
    public static string Text(Engine e, ISet<string> needs, string version)
    {
        var s = e.State; string Yes(bool b) => b ? Lang.T("oui", "yes") : Lang.T("non", "no");
        var driver = Path.Combine(Environment.SystemDirectory, @"drivers\HidHide.sys");
        var hidHide = File.Exists(driver) ? FileVersionInfo.GetVersionInfo(driver).FileVersion : "-";
        var pads = e.Devices.Where(d => d.IsGaming && d.Present).Select(d => $"- {DeviceScanner.KnownName(d.Model) ?? "?"} ({d.Model})"
            + (d.Virtual ? Lang.T(", virtuelle", ", virtual") : "") + (d.IsHiddenIn(s.Hidden) ? Lang.T(", masquée", ", hidden") : ""));
        return Lang.T("**Ce qui ne marche pas :**\n(écris ici ce que tu voulais faire et ce qui se passe)", "**What isn't working:**\n(write here what you wanted to do and what happens)")
            + "\n\n---\n"
            + $"PadCloak {version}{(Updater.Full ? " full" : "")} · Windows {Environment.OSVersion.Version.Build} · HidHide {hidHide} ({e.Status}) · {Lang.Instance.Code}\n"
            + Lang.T($"Masquage : {Yes(s.Active)} · Mode inversé : {Yes(s.Inverse)} · Applis : {s.Apps.Count} · Profils : {e.Config.Profiles.Count}", $"Hiding: {Yes(s.Active)} · Inverse mode: {Yes(s.Inverse)} · Apps: {s.Apps.Count} · Profiles: {e.Config.Profiles.Count}") + "\n"
            + string.Concat(DoublePad.Running().Select(r => r.Tool + "\n"))
            + "\n" + string.Join("\n", pads.DefaultIfEmpty(Lang.T("- aucune manette", "- no controller"))) + "\n\n"
            + string.Join("\n", Diagnosis.Run(e, needs, true).Select(f => $"- {(f.Level == FindingLevel.Ok ? "OK" : f.Level == FindingLevel.Problem ? "!" : "i")} {f.Text}"));
    }

    /// <summary>Ouvre un brouillon : c'est la personne qui relit et envoie.</summary>
    public static string Url(string text) => $"https://github.com/{Updater.Repo}/issues/new?body=" + Uri.EscapeDataString(text.Length > 4000 ? text[..4000] : text);
}
