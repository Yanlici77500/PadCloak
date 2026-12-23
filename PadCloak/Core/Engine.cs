using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace PadCloak.Core;

public enum DriverStatus { Ok, Missing, Busy, Error }

/// <summary>Toute la logique, sans interface. Les méthodes sont sûres entre threads.</summary>
public sealed class Engine
{
    readonly IHideDriver _driver;
    readonly ConfigStore _store;
    readonly Func<List<DeviceGroup>> _scan;
    readonly Func<string, bool> _isRunning;
    readonly Func<DateTime> _now;
    readonly object _lock = new();
    readonly List<DriverState> _undo = new();
    DateTime _graceUntil;

    public Engine(IHideDriver driver, ConfigStore store, Func<List<DeviceGroup>>? scan = null, Func<string, bool>? isRunning = null, Func<DateTime>? now = null, string? self = null)
    {
        _driver = driver; _store = store; Self = self;
        _scan = scan ?? DeviceScanner.Scan; _isRunning = isRunning ?? AppPaths.IsRunning; _now = now ?? (() => DateTime.UtcNow);
    }

    public Config Config => _store.Data;
    /// <summary>PadCloak lui-même, au format du pilote : toujours autorisé, sinon le test ne reçoit pas les manettes masquées.</summary>
    public string? Self { get; }
    public IReadOnlyList<DeviceGroup> Devices { get; private set; } = Array.Empty<DeviceGroup>();
    public DriverState State { get; private set; } = DriverState.Empty;
    public DriverStatus Status { get; private set; } = DriverStatus.Busy;
    public string? Error { get; private set; }
    public Profile? ActiveProfile { get; private set; }
    public bool CanUndo => _undo.Count > 0 && ActiveProfile == null;
    public event Action? Changed;

    public bool IsRunning(Profile p) => _isRunning(p.Exe);
    public void SaveConfig() { lock (_lock) _store.Save(); }

    /// <param name="quiet">Ne prévient l'interface que si l'état du pilote a changé (réessais automatiques).</param>
    public void Refresh(bool rescan = true, bool quiet = false)
    {
        var old = Status;
        lock (_lock)
        {
            if (rescan || Devices.Count == 0) Devices = _scan();
            Run(() =>
            {
                State = _driver.Transact().After;
                if (Config.Original == null) { Config.Original = State; _store.Save(); }
                AllowSelf();
                ApplySticky();
            });
        }
        if (!quiet || Status != old) Changed?.Invoke();
    }

    /// <summary>En mode inversé la liste bloque : PadCloak ne doit alors pas y être.</summary>
    DriverState WithSelf(DriverState s)
    {
        if (Self == null || s.Apps.Any(a => Same(a, Self)) == !s.Inverse) return s;
        return s with { Apps = s.Inverse ? s.Apps.Where(a => !Same(a, Self)).ToList() : Union(s.Apps, new[] { Self }) };
    }

    void AllowSelf()
    {
        if (Self == null) return;
        if (Config.SelfApp != Self)
        {
            // PadCloak a été déplacé : son ancienne entrée ne sert plus.
            if (Config.SelfApp is { } old)
            {
                DriverState Drop(DriverState s) => s with { Apps = s.Apps.Where(a => !Same(a, old)).ToList() };
                State = _driver.Transact(Drop).After;
                if (Config.Restore != null) Config.Restore = Drop(Config.Restore);
            }
            Config.SelfApp = Self; _store.Save();
        }
        if (!ReferenceEquals(WithSelf(State), State)) State = _driver.Transact(WithSelf).After;
    }

    bool Run(Action a)
    {
        try { a(); Status = DriverStatus.Ok; Error = null; return true; }
        catch (DriverMissingException) { Status = DriverStatus.Missing; }
        catch (DriverBusyException) { Status = DriverStatus.Busy; }
        catch (Exception e) { Status = DriverStatus.Error; Error = e.Message; }
        return false;
    }

