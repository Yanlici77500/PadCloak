using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PadCloak.Core;

public enum FindingLevel { Ok, Info, Problem }
public sealed record Finding(FindingLevel Level, string Text);

/// <summary>« Pourquoi ça marche pas ? » : chaque contrôle donne une phrase, avec quoi faire si ça cloche.</summary>
public static class Diagnosis
{
    /// <param name="needs">Clés des manettes à rebrancher.</param>
    /// <param name="anonymous">Remplace les noms choisis par l'utilisateur et ceux de ses jeux, pour un message public.</param>
    public static List<Finding> Run(Engine e, ISet<string> needs, bool anonymous = false)
    {
        var r = new List<Finding>();
        void Ok(LangText fr, LangText en) => r.Add(new(FindingLevel.Ok, Lang.T(fr, en)));
        void Info(LangText fr, LangText en) => r.Add(new(FindingLevel.Info, Lang.T(fr, en)));
        void Problem(LangText fr, LangText en) => r.Add(new(FindingLevel.Problem, Lang.T(fr, en)));

        // Sans pilote, le reste ne peut pas être lu.
        switch (e.Status)
        {
            case DriverStatus.Missing when HidHideSetup.IsInstalled(): Problem("HidHide est installé, mais il ne marche qu'après un redémarrage. Redémarre le PC.", "HidHide is installed, but only works after a restart. Restart the PC."); return r;
            case DriverStatus.Missing: Problem("HidHide n'est pas installé. Clique sur « Installer HidHide » en haut de la fenêtre, puis redémarre le PC.", "HidHide is not installed. Click “Install HidHide” at the top of the window, then restart the PC."); return r;
            case DriverStatus.Busy: Problem("Une autre appli occupe le pilote. Ferme la fenêtre de HidHide.", "Another app is using the driver. Close the HidHide window."); return r;
            case DriverStatus.Error: Problem($"Le pilote HidHide répond par une erreur. Redémarre le PC. Détail : {e.Error}", $"The HidHide driver returns an error. Restart the PC. Details: {e.Error}"); return r;
        }
        Ok("Le pilote HidHide répond.", "The HidHide driver responds.");

        var s = e.State;
        var pads = e.Devices.Where(d => d.IsGaming && d.Present && !d.Virtual).ToList();
        var hidden = pads.Where(d => d.IsHiddenIn(s.Hidden)).ToList();

        if (pads.Count == 0) Problem("Aucune manette n'est branchée. Branche-la, puis vérifie encore.", "No controller is connected. Plug it in, then check again.");
        else if (hidden.Count > 0 && !s.Active) Problem("Le masquage est coupé. Rallume « Masquage » en haut de la page Manettes.", "Hiding is off. Turn “Hiding” back on at the top of the Controllers page.");
        else if (hidden.Count == 0 && e.Config.Profiles.Any(p => p.Devices.Count > 0)) Info("Aucune manette n'est masquée en ce moment. C'est normal hors du jeu : lance-le avec « Jouer ».", "No controller is hidden right now. That is normal outside the game: start it with “Play”.");
        else if (hidden.Count == 0) Problem("Aucune manette n'est masquée. Masque-la dans la page Manettes.", "No controller is hidden. Hide it on the Controllers page.");

        foreach (var d in pads)
        {
            var name = anonymous ? DeviceScanner.KnownName(d.Model) ?? d.Model : e.NameOf(d); bool on = s.Active && hidden.Contains(d);
            if (needs.Contains(d.Key)) Problem($"Débranche puis rebranche « {name} » pour que le dernier changement compte.", $"Unplug “{name}” and plug it back in so the last change takes effect.");
            else if (!on) continue;
            else Ok($"« {name} » est masquée.", $"“{name}” is hidden.");
        }

        if (s.Inverse && s.Apps.Count == 0) Problem("Le mode inversé est activé avec une liste vide, donc rien n'est bloqué. Coupe-le dans Réglages.", "Inverse mode is on with an empty list, so nothing is blocked. Turn it off in Settings.");
        else if (s.Inverse) Info("Le mode inversé est activé : seules les applis de la liste sont bloquées.", "Inverse mode is on: only the apps in the list are blocked.");
        else if (!s.Apps.Any(a => !a.Equals(e.Self, StringComparison.OrdinalIgnoreCase)) && s.Active && hidden.Count > 0) Info("Aucun jeu n'a le droit de voir ta manette masquée. Si ton jeu ou ton remappeur en a besoin, ajoute-le dans Applis autorisées.", "No game may see your hidden controller. If your game or remapper needs it, add it to Allowed apps.");

        foreach (var a in s.Apps.Where(a => !a.Equals(e.Self, StringComparison.OrdinalIgnoreCase)).Select(AppPaths.ToDos).Where(a => !File.Exists(a)))
        {
            var file = anonymous ? "….exe" : Path.GetFileName(a);
            Problem($"« {file} » est dans la liste des applis, mais son fichier n'existe plus. Retire-le et ajoute le bon.", $"“{file}” is in the app list, but its file no longer exists. Remove it and add the right one.");
        }

        foreach (var p in e.Config.Profiles)
        {
            int before = r.Count; var game = anonymous ? $"{e.Config.Profiles.IndexOf(p) + 1}" : p.Name;
            if (!File.Exists(p.Exe)) Problem($"Le fichier du jeu « {game} » est introuvable. Modifie son profil.", $"The game file for “{game}” was not found. Edit its profile.");
            if (e.Conflict(p) != null) Info($"« {game} » est dans les applis autorisées, donc il voit la manette masquée. Si tu joues avec, c'est normal. Sinon, clique sur « Corriger » dans Profils de jeu.", $"“{game}” is in the allowed apps, so it sees the hidden controller. If you play with it, that is normal. Otherwise, click “Fix” in Game profiles.");
            if (!p.Enabled && e.ActiveProfile?.Id != p.Id && e.IsRunning(p)) Problem($"« {game} » est ouvert, mais son profil est désactivé. Active-le dans Profils de jeu.", $"“{game}” is running, but its profile is off. Turn it on in Game profiles.");
            if (r.Count == before) Ok($"Le profil « {game} » est bon.", $"The “{game}” profile is fine.");
        }
        return r;
    }

    /// <summary>La phrase à lire en premier : le premier problème, sinon la première remarque.</summary>
    public static Finding Verdict(IReadOnlyList<Finding> all) =>
        all.FirstOrDefault(f => f.Level == FindingLevel.Problem) ?? all.FirstOrDefault(f => f.Level == FindingLevel.Info)
        ?? new(FindingLevel.Ok, Lang.T("Tout est bon. Si le jeu voit quand même la manette, ferme-le complètement et relance-le.", "Everything is fine. If the game still sees the controller, close it completely and start it again."));
}
