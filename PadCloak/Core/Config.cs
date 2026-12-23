using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PadCloak.Core;

public sealed class ProfileDevice
{
    public string Key { get; set; } = "";
    public string Name { get; set; } = "";
    public string Model { get; set; } = "";
    public List<string> Nodes { get; set; } = new();
}

public sealed class Profile
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Exe { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public List<ProfileDevice> Devices { get; set; } = new();
    /// <summary>Applis autorisées seulement pendant ce jeu (chemins C:\…).</summary>
    public List<string> Apps { get; set; } = new();
    /// <summary>Adresse steam:// ou Epic, vide pour lancer directement le .exe.</summary>
    public string Launch { get; set; } = "";

    /// <summary>Une sauvegarde importée ne peut pas faire ouvrir n'importe quelle adresse.</summary>
    public bool HasStoreLaunch => Launch.StartsWith("steam://rungameid/", StringComparison.Ordinal) || Launch.StartsWith("com.epicgames.launcher://apps/", StringComparison.Ordinal);
}

public sealed class Config
{
    public List<Profile> Profiles { get; set; } = new();
    /// <summary>Modèles (VID:PID) à remasquer tout seuls, quel que soit le port.</summary>
    public List<string> StickyModels { get; set; } = new();
    /// <summary>Code de Lang.All ; null : langue de Windows.</summary>
    public string? Language { get; set; }
    public bool Light { get; set; }
    /// <summary>Dernière version lancée, pour signaler les nouveautés une seule fois.</summary>
    public string? LastVersion { get; set; }
    /// <summary>Noms donnés par l'utilisateur (identifiant de l'appareil → nom).</summary>
    public Dictionary<string, string> Names { get; set; } = new();
    /// <summary>Dernière mesure du drift de chaque manette.</summary>
    public Dictionary<string, DriftRecord> Drift { get; set; } = new();
    /// <summary>Toutes les mesures de chaque manette, de la plus ancienne à la plus récente.</summary>
    public Dictionary<string, List<DriftRecord>> DriftHistory { get; set; } = new();
    /// <summary>Le guide de départ a été montré.</summary>
    public bool GuideSeen { get; set; }
    /// <summary>Ne plus proposer de régler une manette en double.</summary>
    public bool IgnoreDouble { get; set; }
    /// <summary>Chemin sous lequel PadCloak s'est autorisé lui-même.</summary>
    public string? SelfApp { get; set; }
    /// <summary>Demander à GitHub, au démarrage, s'il existe une nouvelle version.</summary>
    public bool CheckUpdates { get; set; } = true;
    public bool Hotkey { get; set; } = true;
    /// <summary>Prévenir quand la batterie d'une manette est faible.</summary>
    public bool BatteryAlert { get; set; } = true;
    public bool CloseToTray { get; set; } = true;
    public bool TrayHintShown { get; set; }
    /// <summary>Réglages trouvés au tout premier lancement.</summary>
    public DriverState? Original { get; set; }
    /// <summary>État à remettre à la fin du jeu ; écrit sur disque avant d'appliquer un profil, donc résiste à un plantage.</summary>
    public DriverState? Restore { get; set; }
}

public sealed class Backup
{
    public string Format { get; set; } = "PadCloak-1";
    public DriverState? State { get; set; }
    public List<Profile> Profiles { get; set; } = new();
    public List<string> StickyModels { get; set; } = new();
    public Dictionary<string, string> Names { get; set; } = new();
}

public sealed class ConfigStore
{
    public static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
    readonly string? _file;
    public Config Data { get; }

    /// <param name="folder">Null : tout reste en mémoire (mode démo).</param>
    public ConfigStore(string? folder)
    {
        if (folder == null) { Data = new(); return; }
        Directory.CreateDirectory(folder);
        _file = Path.Combine(folder, "config.json");
        Data = Load(_file);
        Save(); // échoue tout de suite si le dossier est protégé
    }

    /// <summary>Reprend les réglages d'un ancien dossier puis l'efface. Ne remplace jamais des réglages déjà présents.</summary>
    public static void Migrate(string oldFolder, string newFolder)
    {
        var from = Path.Combine(oldFolder, "config.json"); var to = Path.Combine(newFolder, "config.json");
        if (!File.Exists(from) || File.Exists(to)) return;
        Directory.CreateDirectory(newFolder);
        File.Copy(from, to);
        File.Delete(from);
        if (Directory.GetFileSystemEntries(oldFolder).Length == 0) Directory.Delete(oldFolder);
    }

    static Config Load(string _file)
    {
        if (!File.Exists(_file)) return new();
        try { return JsonSerializer.Deserialize<Config>(File.ReadAllText(_file)) ?? new(); }
        catch (JsonException)
        {
            File.Copy(_file, _file + ".abime", true); // gardé pour récupération manuelle
            return new();
        }
    }

    public void Save()
    {
        if (_file == null) return;
        var tmp = _file + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(Data, Json));
        File.Move(tmp, _file, true);
    }
}