    /// <summary>Change le pilote. Pendant un profil, le changement vaut aussi pour l'état remis à la fin du jeu.</summary>
    bool Mutate(Func<DriverState, DriverState> f, bool undoable = true)
    {
        bool ok;
        lock (_lock)
        {
            ok = Run(() =>
            {
                var (before, after) = _driver.Transact(s => WithSelf(f(s)));
                State = after;
                if (Config.Restore != null) { Config.Restore = f(Config.Restore); _store.Save(); }
                if (undoable && ActiveProfile == null && !before.SameAs(after))
                {
                    _undo.Add(before);
                    if (_undo.Count > 30) _undo.RemoveAt(0);
                }
            });
        }
        Changed?.Invoke();
        return ok;
    }

    public bool SetActive(bool on) => Mutate(s => s with { Active = on });
    public bool SetInverse(bool on) => Mutate(s => s with { Inverse = on });

    public bool SetHidden(DeviceGroup d, bool hide)
    {
        if (!Mutate(s => s with { Hidden = hide ? Union(s.Hidden, d.AllNodes) : s.Hidden.Where(e => !d.Owns(e)).ToList(), Active = s.Active || hide })) return false;
        // Rendre visible un appareil suivi, c'est aussi arrêter de le suivre, sinon il se remasquerait.
        if (!hide && Config.StickyModels.Contains(d.Model)) SetSticky(d, false);
        return true;
    }

    IEnumerable<DeviceGroup> Others(DeviceGroup d) => Devices.Where(o => o.IsGaming && o.Present && o.Key != d.Key);

    /// <summary>D'autres manettes branchées sont visibles, ou celle-ci est masquée : « garder seulement celle-ci » sert à quelque chose.</summary>
    public bool CanKeepOnly(DeviceGroup d) => d.IsGaming && d.Present && !d.Virtual && Others(d).Any()
        && (!State.Active || d.IsHiddenIn(State.Hidden) || Others(d).Any(o => !o.IsHiddenIn(State.Hidden)));

    /// <summary>Masque toutes les autres manettes branchées et rend celle-ci visible, en un seul changement.</summary>
    public bool KeepOnly(DeviceGroup d)
    {
        var others = Others(d).SelectMany(o => o.AllNodes).Where(n => !d.Owns(n)).ToList();
        if (!Mutate(s => s with { Active = true, Hidden = Union(s.Hidden.Where(e => !d.Owns(e)).ToList(), others) })) return false;
        if (Config.StickyModels.Contains(d.Model)) SetSticky(d, false);
        return true;
    }

    public void SetSticky(DeviceGroup d, bool on)
    {
        lock (_lock)
        {
            Config.StickyModels.Remove(d.Model);
            if (on && d.Model.Length > 0 && !d.Virtual) Config.StickyModels.Add(d.Model);
            _store.Save();
        }
        Changed?.Invoke();
    }

    public string NameOf(DeviceGroup d) => Config.Names.TryGetValue(d.Key, out var n) ? n : d.Name;
    public string NameOf(ProfileDevice d) => Config.Names.TryGetValue(d.Key, out var n) ? n : DeviceScanner.KnownName(d.Model) ?? d.Name;

    /// <summary>Un nom vide remet le nom d'origine.</summary>
    public void Rename(DeviceGroup d, string name)
    {
        lock (_lock)
        {
            if (name.Trim().Length == 0) Config.Names.Remove(d.Key); else Config.Names[d.Key] = name.Trim();
            _store.Save();
        }
        Changed?.Invoke();
    }

    public DriftRecord? DriftOf(string key) => Config.Drift.TryGetValue(key, out var r) ? r : null;
    /// <summary>De la plus ancienne à la plus récente. Avant la 2.9, seule la dernière était gardée.</summary>
    public IReadOnlyList<DriftRecord> HistoryOf(string key)
    {
        lock (_lock) return Config.DriftHistory.TryGetValue(key, out var h) ? h.ToList() : DriftOf(key) is { } last ? new[] { last } : Array.Empty<DriftRecord>();
    }

    public void SaveDrift(string key, DriftRecord r)
    {
        lock (_lock)
        {
            var h = HistoryOf(key).Append(r).ToList();
            Config.DriftHistory[key] = h.Skip(Math.Max(0, h.Count - 60)).ToList();
            Config.Drift[key] = r; _store.Save();
        }
    }

