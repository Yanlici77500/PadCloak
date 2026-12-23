using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace PadCloak.Core;

/// <param name="Launch">Adresse steam:// ou Epic, pour démarrer le jeu par sa boutique.</param>
public sealed record Game(string Name, string Exe, string Source, string Launch);

/// <summary>Jeux installés par Steam et Epic, lus dans leurs propres fichiers.</summary>
public static class Games
{
    public static List<Game> Find() => Steam().Concat(Epic()).GroupBy(g => g.Exe, StringComparer.OrdinalIgnoreCase).Select(g => g.First())
        .OrderBy(g => g.Name, StringComparer.CurrentCultureIgnoreCase).ToList();

    static IEnumerable<Game> Steam()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
        if (key?.GetValue("SteamPath") is not string steam) yield break;
        var libs = SteamLibraries(Read(Path.Combine(steam, "steamapps", "libraryfolders.vdf"))).Append(Path.GetFullPath(steam)).Distinct(StringComparer.OrdinalIgnoreCase);
        foreach (var apps in libs.Select(l => Path.Combine(l, "steamapps")))
            foreach (var file in Files(apps, "appmanifest_*.acf"))
            {
                var t = Read(file);
                string id = Value(t, "appid"), name = Value(t, "name"), dir = Value(t, "installdir");
                if (id is "" or "228980" || dir.Length == 0) continue; // 228980 : composants partagés de Steam
                if (FindExe(Path.Combine(apps, "common", dir), name) is { } exe) yield return new(name, exe, "Steam", "steam://rungameid/" + id);
            }
    }

    static IEnumerable<Game> Epic()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"Epic\EpicGamesLauncher\Data\Manifests");
        foreach (var file in Files(folder, "*.item"))
            if (ParseEpic(Read(file)) is { } g && File.Exists(g.Exe)) yield return g;
    }

    public static Game? ParseEpic(string json)
    {
        try
        {
            using var d = JsonDocument.Parse(json);
            string S(string k) => d.RootElement.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "";
            if (S("InstallLocation").Length == 0 || !S("LaunchExecutable").EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return null;
            return new(S("DisplayName"), Path.GetFullPath(Path.Combine(S("InstallLocation"), S("LaunchExecutable"))), "Epic",
                $"com.epicgames.launcher://apps/{Uri.EscapeDataString(S("AppName"))}?action=launch&silent=true");
        }
        catch (JsonException) { return null; }
    }

    public static List<string> SteamLibraries(string vdf) =>
        Regex.Matches(vdf, "\"path\"\\s+\"([^\"]+)\"").Select(m => m.Groups[1].Value.Replace(@"\\", @"\")).ToList();
    public static string Value(string acf, string key) => Regex.Match(acf, $"\"{key}\"\\s+\"([^\"]*)\"", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant).Groups[1].Value;

    static string? FindExe(string dir, string name)
    {
        var files = Files(dir, "*.exe", 5).Select(f => (Path: Path.GetRelativePath(dir, f), Size: new FileInfo(f).Length)).ToList();
        return PickExe(files, name) is { } best ? Path.Combine(dir, best) : null;
    }

    /// <summary>Le jeu lui-même parmi tous les .exe du dossier : pas l'installeur, l'anti-triche ni le rapport d'erreurs.</summary>
    public static string? PickExe(IEnumerable<(string Path, long Size)> files, string game)
    {
        static string Norm(string s) => Regex.Replace(s.ToLowerInvariant(), "[^a-z0-9]", "");
        var g = Norm(game);
        return files.Where(f => !Regex.IsMatch(f.Path, @"unins|setup|install|redist|crash|report|vc_?red|dxweb|dotnet|anti-?cheat|battleye|beservice|helper|cef|7z|ffmpeg|trial", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            .OrderByDescending(f =>
            {
                var n = Norm(Path.GetFileNameWithoutExtension(f.Path));
                double s = Math.Log10(Math.Max(f.Size, 1)) * 4 - f.Path.Count(c => c == '\\') * 3;
                if (n.EndsWith("shipping")) s += 120; // Unreal : c'est ce processus qui tourne, pas celui de la racine
                if (n.Length > 1 && g.Length > 1) s += n == g ? 100 : g.Contains(n) || n.Contains(g) ? 60 : 0;
                if (Regex.IsMatch(n, "launcher|server|editor|config|tool")) s -= 50;
                return s;
            }).Select(f => f.Path).FirstOrDefault();
    }

    static string Read(string f) { try { return File.ReadAllText(f); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return ""; } }

    static List<string> Files(string dir, string pattern, int depth = 0) => !Directory.Exists(dir) ? new() :
        Directory.EnumerateFiles(dir, pattern, new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = depth > 0, MaxRecursionDepth = depth }).ToList();
}
