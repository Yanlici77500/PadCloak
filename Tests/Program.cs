using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PadCloak.Core;

int failed = 0, passed = 0;
void Check(string name, bool ok) { if (ok) passed++; else { failed++; Console.WriteLine("ECHEC  " + name); } }

// Avec --culture tr-TR : mêmes tests sur un Windows turc, où « i » et « I » ne se comparent pas pareil.
if (Array.IndexOf(args, "--culture") is var ci and >= 0) System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.CurrentCulture = new(args[ci + 1]);

if (args.Contains("--live"))
{
    foreach (var g in Games.Find()) Console.WriteLine($"JEU {g.Source} {g.Name} -> {g.Exe}");
    foreach (var d in DeviceScanner.Scan())
        Console.WriteLine($"{d.Kind,-8} {(d.Present ? "branché" : "absent ")} {(d.Virtual ? "VIRT" : "    ")} {d.Model} {d.Name} | {DeviceScanner.Probe(d)} | branché le {DateTime.FromFileTime(d.Arrived)}\n     hid={string.Join(", ", d.HidNodes)}\n     +  ={string.Join(", ", d.ExtraNodes)}");
    try { Console.WriteLine(new HidHideDriver().Transact().After is var s ? $"PILOTE actif={s.Active} inverse={s.Inverse}\n  masqués:\n    {string.Join("\n    ", s.Hidden)}\n  applis:\n    {string.Join("\n    ", s.Apps.Select(AppPaths.ToDos))}" : ""); }
    catch (Exception e) { Console.WriteLine("PILOTE " + e.GetType().Name); }
    Console.WriteLine("SCRIPT " + HidHideSetup.Script(HidHideSetup.Winget() ?? "winget.exe")); Console.WriteLine($"HIDHIDE installé={HidHideSetup.IsInstalled()} winget={HidHideSetup.Winget()}");
    foreach (var d in DeviceScanner.Scan().Where(d => d.Present && d.Kind is DeviceKind.Gamepad or DeviceKind.Audio))
    {
        if (HidPadReader.Open(d, !d.IsGaming) is not var (stream, length)) { Console.WriteLine($"LECTURE {d.Name} : impossible"); continue; }
        var buf = new byte[length]; using var stop = new System.Threading.CancellationTokenSource(3000);
        try { int got = await stream.ReadAsync(buf, stop.Token); Console.WriteLine($"LECTURE {d.Name} : {got} octets, message {buf[0]:X2}"); }
        catch (OperationCanceledException) { Console.WriteLine($"LECTURE {d.Name} : ouverte, messages de {length} octets, rien reçu en 3 s"); }
        stream.Dispose();
    }
    foreach (var (t, files) in DoublePad.Running()) Console.WriteLine($"REMAPPEUR {t} {string.Join(", ", files)}");
    // Réglages en mémoire et aucun changement demandé : le pilote est seulement lu.
    var live = new Engine(new HidHideDriver(), new ConfigStore(null)); live.Refresh();
    foreach (var f in Diagnosis.Run(live, new HashSet<string>())) Console.WriteLine($"DIAG {f.Level} {f.Text}");
    return 0;
}

// Essai réel : affiche puis remasque une manette, et remet toujours l'état de départ.
if (args.Contains("--live-write"))
{
    var drv = new HidHideDriver();
    DriverState start;
    try { start = drv.Transact().After; } catch (Exception e) { Console.WriteLine("ARRET, rien change : " + e.GetType().Name); return 2; }
    var dirLive = args[Array.IndexOf(args, "--live-write") + 1];
    Directory.CreateDirectory(dirLive);
    File.WriteAllText(Path.Combine(dirLive, "avant.json"), System.Text.Json.JsonSerializer.Serialize(start, ConfigStore.Json));
    Console.WriteLine($"depart : actif={start.Active} inverse={start.Inverse} masques={start.Hidden.Count} applis={start.Apps.Count}");
    foreach (var h in start.Hidden) Console.WriteLine("  masque " + h);
    foreach (var a in start.Apps) Console.WriteLine("  appli  " + AppPaths.ToDos(a));
    try
    {
        var eng = new Engine(drv, new ConfigStore(Path.Combine(dirLive, "cfg-" + Guid.NewGuid().ToString("N"))));
        eng.Refresh();
        var p = eng.Devices.First(d => d.IsGaming && d.Present && !d.Virtual);
        void Step(string what, bool ok, Visibility3 want)
        {
            System.Threading.Thread.Sleep(500);
            var got = DeviceScanner.Probe(p);
            Check(what, ok && got == want);
            Console.WriteLine($"{what} : appel={ok} vu={got} attendu={want}");
        }
        Console.WriteLine($"manette : {p.Name}, au depart {DeviceScanner.Probe(p)}");
        Step("afficher", eng.SetHidden(p, false), Visibility3.Visible);
        Step("masquer", eng.SetHidden(p, true), Visibility3.Blocked);
        Step("couper le masquage", eng.SetActive(false), Visibility3.Visible);
        Step("reactiver", eng.SetActive(true), Visibility3.Blocked);
        Check("ajout appli", eng.AddApps(new[] { Environment.ProcessPath! }).Count == 0); Step("appli autorisee", eng.Status == DriverStatus.Ok, Visibility3.Visible);
        Step("appli retiree", eng.RemoveApp(AppPaths.ToNt(Environment.ProcessPath!)!), Visibility3.Blocked);
    }
    finally
    {
        for (int i = 0; ; i++)
            try { drv.Transact(_ => start); break; } catch (DriverBusyException) when (i < 20) { System.Threading.Thread.Sleep(500); }
        var end = drv.Transact().After;
        bool same = end.Active == start.Active && end.Inverse == start.Inverse && end.Hidden.SequenceEqual(start.Hidden) && end.Apps.SequenceEqual(start.Apps);
        Check("etat de depart remis", same);
        Console.WriteLine("etat de depart remis a l'identique : " + same);
    }
    Console.WriteLine($"{passed} reussis, {failed} echoues");
    return failed;
}

var root = Path.Combine(AppContext.BaseDirectory, "padcloak-tests-" + Guid.NewGuid().ToString("N"));
int n = 0;
var pad = new DeviceGroup("{pad}", "Manette", "045E:0B12", DeviceKind.Gamepad, true, false, new[] { @"HID\PAD\1" }, new[] { @"USB\PAD\1" });
var pad2 = pad with { Key = "{pad2}", HidNodes = new[] { @"HID\PAD\2" }, ExtraNodes = Array.Empty<string>() };
var virt = pad with { Key = "{virt}", Virtual = true, HidNodes = new[] { @"HID\VIRT\1" }, ExtraNodes = Array.Empty<string>() };
var kb = pad with { Key = "{kb}", Kind = DeviceKind.KeyboardMouse, Model = "046D:0001", HidNodes = new[] { @"HID\KB\1" }, ExtraNodes = Array.Empty<string>() };
var running = new HashSet<string>();
var clock = new DateTime(2026, 1, 1);
var devices = new List<DeviceGroup> { pad, pad2, virt, kb };
(Engine, MemoryDriver, string) New(string? dir = null, MemoryDriver? drv = null)
{
    dir ??= Path.Combine(root, (n++).ToString()); drv ??= new MemoryDriver();
    var e = new Engine(drv, new ConfigStore(dir), () => devices, running.Contains, () => clock);
    e.Refresh();
    return (e, drv, dir);
}
bool Has(MemoryDriver d, string node) => d.State.Hidden.Contains(node);

