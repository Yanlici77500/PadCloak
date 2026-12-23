using System.ComponentModel;
using System.Globalization;

namespace PadCloak.Core;

/// <summary>Langue de l'interface. Chaque texte s'écrit sur place en deux versions : Lang.T("français", "English").</summary>
public sealed class Lang : INotifyPropertyChanged
{
    public static Lang Instance { get; } = new();
    bool _english;
    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsEnglish
    {
        get => _english;
        set { if (_english == value) return; _english = value; PropertyChanged?.Invoke(this, new(nameof(IsEnglish))); }
    }

    public string Code => _english ? "en" : "fr";
    public static string T(string fr, string en) => Instance._english ? en : fr;

    /// <summary>Choix enregistré, sinon la langue de Windows.</summary>
    public static void Init(string? saved) =>
        Instance.IsEnglish = (saved ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName) != "fr";
}