    /// <summary>Entrée des applis autorisées qui correspond au jeu : il verrait la manette malgré son profil.</summary>
    public string? Conflict(Profile p) => State.Inverse || p.Devices.Count == 0 ? null
        : (Config.Restore ?? State).Apps.FirstOrDefault(a => Same(AppPaths.ToDos(a), p.Exe));

    /// <summary>Jamais les manettes virtuelles : elles copient souvent le modèle de la vraie, et le jeu en a besoin.</summary>
    void ApplySticky()
    {
        if (ActiveProfile != null || Config.Restore != null) return;
        var add = Devices.Where(d => d.Present && !d.Virtual && d.IsGaming && Config.StickyModels.Contains(d.Model) && !d.IsHiddenIn(State.Hidden))
            .SelectMany(d => d.AllNodes).ToList();
        if (add.Count > 0) State = _driver.Transact(s => s with { Hidden = Union(s.Hidden, add) }).After;
    }

    /// <summary>Renvoie les fichiers refusés (introuvables ou sur le réseau).</summary>
    public List<string> AddApps(IEnumerable<string> files)
    {
        var bad = new List<string>(); var good = new List<string>();
        foreach (var f in files) if (AppPaths.ToNt(f) is { } nt) good.Add(nt); else bad.Add(f);
        if (good.Count > 0) Mutate(s => s with { Apps = Union(s.Apps, good) });
        return bad;
    }

    /// <summary>Masque ces manettes à tous, sauf à ces applis, en un seul changement qui s'annule d'un coup.</summary>
    /// <param name="bad">Fichiers refusés (introuvables ou sur le réseau).</param>
    public bool HideFor(IReadOnlyList<DeviceGroup> pads, IEnumerable<string> files, out List<string> bad)
    {
        var refused = bad = new List<string>(); var good = new List<string>();
        foreach (var f in files) if (AppPaths.ToNt(f) is { } nt) good.Add(nt); else refused.Add(f);
        return Mutate(s => s with { Active = s.Active || pads.Count > 0, Hidden = Union(s.Hidden, pads.SelectMany(d => d.AllNodes)), Apps = s.Inverse ? s.Apps : Union(s.Apps, good) });
    }

    public bool RemoveApp(string nt) => Mutate(s => s with { Apps = s.Apps.Where(a => !Same(a, nt)).ToList() });

    /// <summary>Entrées du pilote qui ne correspondent plus à aucun appareil connu de Windows.</summary>
    public List<string> Orphans() => State.Hidden.Where(e => !Devices.Any(d => d.Owns(e))).ToList();
    public bool RemoveOrphans() { var o = Orphans(); return Mutate(s => s with { Hidden = s.Hidden.Where(h => !o.Contains(h)).ToList() }); }

    public bool Undo()
    {
        lock (_lock)
        {
            if (!CanUndo) return false;
            var prev = _undo[^1];
            if (!Run(() => State = _driver.Transact(_ => WithSelf(prev)).After)) return false;
            _undo.RemoveAt(_undo.Count - 1);
        }
        Changed?.Invoke();
        return true;
    }

    public bool RestoreOriginal() => Config.Original is { } o && Mutate(_ => o);

    // --- Profils de jeu ---

    public void SaveProfile(Profile p)
    {
        lock (_lock)
        {
            int i = Config.Profiles.FindIndex(x => x.Id == p.Id);
            if (i < 0) Config.Profiles.Add(p); else Config.Profiles[i] = p;
            _store.Save();
            if (ActiveProfile?.Id == p.Id) EndProfile();
        }
        Changed?.Invoke();
    }

    public void DeleteProfile(string id)
    {
        lock (_lock)
        {
            if (ActiveProfile?.Id == id) EndProfile();
            Config.Profiles.RemoveAll(p => p.Id == id);
            _store.Save();
        }
        Changed?.Invoke();
    }