// Format du pilote
Check("multisz aller-retour", MultiSz.Decode(MultiSz.Encode(new[] { "a", "é&b" }), MultiSz.Encode(new[] { "a", "é&b" }).Length).SequenceEqual(new[] { "a", "é&b" }));
Check("multisz vide = 2 nuls", MultiSz.Encode(Array.Empty<string>()).Length == 4 && MultiSz.Decode(new byte[4], 4).Count == 0);

// Modèles et types
Check("modèle USB", DeviceScanner.ModelOf(@"USB\VID_045E&PID_0B12\30") == "045E:0B12");
Check("modèle BT classique", DeviceScanner.ModelOf(@"HID\{00001124-0000-1000-8000-00805F9B34FB}_VID&0002054C_PID&05C4\8") == "054C:05C4");
Check("modèle BLE", DeviceScanner.ModelOf(@"BTHLEDEVICE\{1812}_DEV_VID&02045E_PID&0B13_REV&0509\9") == "045E:0B13");
Check("type manette", DeviceScanner.Classify(new[] { "HID_DEVICE_UP:0001_U:0005" }) == DeviceKind.Gamepad);
Check("type autre", DeviceScanner.Classify(new[] { "HID_DEVICE_UP:000C_U:0001" }) == DeviceKind.Other);

