using System;
using System.Drawing;
using System.Windows.Forms;
using PadCloak.Core;

namespace PadCloak;

/// <summary>Icône de la zone de notification.</summary>
sealed class Tray : IDisposable
{
    readonly NotifyIcon _icon;
    readonly ToolStripMenuItem _active, _open, _quit;

    public Tray(Action open, Action toggle, Action quit)
    {
        _active = new ToolStripMenuItem("", null, (_, _) => toggle());
        var menu = new ContextMenuStrip();
        menu.Items.Add(_open = new ToolStripMenuItem("", null, (_, _) => open()) { Font = new Font(menu.Font, FontStyle.Bold) });
        menu.Items.Add(_active);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_quit = new ToolStripMenuItem("", null, (_, _) => quit()));
        _icon = new NotifyIcon { Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!), Text = "PadCloak", ContextMenuStrip = menu, Visible = true };
        _icon.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) open(); };
    }

    public void Update(bool active, bool enabled, string? profile)
    {
        _open.Text = Lang.T("Ouvrir PadCloak", "Open PadCloak"); _active.Text = Lang.T("Masquage actif", "Hiding on"); _quit.Text = Lang.T("Quitter", "Quit");
        _active.Checked = active; _active.Enabled = enabled;
        var t = profile != null ? Lang.T($"PadCloak : profil {profile}", $"PadCloak: profile {profile}") : active ? Lang.T("PadCloak : masquage actif", "PadCloak: hiding on") : Lang.T("PadCloak : masquage coupé", "PadCloak: hiding off");
        _icon.Text = t.Length > 63 ? t[..63] : t;
    }

    public void Balloon(string text) => _icon.ShowBalloonTip(4000, "PadCloak", text, ToolTipIcon.None);
    public void Dispose() { _icon.Visible = false; _icon.Dispose(); }
}
