using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace PadCloak;

/// <summary>Thèmes sombre et clair. Les écrans utilisent DynamicResource : le changement est immédiat.</summary>
static class Theme
{
    static readonly (string Key, string Dark, string Light)[] Colors =
    {
        ("Bg", "#14191C", "#F3F6F6"), ("Side", "#0F1315", "#E4EBEB"), ("Card", "#1D2428", "#FFFFFF"), ("Line", "#2F393E", "#C3CECF"),
        ("Hover", "#283237", "#D5DFDF"), ("Text", "#EEF3F3", "#16201F"), ("Dim", "#9FB0B3", "#4B5C5F"), ("Accent", "#2DB3A6", "#0F766E"),
        ("AccentDark", "#0F766E", "#0F766E"), ("Warm", "#FDBA74", "#8A4300"), ("WarmBg", "#3A2C1C", "#FBE6CC"), ("OnAccent", "#0B1F1D", "#FFFFFF"), ("OnPrimary", "#FFFFFF", "#FFFFFF"),
    };
    public static bool Light { get; private set; }

    public static void Apply(bool light)
    {
        Light = light;
        foreach (var (key, dark, lightColor) in Colors)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? lightColor : dark)); b.Freeze();
            Application.Current.Resources[key] = b;
        }
        foreach (Window w in Application.Current.Windows) TitleBar(w);
    }

    [DllImport("dwmapi")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int v, int size);

    /// <summary>Barre de titre assortie (Windows 10 20H1 et plus ; ignoré avant).</summary>
    public static void TitleBar(Window w)
    {
        int dark = Light ? 0 : 1;
        var h = new WindowInteropHelper(w).Handle;
        if (h != IntPtr.Zero) DwmSetWindowAttribute(h, 20, ref dark, 4);
    }
}
