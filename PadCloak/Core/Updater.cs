using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace PadCloak.Core;

public sealed record UpdateInfo(Version Version, string Url, string? Sha256);

/// <summary>
/// Mises à jour depuis la page GitHub du projet : la dernière « Release », avec PadCloak-x.y.zip (léger) et PadCloak-x.y-full.zip (avec .NET).
/// Rien ne s'installe sans un clic. Seul PadCloak.exe est remplacé, le dossier Reglages n'est jamais touché.
/// </summary>
public static class Updater
{
    /// <summary>« pseudo/PadCloak ». Vide : pas de mises à jour, et l'interface n'en parle pas.</summary>
    public const string Repo = "Yanlici77500/PadCloak";

    public static string Api { get; set; } = $"https://api.github.com/repos/{Repo}/releases/latest";
    /// <summary>Un fichier hébergé ailleurs est refusé.</summary>
    public static string Prefix { get; set; } = $"https://github.com/{Repo}/releases/download/";
    public static bool Enabled { get; set; } = Repo.Length > 0;

    /// <summary>Version complète, avec .NET dedans : elle doit être remplacée par une autre version complète.</summary>
#if FULL
    public static bool Full { get; set; } = true;
#else
    public static bool Full { get; set; }
#endif

    static readonly HttpClient Http = Create();
    static HttpClient Create()
    {
        var h = new HttpClient { Timeout = TimeSpan.FromMinutes(20), MaxResponseContentBufferSize = 150 << 20 };
        h.DefaultRequestHeaders.UserAgent.ParseAdd("PadCloak"); // GitHub l'exige ; rien d'autre n'est envoyé
        return h;
    }

    static Version Normal(Version v) => new(v.Major, v.Minor, Math.Max(v.Build, 0));

    /// <summary>Null si cette version n'est pas plus récente, ou s'il n'y a pas de fichier utilisable.</summary>
    public static UpdateInfo? Parse(string json, Version current)
    {
        using var doc = JsonDocument.Parse(json); var root = doc.RootElement;
        string Text(JsonElement e, string name) => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "";
        if (!Version.TryParse(Text(root, "tag_name").TrimStart('v', 'V'), out var version) || Normal(version) <= Normal(current)) return null;
        if (!root.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        foreach (var a in assets.EnumerateArray())
        {
            var url = Text(a, "browser_download_url");
            if (!Regex.IsMatch(Text(a, "name"), Full ? @"^PadCloak-[\d.]+-full\.zip$" : @"^PadCloak-[\d.]+\.zip$") || !url.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)) continue;
            var m = Regex.Match(Text(a, "digest"), "^sha256:([0-9a-fA-F]{64})$");
            return new(Normal(version), url, m.Success ? m.Groups[1].Value : null);
        }
        return null;
    }

    public static async Task<UpdateInfo?> Check(Version current)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        return Parse(await Http.GetStringAsync(Api, limit.Token), current);
    }

    /// <summary>Télécharge et contrôle la nouvelle version à côté de l'exe. Renvoie son chemin, prête à être mise en place.</summary>
    public static async Task<string> Download(UpdateInfo info, string exe)
    {
        var zip = await Http.GetByteArrayAsync(info.Url);
        if (info.Sha256 != null && !Convert.ToHexString(SHA256.HashData(zip)).Equals(info.Sha256, StringComparison.OrdinalIgnoreCase)) throw Bad();
        var staged = exe + ".new";
        using (var archive = new ZipArchive(new MemoryStream(zip)))
        {
            // Une seule entrée est lue, vers un nom choisi ici : un zip piégé ne peut rien écrire ailleurs.
            var entry = archive.Entries.FirstOrDefault(e => e.Name == "PadCloak.exe") ?? throw Bad();
            entry.ExtractToFile(staged, true);
        }
        var v = FileVersionInfo.GetVersionInfo(staged);
        if (v.ProductName == "PadCloak" && new Version(v.FileMajorPart, v.FileMinorPart, v.FileBuildPart) == info.Version) return staged;
        File.Delete(staged);
        throw Bad();
    }

    static InvalidDataException Bad() => new(Lang.T("le fichier reçu n'est pas le bon.", "the downloaded file is not the right one."));

    /// <summary>Windows laisse renommer un programme ouvert, mais pas l'écraser. En cas d'échec, l'ancienne version revient.</summary>
    public static void Install(string staged, string exe)
    {
        var old = exe + ".old";
        File.Delete(old);
        File.Move(exe, old);
        try { File.Move(staged, exe); }
        catch { File.Move(old, exe); throw; }
    }

    /// <summary>Au démarrage : efface ce que la mise à jour précédente a laissé.</summary>
    public static void Clean(string exe)
    {
        foreach (var f in new[] { exe + ".old", exe + ".new" })
            try { File.Delete(f); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { } // réessayé au prochain lancement
    }
}