    /// <summary>Masque avant le lancement du jeu : il n'a pas le temps d'ouvrir la manette.</summary>
    public bool Prepare(Profile p, TimeSpan grace)
    {
        bool ok;
        lock (_lock)
        {
            if (ActiveProfile != null && ActiveProfile.Id != p.Id) EndProfile();
            // Déjà en cours : on recompose, car une manette rebranchée ailleurs a pu changer de nœuds.
            ok = ActiveProfile != null ? Run(() => State = _driver.Transact(_ => WithSelf(Compose(Config.Restore!, p))).After) : Config.Restore == null && Begin(p);
            if (ActiveProfile != null) _graceUntil = _now() + grace;
        }
        Changed?.Invoke();
        return ok;
    }

    bool Begin(Profile p) => Run(() =>
    {
        State = _driver.Transact(s =>
        {
            Config.Restore = s; _store.Save();
            return WithSelf(Compose(s, p));
        }).After;
        ActiveProfile = p;
    });

    DriverState Compose(DriverState s, Profile p)
    {
        bool Matches(DeviceGroup d) => p.Devices.Any(x => x.Key == d.Key || (x.Model == d.Model && !d.Virtual && Config.StickyModels.Contains(d.Model)));
        var nodes = p.Devices.SelectMany(d => d.Nodes).Concat(Devices.Where(Matches).SelectMany(d => d.AllNodes));
        // Les manettes non cochées deviennent visibles ; le reste (clavier, micro…) n'est pas touché.
        var others = s.Hidden.Where(e => !Devices.Any(d => d.IsGaming && d.Owns(e)));
        // En mode inversé la liste est celle des applis bloquées : on n'y ajoute rien.
        var apps = s.Inverse ? s.Apps : Union(s.Apps, p.Apps.Select(AppPaths.ToNt).OfType<string>());
        return s with { Active = true, Hidden = Union(others, nodes), Apps = apps };
    }

    /// <summary>Remet l'état d'avant. En cas d'échec, l'état reste sur disque et Tick réessaie.</summary>
    bool EndProfile()
    {
        ActiveProfile = null;
        if (Config.Restore is not { } r) return true;
        return Run(() =>
        {
            State = _driver.Transact(_ => WithSelf(r)).After;
            Config.Restore = null; _store.Save();
            ApplySticky();
        });
    }

    /// <summary>À appeler régulièrement : suit le démarrage et la fermeture des jeux.</summary>
    public void Tick()
    {
        bool changed = false;
        lock (_lock)
        {
            if (ActiveProfile != null && _now() >= _graceUntil && !_isRunning(ActiveProfile.Exe)) { EndProfile(); changed = true; }
            else if (ActiveProfile == null && Config.Restore != null) changed = EndProfile();
            if (ActiveProfile == null && Config.Restore == null
                && Config.Profiles.FirstOrDefault(p => p.Enabled && _isRunning(p.Exe)) is { } next) changed |= Begin(next);
        }
        if (changed) Changed?.Invoke();
    }

    public void Shutdown() { lock (_lock) if (Config.Restore != null) EndProfile(); }

    // --- Sauvegarde ---

    public void Export(string file)
    {
        lock (_lock)
            File.WriteAllText(file, JsonSerializer.Serialize(new Backup { State = Config.Restore ?? State, Profiles = Config.Profiles, StickyModels = Config.StickyModels, Names = Config.Names }, ConfigStore.Json));
    }

    public bool Import(string file)
    {
        Backup? b;
        try { b = JsonSerializer.Deserialize<Backup>(File.ReadAllText(file)); }
        catch (JsonException) { b = null; }
        if (b is not { Format: "PadCloak-1", State: { Hidden: not null, Apps: not null } state })
            throw new InvalidDataException(Lang.T("Ce fichier n'est pas une sauvegarde PadCloak.", "This file is not a PadCloak backup."));
        if (!Mutate(_ => state)) return false;
        lock (_lock)
        {
            if (ActiveProfile != null) EndProfile();
            Config.Profiles = b.Profiles ?? new(); Config.StickyModels = b.StickyModels ?? new(); Config.Names = b.Names ?? new();
            _store.Save();
        }
        Changed?.Invoke();
        return true;
    }

    static bool Same(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);
    static List<string> Union(IEnumerable<string> a, IEnumerable<string> b)
    {
        var list = a.ToList();
        foreach (var x in b) if (!list.Any(y => Same(DeviceGroup.NodeOf(y), x))) list.Add(x);
        return list;
    }
}
