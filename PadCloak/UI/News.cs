using System.Collections.Generic;
using System.Linq;
using PadCloak.Core;

namespace PadCloak;

public sealed record NewsRow(string Version, string Text);

/// <summary>Page « Nouveautés ». Ajouter une entrée en haut à chaque version.</summary>
static class News
{
    static readonly (string Version, string[] Fr, string[] En)[] All =
    {
        ("3.0", new[] { "Test des boutons : PadCloak vérifie que chaque bouton, gâchette et joystick répond, et te dit ce qui manque.",
                "« Garder seulement celle-ci » masque toutes les autres manettes en un clic.",
                "PadCloak te prévient quand la batterie d'une manette est faible. Ça se coupe dans Réglages.",
                "Quatre nouvelles langues : italien, polonais, russe et turc." },
            new[] { "Button test: PadCloak checks that every button, trigger and stick responds, and tells you what is missing.",
                "“Keep only this one” hides every other controller in one click.",
                "PadCloak tells you when a controller battery is low. You can turn this off in Settings.",
                "Four new languages: Italian, Polish, Russian and Turkish." }),
        ("2.9", new[] { "Un guide en trois étapes pour bien démarrer. Il est aussi dans Réglages.",
                "Le test et la mesure du drift marchent aussi avec les manettes PlayStation, sans autre logiciel, et avec la Switch Pro en Bluetooth.",
                "Manette en double ? PadCloak repère DS4Windows, reWASD et d'autres, et propose le bon réglage en un clic.",
                "L'historique du drift montre si un joystick s'use avec le temps.",
                "PadCloak parle aussi espagnol, allemand et portugais.",
                "« Signaler un problème » prépare le message pour GitHub, sans rien de personnel." },
            new[] { "A three-step guide to get started. It is also in Settings.",
                "The controller test and drift measurement also work with PlayStation controllers, with no other software, and with the Switch Pro over Bluetooth.",
                "Controller showing up twice? PadCloak spots DS4Windows, reWASD and others, and offers the right setup in one click.",
                "Drift history shows whether a stick is wearing out over time.",
                "PadCloak also speaks Spanish, German and Portuguese.",
                "“Report a problem” prepares the message for GitHub, with nothing personal in it." }),
        ("2.8", new[] { "Mises à jour en un clic : PadCloak prévient quand une nouvelle version existe, l'installe et garde tes réglages." },
            new[] { "One-click updates: PadCloak tells you when a new version exists, installs it, and keeps your settings." }),
        ("2.7", new[] { "S'il manque HidHide, PadCloak l'explique clairement et l'installe avec un bouton.", "Réglages dit si HidHide est installé, et pourquoi il faut le garder." },
            new[] { "If HidHide is missing, PadCloak explains it clearly and installs it with one button.", "Settings shows whether HidHide is installed, and why you should keep it." }),
        ("2.6", new[] { "« Surveiller 5 min » attrape le drift qui n'arrive que des fois : pose la manette, PadCloak note chaque mouvement." },
            new[] { "“Watch for 5 min” catches drift that only happens sometimes: put the controller down and PadCloak notes every movement." }),
        ("2.5", new[] { "« Mesurer le drift » donne le décalage de chaque joystick en %, et la zone morte à mettre dans le jeu.", "La dernière mesure est gardée pour comparer avant et après un recalibrage." },
            new[] { "“Measure drift” gives each stick's offset in %, and the dead zone to set in the game.", "The last measurement is kept so you can compare before and after recalibrating." }),
        ("2.4", new[] { "Le test dessine ta vraie manette (Xbox, PlayStation ou Switch), avec les joysticks qui bougent.", "PadCloak est toujours autorisé : le test marche même quand la manette est masquée." },
            new[] { "The test draws your real controller (Xbox, PlayStation or Switch), with moving sticks.", "PadCloak is always allowed: the test works even while the controller is hidden." }),
        ("2.3", new[] { "« Jouer » ne relance plus un jeu déjà ouvert : il remet sa fenêtre devant." },
            new[] { "“Play” no longer starts a game that is already open: it brings its window to the front." }),
        ("2.2", new[] { "« Jouer » attend que tu rebranches la manette, puis lance le jeu tout seul.", "« Pourquoi ça marche pas ? » vérifie tout et te dit quoi faire.", "Un message « C'est bon » quand la manette est revenue." },
            new[] { "“Play” waits for you to replug the controller, then starts the game by itself.", "“Why isn't it working?” checks everything and tells you what to do.", "An “All good” message when the controller is back." }),
        ("2.1", new[] { "Bouton « Reconnecter » retiré pour l'instant : la manette pouvait ne pas revenir." },
            new[] { "“Reconnect” button removed for now: the controller might not come back." }),
        ("2.0", new[] { "Tes jeux Steam et Epic sont trouvés tout seuls.", "Chaque profil peut avoir ses propres applis autorisées.",
                "Bouton « Corriger » quand un jeu autorisé verrait la manette malgré son profil.", "Donne un nom à tes manettes et vois leur batterie.", "Thème clair, raccourcis et cette page." },
            new[] { "Your Steam and Epic games are found for you.", "Each profile can have its own allowed apps.",
                "“Fix” button when an allowed game would see the controller despite its profile.", "Name your controllers and see their battery.", "Light theme, shortcuts, and this page." }),
        ("1.4", new[] { "Le numéro de version est affiché dans l'appli." }, new[] { "The version number is shown in the app." }),
        ("1.3", new[] { "Rappel de rebrancher la manette aussi quand tu changes les applis autorisées." }, new[] { "Reminder to replug the controller also when you change the allowed apps." }),
        ("1.2", new[] { "Rappel de rebrancher la manette après l'avoir masquée." }, new[] { "Reminder to replug the controller after hiding it." }),
        ("1.1", new[] { "L'appli existe en français et en anglais." }, new[] { "The app is available in French and English." }),
        ("1.0", new[] { "Première version, avec les réglages rangés à côté de l'appli." }, new[] { "First version, with settings stored next to the app." }),
    };

    /// <summary>Les langues arrivées plus tard ne montrent que les versions traduites.</summary>
    public static List<NewsRow> Rows() => All.Where(v => Lang.Instance.Code is "fr" or "en" || Translations.Find(Lang.Instance.Code, v.En[0]) != null)
        .Select(v => new NewsRow(Lang.T($"Version {v.Version}", $"Version {v.Version}"), string.Join("\n", v.Fr.Zip(v.En, (fr, en) => "•  " + Lang.T(fr, en))))).ToList();
}