// Masquer / afficher / annuler
{
    var (e, d, _) = New();
    d.State = d.State with { Hidden = new[] { @"HID\AUTRE\9" } };
    e.SetHidden(pad, true);
    Check("masque tous les nœuds + active", Has(d, @"HID\PAD\1") && Has(d, @"USB\PAD\1") && d.State.Active);
    e.SetHidden(pad, false);
    Check("affiche sans toucher au reste", d.State.Hidden.SequenceEqual(new[] { @"HID\AUTRE\9" }));
    Check("orpheline détectée", e.Orphans().SequenceEqual(new[] { @"HID\AUTRE\9" }));
    e.Undo(); Check("annuler", Has(d, @"HID\PAD\1"));
    e.RemoveOrphans(); Check("nettoyage ciblé", !Has(d, @"HID\AUTRE\9") && Has(d, @"HID\PAD\1"));
    e.RestoreOriginal(); Check("retour origine", d.State.Hidden.Count == 0 && !d.State.Active);
}
// Suffixe de session
{
    var (e, d, _) = New();
    d.State = d.State with { Hidden = new[] { @"HID\PAD\1!3" } }; e.Refresh();
    Check("suffixe session reconnu", pad.IsHiddenIn(d.State.Hidden));
    e.SetHidden(pad, true); Check("pas de doublon avec suffixe", d.State.Hidden.Count(h => h.StartsWith(@"HID\PAD\1")) == 1);
}
// Suivi du modèle
{
    var (e, d, _) = New();
    e.SetSticky(pad, true); e.Refresh();
    Check("suivi masque les 2 ports", Has(d, @"HID\PAD\1") && Has(d, @"HID\PAD\2"));
    Check("suivi épargne la virtuelle", !Has(d, @"HID\VIRT\1"));
    e.SetHidden(pad, false); e.Refresh();
    Check("afficher arrête le suivi", !Has(d, @"HID\PAD\1") && e.Config.StickyModels.Count == 0);
}
// Profils
Profile Prof() => new() { Name = "Jeu", Exe = @"C:\jeu.exe", Devices = { new ProfileDevice { Key = pad.Key, Model = pad.Model, Nodes = pad.AllNodes.ToList() } } };
{
    var (e, d, dir) = New();
    e.SetHidden(pad2, true); e.SetHidden(kb, true);
    var before = d.State;
    e.SaveProfile(Prof()); e.Tick();
    Check("rien sans jeu", d.State.SameAs(before));
    running.Add(@"C:\jeu.exe"); e.Tick();
    Check("profil exact", Has(d, @"HID\PAD\1") && !Has(d, @"HID\PAD\2") && Has(d, @"HID\KB\1") && e.ActiveProfile != null);
    e.RemoveApp("x"); e.SetInverse(true);
    running.Clear(); e.Tick();
    Check("état remis + changement manuel gardé", d.State.SameAs(before with { Inverse = true }) && e.Config.Restore == null);

    // Plantage pendant le jeu
    before = d.State; running.Add(@"C:\jeu.exe"); e.Tick(); running.Clear();
    var (e2, _, _) = New(dir, d); e2.Tick();
    Check("récupération après plantage", d.State.SameAs(before) && e2.Config.Restore == null);

    // Pilote occupé à la fermeture du jeu
    running.Add(@"C:\jeu.exe"); e2.Tick(); running.Clear();
    d.Fail = new DriverBusyException(); e2.Tick();
    Check("occupé signalé", e2.Status == DriverStatus.Busy && e2.Config.Restore != null);
    d.Fail = null; e2.Tick();
    Check("réessai réussi", d.State.SameAs(before) && e2.Status == DriverStatus.Ok);

    // Lancement préparé
    e2.Prepare(e2.Config.Profiles[0], TimeSpan.FromSeconds(60)); e2.Tick();
    Check("masqué avant lancement", Has(d, @"HID\PAD\1") && e2.ActiveProfile != null);
    clock = clock.AddSeconds(61); e2.Tick();
    Check("délai dépassé = état remis", d.State.SameAs(before));
    e2.Prepare(e2.Config.Profiles[0], TimeSpan.FromSeconds(60)); e2.DeleteProfile(e2.Config.Profiles[0].Id);
    Check("supprimer un profil actif remet l'état", d.State.SameAs(before) && e2.Config.Profiles.Count == 0);
}
// Réessais silencieux pendant que le pilote est occupé
{
    var (e, d, _) = New(); int events = 0; e.Changed += () => events++;
    d.Fail = new DriverBusyException(); e.Refresh(false, true); e.Refresh(false, true);
    Check("un seul signal quand occupé", events == 1 && e.Status == DriverStatus.Busy);
    Check("changement refusé quand occupé", !e.SetHidden(pad, true) && d.State.Hidden.Count == 0);
    d.Fail = null; events = 0; e.Refresh(false, true); Check("retour signalé", events == 1 && e.Status == DriverStatus.Ok);
}
// Sauvegarde
{
    var (e, d, dir) = New(); e.SetHidden(pad, true); e.SaveProfile(Prof());
    var f = Path.Combine(dir, "b.json"); e.Export(f);
    var (e2, d2, _) = New(); e2.Import(f);
    Check("export/import", d2.State.SameAs(d.State) && e2.Config.Profiles.Count == 1);
    File.WriteAllText(f, "{}"); bool threw = false; var keep = d2.State;
    try { e2.Import(f); } catch (InvalidDataException) { threw = true; }
    Check("mauvais fichier refusé", threw && d2.State.SameAs(keep));
    File.WriteAllText(Path.Combine(dir, "config.json"), "{cassé");
    Check("config abîmée tolérée", new ConfigStore(dir).Data.Profiles.Count == 0 && File.Exists(Path.Combine(dir, "config.json.abime")));
}
// Rappel de rebranchement
{
    var t = new ReplugTracker(); var p = pad with { Arrived = 1 };
    var vis = DriverState.Empty with { Active = true, Apps = new[] { "jeuA" } };
    var hid = vis with { Hidden = pad.AllNodes.Concat(virt.AllNodes).Concat(kb.AllNodes).ToList() };
    Check("pas de rappel au départ", !t.Needs(p, vis));
    Check("appli ajoutée sans manette masquée = rien", !t.Needs(p, vis with { Apps = new[] { "jeuA", "jeuB" } }));
    Check("rappel après masquage", t.Needs(p, hid) && t.Needs(p, hid));
    Check("retour au réglage de départ", !t.Needs(p, vis) && !t.Needs(p, hid with { Active = false }));
    p = p with { Arrived = 2 };
    Check("rebranchée = plus de rappel", !t.Needs(p, hid));
    Check("rappel aussi quand on réaffiche", t.Needs(p, vis));
    Check("rappel après appli ajoutée", t.Needs(p, hid with { Apps = new[] { "jeuA", "jeuB" } }));
    Check("rappel après appli retirée", t.Needs(p, hid with { Apps = Array.Empty<string>() }));
    Check("rappel après mode inversé", t.Needs(p, hid with { Inverse = true }));
    Check("ordre et casse des applis sans effet", !t.Needs(p, hid with { Apps = new[] { "JEUA" } }));
    Check("débranchée = rappel effacé", !t.Needs(p with { Present = false }, vis) && !t.Needs(p, vis));
    Check("jamais pour virtuelle ou clavier", !t.Needs(virt, vis) && !t.Needs(virt, hid) && !t.Needs(kb, vis) && !t.Needs(kb, hid));
}
// Retour après rebranchement, jeu en attente
{
    var t = new ReplugTracker(); var p = pad with { Arrived = 1 }; var vis = DriverState.Empty; var hid = vis with { Active = true, Hidden = pad.AllNodes.ToList() };
    int Done(DeviceGroup d, DriverState s) => t.TakeDone(new[] { d, virt, kb }, s).Count;
    Check("rien au départ", Done(p, vis) == 0);
    Check("attend le rebranchement", Done(p, hid) == 0 && Done(p, hid) == 0 && Done(p with { Present = false }, hid) == 0);
    Check("retour signalé une seule fois", Done(p with { Arrived = 2 }, hid) == 1 && Done(p with { Arrived = 2 }, hid) == 0);
    Check("réglage annulé = pas de message", Done(p with { Arrived = 2 }, vis) == 0 && Done(p with { Arrived = 2 }, hid) == 0 && Done(p with { Arrived = 3 }, hid) == 0);
    Check("rebranchement très rapide vu", Done(p with { Arrived = 3 }, vis) == 0 && Done(p with { Arrived = 4 }, vis) == 1);
    var w = new PendingLaunch(new Profile(), new[] { p, pad2 with { Arrived = 1 } });
    Check("jeu en attente", !w.Ready(new[] { p, pad2 with { Arrived = 1 } }) && !w.Ready(new[] { p with { Arrived = 2 }, pad2 with { Arrived = 1 } }) && !w.Ready(new[] { p with { Arrived = 2 } })
        && w.Ready(new[] { p with { Arrived = 2 }, pad2 with { Arrived = 2 } }));

    // La manette revient avec d'autres nœuds pendant l'attente
    var (e, d, _) = New(); var before = d.State; e.SaveProfile(Prof()); var pr = e.Config.Profiles[0];
    e.Prepare(pr, TimeSpan.FromMinutes(10)); clock = clock.AddMinutes(9); e.Tick(); Check("profil gardé pendant l'attente", e.ActiveProfile != null);
    devices[0] = pad with { HidNodes = new[] { @"HID\PAD\NEUF" } }; e.Refresh(); e.Prepare(pr, TimeSpan.FromSeconds(90));
    Check("nouveaux nœuds masqués au lancement", Has(d, @"HID\PAD\NEUF"));
    e.Prepare(pr, TimeSpan.Zero); e.Tick(); Check("annuler remet l'état", d.State.SameAs(before) && e.ActiveProfile == null);
    e.Prepare(pr, TimeSpan.FromMinutes(10)); clock = clock.AddMinutes(11); e.Tick(); Check("attente trop longue = état remis", d.State.SameAs(before) && e.ActiveProfile == null);
    devices[0] = pad;
}
// Installation de HidHide
{
    var c = HidHideSetup.Script(@"C:\a b\winget.exe");
    Check("commande d'installation", c.Contains("\"C:\\a b\\winget.exe\" install --id Nefarius.HidHide -e --source winget --interactive") && !c.Contains("--silent") && !c.Contains("--accept"));
}
// Mises à jour
{
    var (api, prefix) = (Updater.Api, Updater.Prefix); Updater.Prefix = "https://github.com/x/PadCloak/releases/download/"; var cur = new Version(2, 8, 0, 0); var sha = new string('a', 64);
    string Rel(string tag, string file = "PadCloak-2.9.zip", string host = "https://github.com/x/PadCloak/releases/download/") => $"{{\"tag_name\":\"{tag}\",\"assets\":[{{\"name\":\"Source.zip\",\"browser_download_url\":\"{host}s\"}},{{\"name\":\"{file}\",\"browser_download_url\":\"{host}v/{file}\",\"digest\":\"sha256:{sha}\"}}]}}";
    Check("maj : trouvée", Updater.Parse(Rel("v2.9"), cur) is { } u && u.Version == new Version(2, 9, 0) && u.Sha256 == sha && u.Url.EndsWith("/PadCloak-2.9.zip"));
    Check("maj : 2.10 après 2.9", Updater.Parse(Rel("2.10"), new Version(2, 9, 0, 0)) != null);
    Check("maj : même version ou plus vieille", Updater.Parse(Rel("v2.8"), cur) == null && Updater.Parse(Rel("v2.7"), cur) == null);
    Check("maj : autre site refusé", Updater.Parse(Rel("v2.9", host: "https://exemple.com/"), cur) == null);
    Check("maj : mauvais fichier ignoré", Updater.Parse(Rel("v2.9", "autre.zip"), cur) == null && Updater.Parse("{}", cur) == null && Updater.Parse("{\"tag_name\":\"v2.9\"}", cur) == null);
    var dir = Path.Combine(root, "maj"); Directory.CreateDirectory(dir); var exe = Path.Combine(dir, "a.exe");
    File.WriteAllText(exe, "ancien"); File.WriteAllText(exe + ".new", "neuf"); File.WriteAllText(exe + ".old", "reste");
    Updater.Install(exe + ".new", exe); Check("maj : remplacée", File.ReadAllText(exe) == "neuf" && File.ReadAllText(exe + ".old") == "ancien");
    Updater.Clean(exe); Check("maj : ménage", Directory.GetFiles(dir).Length == 1);
    bool failed2 = false; try { Updater.Install(exe + ".new", exe); } catch (IOException) { failed2 = true; }
    Check("maj : échec = ancienne version gardée", failed2 && File.ReadAllText(exe) == "neuf");
    (Updater.Api, Updater.Prefix) = (api, prefix);
}
// PadCloak toujours autorisé
{
    const string me = @"\Device\X\PadCloak.exe", old = @"\Device\X\ancien\PadCloak.exe"; var dir = Path.Combine(root, "soi"); var d = new MemoryDriver();
    Engine Open(string self) { var x = new Engine(d, new ConfigStore(dir), () => devices, running.Contains, () => clock, self); x.Refresh(); return x; }
    bool Me(string a = me) => d.State.Apps.Contains(a);
    var e = Open(old); Check("s'autorise au premier lancement", Me(old) && e.Config.Original!.Apps.Count == 0 && !e.CanUndo);
    e = Open(me); Check("déplacé : ancienne entrée remplacée", d.State.Apps.SequenceEqual(new[] { me }));
    e.RemoveApp(me); Check("ne se retire pas", Me());
    e.SetInverse(true); Check("absent de la liste des bloqués", !Me()); e.SetInverse(false); Check("revient après le mode inversé", Me());
    e.SaveProfile(Prof()); running.Add(@"C:\jeu.exe"); e.Tick(); Check("autorisé pendant un profil", Me() && e.ActiveProfile != null);
    running.Clear(); e.Tick(); Check("autorisé après un profil", Me() && e.ActiveProfile == null);
    e.SetHidden(pad, true); e.Undo(); Check("annuler le garde", Me() && !Has(d, @"HID\PAD\1"));
    e.RestoreOriginal(); Check("retour origine le garde", Me());
    e.DeleteProfile(e.Config.Profiles[0].Id); e.SetHidden(pad, true); Check("diag : PadCloak ne compte pas comme un jeu", Diagnosis.Verdict(Diagnosis.Run(e, new HashSet<string>())).Text.StartsWith("Aucun jeu n'a le droit"));
}
// Mesure du drift
{
    var now = clock; var t = new DriftTest(); PadState turn = new() { LX = 32767, RY = -32768 }, rest = new() { LX = 3277, RX = 300 };
    void Feed(PadState s, double sec) { for (double x = 0; x < sec; x += 0.05) { now = now.AddSeconds(0.05); t.Add(s, now); } }
    Check("drift : %", DriftTest.Percent(0, 0) == 0 && Math.Round(DriftTest.Percent(3277, 0)) == 10 && DriftTest.Percent(-32768, -32768) == 100);
    Feed(rest, 5); Check("drift : attend qu'on bouge", t.Phase == DriftPhase.Move && t.Round == 1);
    Feed(new PadState { LX = 32767 }, 1); Check("drift : attend les deux joysticks", t.Phase == DriftPhase.Move);
    Feed(turn, 1); Check("drift : attend qu'on lâche", t.Phase == DriftPhase.Release);
    Feed(rest, 1.3); Check("drift : mesure", t.Phase == DriftPhase.Measure); Feed(turn, 0.1); Check("drift : retouché, on recommence", t.Phase == DriftPhase.Release && t.Left == 0);
    Feed(rest, 3); Check("drift : essai suivant", t.Round == 2 && t.Phase == DriftPhase.Move && Math.Round(t.Left) == 10);
    Feed(turn, 0.2); Feed(rest with { LX = 6000 }, 3); Feed(turn, 0.2); Feed(rest, 3);
    Check("drift : garde le pire essai", t.Phase == DriftPhase.Done && !t.Stuck && Math.Round(t.Left) == 18 && Math.Round(t.Right) == 1);
    Check("drift : résultat", t.Result(null).Contains("gauche : 18 %, un peu de drift") && t.Result(null).Contains("droit : 1 %, normal") && t.Result(null).Contains("22 % (0,22"));
    Check("drift : comparaison", t.Result(new DriftRecord { Left = 30, Right = 2 }).Contains("(avant : 30 %)"));
    Check("drift : repères", DriftTest.Verdict(9) == "normal" && DriftTest.Verdict(24) == "drift important" && DriftTest.DeadZone(1, 1.2) == 5);
    t = new DriftTest(); Feed(turn, 14); Check("drift : jamais au centre", t.Stuck && t.Phase == DriftPhase.Done && t.Result(null).Contains("à réparer"));
    var (e, _, dir) = New(); e.SaveDrift("k", new DriftRecord { Left = 12 }); Check("drift : gardé", new ConfigStore(dir).Data.Drift["k"].Left == 12 && e.DriftOf("x") == null);
}
// Surveillance du drift
{
    var now = clock; var w = new DriftWatch(); var rest = new PadState { LX = 1000, RX = -500 };
    void Feed(PadState s, double sec) { for (double x = 0; x < sec; x += 0.05) { now = now.AddSeconds(0.05); w.Add(s, now); } }
    Feed(new PadState { LX = 30000 }, 3); Check("surveille : attend que la manette soit posée", !w.Started);
    Feed(rest, 1); Check("surveille : attend le calme", !w.Started); Feed(rest, 1.5); Check("surveille : démarre", w.Started && !w.Done);
    Feed(rest with { LX = 1800 }, 5); Check("surveille : petit tremblement ignoré", w.Left.Moves == 0);
    Feed(rest with { LX = 8000 }, 0.1); Feed(rest, 0.2); Feed(rest with { LX = 6000 }, 0.1); Feed(rest, 2); Check("surveille : un seul mouvement", w.Left.Moves == 1 && Math.Round(w.Left.Peak) == 24 && w.Right.Moves == 0);
    Feed(rest with { RY = 9000 }, 0.1); Feed(rest, 60); Feed(rest with { LX = -4000 }, 3); Feed(rest, 1); Check("surveille : deux joysticks", w.Left.Moves == 2 && w.Right.Moves == 1 && !w.Touched);
    Check("surveille : en cours", w.Progress().Contains("3 mouvements vus"));
    Feed(rest, 300); Check("surveille : s'arrête à 5 min", w.Done && w.Result().Contains("gauche : 2 mouvements, jusqu'à 24 %") && w.Result().Contains("droit : 1 mouvement,") && !w.Result().Contains("bouton"));
    w = new DriftWatch(); Feed(rest, 63); w.Stop(); Check("surveille : rien vu, arrêt avant la fin", w.Result().StartsWith("Rien n'a bougé tout seul en 1:0"));
    w = new DriftWatch(); Feed(rest, 3); Feed(rest with { Buttons = 0x1000 }, 0.1); w.Stop(); Check("surveille : manette touchée", w.Touched && w.Result().Contains("Un bouton a été touché"));
    w = new DriftWatch(); for (int i = 0; i < 40; i++) Feed(new PadState { LX = (short)(i % 2 * 12000) }, 0.5); Check("surveille : jamais calme", w.Started && w.Left.Moves > 0);
    w = new DriftWatch(); Feed(rest, 3); Feed(rest with { LX = 25000 }, 1); w.Stop(); Check("surveille : trop fort pour une zone morte", w.Result().Contains("à réparer"));
}
// Dessin de la manette
{
    var elite = pad with { Key = "{e}", Model = "045E:0B00" }; var sense = pad with { Key = "{s}", Model = "054C:0CE6" }; var fake = virt with { Model = "045E:028E" };
    Check("modèle exact", PadIdentity.Pick("045E:0B00", new[] { pad, elite })?.Key == "{e}");
    Check("modèle générique de Windows", PadIdentity.Pick("045E:02FF", new[] { kb, pad })?.Key == pad.Key && PadIdentity.Pick(null, new[] { pad })?.Key == pad.Key);
    Check("vraie manette derrière un remappeur", PadIdentity.Pick("045E:028E", new[] { fake, sense })?.Key == "{s}");
    Check("pas d'invention", PadIdentity.Pick("045E:028E", new[] { fake }) == null && PadIdentity.Pick("045E:02FF", new[] { pad with { Present = false } }) == null);
    Check("dessins", PadIdentity.Design("045E:0B12") == PadDesign.Xbox && PadIdentity.Design("045E:0B00") == PadDesign.Elite && PadIdentity.Design("054C:0CE6") == PadDesign.DualSense
        && PadIdentity.Design("054C:09CC") == PadDesign.DualShock && PadIdentity.Design("057E:2009") == PadDesign.SwitchPro && PadIdentity.Design(null) == PadDesign.Xbox);
}
// Pourquoi ça marche pas ?
{
    var none = new HashSet<string>(); var me = Environment.ProcessPath!;
    var (e, d, _) = New();
    string Say(ISet<string>? needs = null) => Diagnosis.Verdict(Diagnosis.Run(e, needs ?? none)).Text;
    Check("diag : rien de masqué", Say().StartsWith("Aucune manette n'est masquée. Masque-la"));
    e.SetHidden(pad, true); Check("diag : personne n'est autorisé", Say().StartsWith("Aucun jeu n'a le droit"));
    e.AddApps(new[] { me }); Check("diag : tout va bien", Say().StartsWith("Tout est bon"));
    Check("diag : à rebrancher", Say(new HashSet<string> { pad.Key }).StartsWith("Débranche puis rebranche"));
    e.SetActive(false); Check("diag : masquage coupé", Say().StartsWith("Le masquage est coupé")); e.SetActive(true);
    var p = Prof(); p.Exe = AppPaths.ToDos(AppPaths.ToNt(me)!); p.Enabled = false; e.SaveProfile(p); Check("diag : jeu autorisé par erreur", Say().Contains("Corriger"));
    e.RemoveApp(e.Conflict(p)!); running.Add(p.Exe); Check("diag : profil désactivé", Say().Contains("son profil est désactivé")); running.Clear();
    p.Exe = @"C:\nexiste\pas.exe"; Check("diag : jeu introuvable", Say().Contains("introuvable")); e.DeleteProfile(p.Id);
    e.SetInverse(true); Check("diag : mode inversé vide", Say().Contains("liste vide")); e.SetInverse(false);
    devices.Clear(); e.Refresh(); Check("diag : pas de manette", Say().StartsWith("Aucune manette n'est branchée")); devices.AddRange(new[] { pad, pad2, virt, kb });
    var real = HidHideSetup.IsInstalled; d.Fail = new DriverMissingException(); e.Refresh();
    HidHideSetup.IsInstalled = () => false; Check("diag : pilote absent", Say().Contains("Installer HidHide"));
    HidHideSetup.IsInstalled = () => true; Check("diag : redémarrage à faire", Say().Contains("Redémarre le PC") && !Say().Contains("Installer")); d.Fail = null; HidHideSetup.IsInstalled = real;
    var (e2, _, _) = New(); e2.SaveProfile(Prof()); e2.Config.Profiles[0].Exe = me;
    Check("diag : normal hors du jeu", Diagnosis.Verdict(Diagnosis.Run(e2, none)) is { Level: FindingLevel.Info } f && f.Text.Contains("« Jouer »"));
}
// Noms, conflit, applis par profil
{
    var (e, d, dir) = New(); var me = AppPaths.ToDos(AppPaths.ToNt(Environment.ProcessPath!)!); var meNt = AppPaths.ToNt(me)!;
    e.Rename(pad, " Salon "); Check("nom donné et enregistré", e.NameOf(pad) == "Salon" && new ConfigStore(dir).Data.Names[pad.Key] == "Salon");
    Check("nom repris dans les profils", e.NameOf(new ProfileDevice { Key = pad.Key, Model = pad.Model }) == "Salon");
    e.Rename(pad, ""); Check("nom vide = origine", e.NameOf(pad) == "Manette");
    var p = Prof(); p.Apps.Add(me); p.Apps.Add(@"C:\nexiste\pas.exe"); e.SaveProfile(p);
    var before = d.State; running.Add(p.Exe); e.Tick();
    Check("appli autorisée pendant le jeu", d.State.Apps.SequenceEqual(new[] { meNt }));
    running.Clear(); e.Tick(); Check("appli retirée après le jeu", d.State.SameAs(before));
    var q = Prof(); q.Exe = me; Check("pas de conflit", e.Conflict(q) == null);
    e.AddApps(new[] { me }); Check("conflit vu", e.Conflict(q) == meNt);
    e.RemoveApp(e.Conflict(q)!); Check("conflit corrigé", e.Conflict(q) == null && d.State.Apps.Count == 0);
    q.Launch = "file:///C:/x.exe"; Check("adresse inconnue refusée", !q.HasStoreLaunch);
    q.Launch = "steam://rungameid/10"; Check("adresse Steam acceptée", q.HasStoreLaunch);
}
// Jeux et reconnexion
{
    Check("bibliothèques Steam", Games.SteamLibraries("\"path\"\t\t\"D:\\\\SteamLibrary\"").SequenceEqual(new[] { @"D:\SteamLibrary" }));
    Check("manifeste Steam", Games.Value("\"name\"\t\"Bodycam\"", "name") == "Bodycam");
    Check("exe Unreal", Games.PickExe(new[] { ("Bodycam.exe", 200000L), (@"Bodycam\Binaries\Win64\Bodycam-Win64-Shipping.exe", 90000000L), (@"Engine\Extras\Redist\UEPrereqSetup_x64.exe", 40000000L) }, "Bodycam") == @"Bodycam\Binaries\Win64\Bodycam-Win64-Shipping.exe");
    Check("exe Unity", Games.PickExe(new[] { ("UnityCrashHandler64.exe", 1000000L), ("Jeu.exe", 600000L) }, "Jeu") == "Jeu.exe");
    Check("aucun exe", Games.PickExe(new[] { ("unins000.exe", 1L) }, "x") == null);
    var g = Games.ParseEpic("{\"DisplayName\":\"RL\",\"InstallLocation\":\"D:\\\\RL\",\"LaunchExecutable\":\"Bin/RL.exe\",\"AppName\":\"Sugar\"}");
    Check("manifeste Epic", g is { Name: "RL", Exe: @"D:\RL\Bin\RL.exe" } && g.Launch.StartsWith("com.epicgames.launcher://apps/Sugar"));
    Check("manifeste Epic abîmé", Games.ParseEpic("{x") == null && Games.ParseEpic("{}") == null);
}
// Langue
{
    Lang.Init("en");
    Check("noms anglais", DeviceScanner.KnownName("045E:0B12") == "Xbox Series controller" && DeviceScanner.KnownName("045E:0B13") == "Xbox Series controller (Bluetooth)"
        && DeviceScanner.KnownName("045E:0719") == "Xbox 360 Wireless controller" && DeviceScanner.KnownName("054C:0CE6") == "DualSense" && Lang.T("a", "b") == "b");
    Lang.Init("fr");
    Check("noms français", DeviceScanner.KnownName("045E:0B12") == "Manette Xbox Series" && DeviceScanner.KnownName("0000:0000") == null && Lang.T("a", "b") == "a");
    var dir = Path.Combine(root, "langue"); var st = new ConfigStore(dir);
    bool fresh = st.Data.Language == null; st.Data.Language = "en"; st.Save();
    Check("langue enregistrée", fresh && new ConfigStore(dir).Data.Language == "en");
}
// Toutes les langues
{
    Check("texte : valeurs", ((LangText)$"{1} sur {2.5:0}").Key == "{0} sur {1}" && new LangText[] { $"a{1}b" }[0].Fill("{0}{0}") == "11");
    Lang.Init("es"); int two = 2;
    Check("espagnol", Lang.T("oui", "yes") == "sí" && Lang.T($"{two} mouvements", $"{two} movements") == "2 movimientos" && DeviceScanner.KnownName("045E:0B12") == "Mando Xbox Series" && DeviceScanner.KnownName("057E:2006") == "Joy-Con izquierdo");
    Check("pas traduit : anglais", Lang.T("x", $"rien {two}") == "rien 2");
    Lang.Init("de"); Check("allemand", DeviceScanner.KnownName("045E:0B13") == "Xbox Series Controller (Bluetooth)" && DeviceScanner.KnownName("045E:0719") == "Xbox 360 Wireless Controller");
    Lang.Init("pt"); Check("portugais", DeviceScanner.KnownName("045E:0719") == "Controle Xbox 360 sem fio");
    foreach (var (c, name) in new[] { ("it", "Controller Xbox Series"), ("pl", "Kontroler Xbox Series"), ("ru", "Геймпад Xbox Series"), ("tr", "Xbox Series kolu") }) { Lang.Init(c); Check("nom de manette " + c, DeviceScanner.KnownName("045E:0B12") == name); }
    Lang.Init("xx"); Check("langue inconnue : anglais", Lang.Instance.Code == "en");
    static string Holes(string t) => string.Join(",", System.Text.RegularExpressions.Regex.Matches(t, @"\{\d\}").Select(m => m.Value).OrderBy(x => x));
    foreach (var c in Lang.All.Select(l => l.Code).Where(c => c is not ("fr" or "en")))
        Check("traductions " + c, Translations.Keys.Count > 280 && Translations.Keys.All(k => Translations.Find(c, k) is { Length: > 0 } t && Holes(t) == Holes(k)));
    Lang.Init("fr"); int parts = HidHideSetup.Script("w").Split('&').Length;
    foreach (var (c, _) in Lang.All) { Lang.Init(c); var sc = HidHideSetup.Script("w"); Check("terminal " + c, sc.Split('&').Length == parts && !sc.Contains('%') && !sc.Contains('<')); }
    Lang.Init("fr");
}
// Manettes lues directement
{
    byte[] R(int size, params (int At, int Value)[] v) { var b = new byte[size]; foreach (var (at, value) in v) b[at] = (byte)value; return b; }
    (int, int)[] Rest(int at) => new[] { (at, 128), (at + 1, 128), (at + 2, 128), (at + 3, 128) };
    PadState? P(string m, byte[] r, int len = 0) => HidPads.Parse(m, r, len == 0 ? r.Length : len, out _);
    var none = default(PadState);
    foreach (var (name, model, r) in new[]
    {
        ("DualShock 4 USB", "054C:09CC", R(64, Rest(1).Concat(new[] { (0, 1), (5, 8) }).ToArray())), ("DualShock 4 Bluetooth", "054C:05C4", R(547, Rest(3).Concat(new[] { (0, 0x11), (7, 8) }).ToArray())),
        ("DualSense USB", "054C:0CE6", R(64, Rest(1).Concat(new[] { (0, 1), (8, 8) }).ToArray())), ("DualSense Bluetooth simple", "054C:0CE6", R(78, Rest(1).Concat(new[] { (0, 1), (5, 8) }).ToArray())),
        ("DualSense Bluetooth complet", "054C:0DF2", R(78, Rest(2).Concat(new[] { (0, 0x31), (9, 8) }).ToArray())), ("Switch Pro Bluetooth", "057E:2009", R(12, (0, 0x3F), (3, 8), (5, 0x80), (7, 0x80), (9, 0x80), (11, 0x80))),
    }) Check(name + " au repos", P(model, r) is { } s0 && s0.Equals(none));
    var ds = P("054C:0CE6", R(64, (0, 1), (1, 0), (2, 0), (3, 255), (4, 255), (5, 40), (6, 255), (8, 0x20 | 1), (9, 0x01 | 0x20 | 0x80)))!.Value;
    Check("DualSense : joysticks et gâchettes", ds.LX == -32768 && ds.LY == 32767 && ds.RX == 32767 && ds.RY == -32767 && ds.LT == 40 && ds.RT == 255);
    Check("DualSense : croix, haut-droite, L1, Options, R3", ds.Buttons == (0x1000 | 1 | 8 | 0x100 | 0x10 | 0x80));
    var sw = P("057E:2009", R(12, (0, 0x3F), (1, 1 | 0x80), (2, 2), (3, 4), (4, 0xFF), (5, 0xFF), (6, 0), (7, 0), (9, 0x80), (11, 0x80)))!.Value;
    Check("Switch Pro : B en bas, +, bas, ZR, joystick", sw.Buttons == (0x1000 | 0x10 | 2) && sw.RT == 255 && sw.LT == 0 && sw.LX == 32767 && sw.LY == 32767);
    var full = R(64, (0, 0x30), (3, 4), (5, 2), (6, 0), (7, 0x08), (8, 0x80), (9, 0), (10, 0x08), (11, 0x80));
    Check("Switch Pro USB : approximatif", HidPads.Parse("057E:2009", full, 64, out bool rough) is { LX: 0, LY: 0, RX: 0, RY: 0 } f0 && rough && f0.Buttons == (0x1000 | 1));
    Check("message inconnu ou trop court", P("054C:0CE6", R(64, (0, 5))) == null && P("054C:0CE6", R(3)) == null && P("1234:5678", R(64)) == null);
    Check("manettes lues", HidPads.Supports(pad with { Model = "054C:0CE6", Virtual = false, Present = true, Kind = DeviceKind.Gamepad }) && !HidPads.Supports(pad with { Model = "054C:0CE6", Virtual = true }) && !HidPads.Supports(pad with { Model = "045E:0B12" }));
}
// Test des boutons
{
    var t = new ButtonTest(PadDesign.Xbox); PadState P(int b = 0, int lt = 0, int rt = 0, int lx = 0, int ly = 0, int rx = 0, int ry = 0) => new() { Buttons = (ushort)b, LT = (byte)lt, RT = (byte)rt, LX = (short)lx, LY = (short)ly, RX = (short)rx, RY = (short)ry };
    Check("boutons : tout reste au départ", t.Missing().Count == 18 && t.Names.Count == 16 && !t.Done);
    t.Add(P(0x1000)); t.Add(P(0x8000 | 1, lt: 120)); Check("boutons : A, Y, haut vus, gâchette à moitié non", !t.Missing().Contains("A") && !t.Missing().Contains("Y") && !t.Missing().Contains("↑") && t.Missing().Contains("LT") && t.Missing().Count == 15);
    t.Add(P(0xF3FF & ~0x0C00, 255, 255)); Check("boutons : il reste les joysticks", t.Missing().SequenceEqual(new[] { "Joystick gauche", "Joystick droit" }) && t.Text().Contains("Il reste"));
    foreach (var (x, y) in new[] { (30000, 0), (0, 30000), (-30000, 0) }) t.Add(P(lx: x, ly: y, rx: x, ry: y));
    Check("boutons : un côté manque", t.Missing().Count == 2); t.Add(P(ly: -30000)); Check("boutons : joystick gauche fini", t.Missing().Single() == "Joystick droit" && !t.Done);
    var stop = new ButtonTest(PadDesign.DualSense); stop.Add(P(0x1000)); stop.Stop(); stop.Add(P(0x2000)); Check("boutons : arrêté, garde ce qui manque", stop.Done && !stop.Missing().Contains("✕") && stop.Missing().Contains("○") && stop.Text().StartsWith("Pas de réponse"));
    t.Add(P(ry: -30000)); Check("boutons : tout marche", t.Done && t.Text().StartsWith("Tout marche"));
    Check("boutons : 16 noms différents partout", Enum.GetValues<PadDesign>().All(d => new ButtonTest(d).Names.Distinct().Count() == 16));
}
// Batterie faible
{
    Check("batterie : seuils", BatteryWatch.IsLow(15, null) == true && BatteryWatch.IsLow(16, 0) == null && BatteryWatch.IsLow(30, null) == false && BatteryWatch.IsLow(null, 1) == true && BatteryWatch.IsLow(null, 2) == null && BatteryWatch.IsLow(null, 3) == false && BatteryWatch.IsLow(null, null) == null);
    var b = new BatteryWatch(); var seen = new bool?[] { true, null, true, true, true, null, true, false, true, true }.Select(x => b.Tell("a", x)).ToArray();
    Check("batterie : une seule fois, puis après une recharge", seen.SequenceEqual(new[] { false, false, false, true, false, false, false, false, false, true }));
    Check("batterie : chaque manette à part", !b.Tell("b", true) && b.Tell("b", true));
}
// Garder seulement celle-ci
{
    DeviceGroup G(string k, string model = "045E:0B12", bool here = true, DeviceKind kind = DeviceKind.Gamepad, bool virt = false) => new(k, k, model, kind, here, virt, new[] { @"HID\" + k }, Array.Empty<string>());
    var a1 = G("a"); var b1 = G("b", "054C:0CE6"); var gone = G("absente", here: false); var board = G("clavier", kind: DeviceKind.KeyboardMouse); var list = new List<DeviceGroup> { a1, b1, gone, board };
    var e = new Engine(new MemoryDriver(), new ConfigStore(null), () => list); e.Refresh(); e.SetHidden(a1, true); e.SetSticky(a1, true); e.SetActive(false);
    Check("garder : proposé", e.CanKeepOnly(a1) && e.CanKeepOnly(b1) && !e.CanKeepOnly(gone) && !e.CanKeepOnly(board));
    Check("garder : une seule visible", e.KeepOnly(a1) && e.State.Active && !a1.IsHiddenIn(e.State.Hidden) && b1.IsHiddenIn(e.State.Hidden) && !gone.IsHiddenIn(e.State.Hidden) && !board.IsHiddenIn(e.State.Hidden));
    e.Refresh(); Check("garder : elle ne se remasque pas", !a1.IsHiddenIn(e.State.Hidden) && !e.CanKeepOnly(a1) && e.CanKeepOnly(b1));
    Check("garder : annulé d'un coup", e.Undo() && a1.IsHiddenIn(e.State.Hidden) && !b1.IsHiddenIn(e.State.Hidden) && !e.State.Active);
    list.Remove(b1); e.Refresh(); Check("garder : inutile avec une seule manette", !e.CanKeepOnly(a1));
}
// Version 3.0
Check("3.0 plus récente que 2.9", Updater.Parse("{\"tag_name\":\"v3.0\",\"assets\":[{\"name\":\"PadCloak-3.0.zip\",\"browser_download_url\":\"" + Updater.Prefix + "v3.0/PadCloak-3.0.zip\"}]}", new Version(2, 9, 0)) != null);
// Manette en double, guide, historique, signalement
{
    var real = new DeviceGroup("vraie", "DualSense", "054C:0CE6", DeviceKind.Gamepad, true, false, new[] { @"HID\VRAIE" }, Array.Empty<string>());
    var copy = new DeviceGroup("copie", "Xbox 360", "045E:028E", DeviceKind.Gamepad, true, true, new[] { @"HID\COPIE" }, Array.Empty<string>());
    var xbox = new DeviceGroup("xbox", "Xbox", "045E:0B12", DeviceKind.Gamepad, true, false, new[] { @"HID\XBOX" }, Array.Empty<string>());
    var list = new List<DeviceGroup> { real, copy, xbox }; var drv = new MemoryDriver();
    var e = new Engine(drv, new ConfigStore(null), () => list); e.Refresh();
    var tool = Environment.ProcessPath!; var run = DoublePad.Running(new[] { @"C:\x\DS4Windows.exe", @"C:\x\autre.exe", @"C:\y\reWASDEngine.exe", @"C:\y\reWASDService.exe" });
    Check("remappeurs reconnus", run.Count == 2 && run[0].Tool == "DS4Windows" && run[1].Files.Count == 2);
    List<(string, List<string>)> Ds4() => new() { ("DS4Windows", new() { tool }) };
    var hint = DoublePad.Find(e, Ds4);
    Check("double : seulement la PlayStation", hint is { Tool: "DS4Windows" } && hint.Pads.Single() == real && hint.SameAs(DoublePad.Find(e, Ds4)));
    Check("double : pas de remappeur ouvert", DoublePad.Find(e, () => new()) == null);
    list.Remove(copy); e.Refresh(); Check("double : pas de copie", DoublePad.Find(e, Ds4) == null); list.Add(copy); e.Refresh();
    Check("double : réglé d'un coup", e.HideFor(hint!.Pads, hint.Apps.Append(@"C:\nexiste\pas.exe"), out var bad) && bad.Count == 1 && e.State.Active && real.IsHiddenIn(e.State.Hidden) && !xbox.IsHiddenIn(e.State.Hidden) && e.State.Apps.Count == 1 && DoublePad.Find(e, Ds4) == null);
    Check("double : annulé d'un coup", e.Undo() && !real.IsHiddenIn(e.State.Hidden) && e.State.Apps.Count == 0);
    e.Config.IgnoreDouble = true; Check("double : ne plus proposer", DoublePad.Find(e, Ds4) == null);

    e.Config.Drift["k"] = new DriftRecord { Left = 1 }; Check("historique : reprend l'ancienne mesure", e.HistoryOf("k").Count == 1 && e.HistoryOf("x").Count == 0);
    for (int i = 2; i < 80; i++) e.SaveDrift("k", new DriftRecord { Left = i });
    Check("historique : 60 dernières", e.HistoryOf("k").Count == 60 && e.HistoryOf("k")[^1].Left == 79 && e.HistoryOf("k")[0].Left == 20 && e.DriftOf("k")!.Left == 79);

    e.Rename(real, "Manette de Zoé"); e.SaveProfile(new Profile { Name = "JeuSecret", Exe = @"C:\Users\zoe\secret.exe", Enabled = false, Devices = { new ProfileDevice { Key = "vraie", Name = "Zoé", Model = "054C:0CE6" } } });
    e.AddApps(new[] { tool }); drv.State = drv.State with { Apps = drv.State.Apps.Append(@"\Device\HarddiskVolume999\Users\zoe\prive.exe").ToList() }; e.Refresh();
    var report = Report.Text(e, new HashSet<string> { "vraie" }, "2.9"); var url = Report.Url(report);
    Check("signalement : rien de personnel", !new[] { "Zoé", "zoe", "Secret", "secret", "prive", Path.GetFileNameWithoutExtension(tool), Environment.UserName }.Any(x => report.Contains(x, StringComparison.OrdinalIgnoreCase)));
    Check("signalement : utile", report.Contains("DualSense (054C:0CE6)") && report.Contains("PadCloak 2.9") && report.Contains("Débranche puis rebranche"));
    Check("signalement : adresse", url.StartsWith("https://github.com/" + Updater.Repo + "/issues/new?body=") && url.Length < 8000 && !url.Contains(' '));

    Updater.Full = true; var cur = new Version(2, 9, 0);
    string Rel(params string[] names) => "{\"tag_name\":\"v3.0\",\"assets\":[" + string.Join(",", names.Select(n => $"{{\"name\":\"{n}\",\"browser_download_url\":\"{Updater.Prefix}v3.0/{n}\"}}")) + "]}";
    Check("maj complète : prend le zip complet", Updater.Parse(Rel("PadCloak-3.0.zip", "PadCloak-3.0-full.zip"), cur)?.Url.EndsWith("-full.zip") == true && Updater.Parse(Rel("PadCloak-3.0.zip"), cur) == null);
    Updater.Full = false; Check("maj légère : prend le zip léger", Updater.Parse(Rel("PadCloak-3.0-full.zip", "PadCloak-3.0.zip"), cur)?.Url.EndsWith("/PadCloak-3.0.zip") == true);
}
// Déménagement des réglages
{
    var a = Path.Combine(root, "ancien"); var b = Path.Combine(root, "nouveau");
    var st = new ConfigStore(a); st.Data.Hotkey = false; st.Save();
    ConfigStore.Migrate(a, b);
    Check("réglages déménagés, ancien dossier effacé", !new ConfigStore(b).Data.Hotkey && !Directory.Exists(a));
    new ConfigStore(a); ConfigStore.Migrate(a, b);
    Check("réglages présents jamais remplacés", !new ConfigStore(b).Data.Hotkey && Directory.Exists(a));
}
// Mode démo : rien sur le disque
{
    var st = new ConfigStore(null); st.Data.Hotkey = false; st.Save();
    Check("réglages en mémoire", !st.Data.Hotkey);
}
// Chemins réels
var self = Environment.ProcessPath!;
var nt = AppPaths.ToNt(self);
Check("chemin -> \\Device", nt != null && nt.StartsWith(@"\Device\HarddiskVolume"));
Check("aller-retour chemin", nt != null && AppPaths.ToNt(AppPaths.ToDos(nt)) == nt);
Check("fichier absent refusé", AppPaths.ToNt(@"C:\nexiste\pas.exe") == null);
Check("processus détecté", AppPaths.IsRunning(AppPaths.OfProcess(Environment.ProcessId)!));

Directory.Delete(root, true);
Console.WriteLine($"{passed} réussis, {failed} échoués");
return failed;
