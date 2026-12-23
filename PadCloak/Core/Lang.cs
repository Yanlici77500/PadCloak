using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace PadCloak.Core;

/// <summary>
/// Un texte, avec ses valeurs gardées à part : « {0} manettes masquées » + 2.
/// Le modèle anglais sert de clé pour trouver les autres langues.
/// </summary>
[InterpolatedStringHandler]
public readonly struct LangText
{
    readonly StringBuilder _key;
    readonly List<string>? _values;

    public LangText(int literalLength, int formattedCount) { _key = new(literalLength + formattedCount * 3); _values = new(formattedCount); }
    LangText(string text) { _key = new(text); _values = null; }
    public static implicit operator LangText(string text) => new(text);

    public void AppendLiteral(string s) => _key.Append(s);
    public void AppendFormatted<T>(T value, string? format = null)
    {
        _key.Append('{').Append(_values!.Count).Append('}');
        _values.Add(value is IFormattable f ? f.ToString(format, CultureInfo.CurrentCulture) : value?.ToString() ?? "");
    }

    public string Key => _key.ToString();
    public string Fill(string model) { var v = _values; return v == null ? model : Regex.Replace(model, @"\{(\d+)\}", m => v[int.Parse(m.Groups[1].Value)]); }
    public override string ToString() => Fill(Key);
}

/// <summary>Langue de l'interface. Chaque texte s'écrit sur place en français et en anglais : Lang.T("français", "English"). Les autres langues sont dans Translations.cs.</summary>
public sealed class Lang : INotifyPropertyChanged
{
    public static readonly (string Code, string Name)[] All = { ("fr", "Français"), ("en", "English"), ("es", "Español"), ("de", "Deutsch"), ("pt", "Português (Brasil)"), ("it", "Italiano"), ("pl", "Polski"), ("ru", "Русский"), ("tr", "Türkçe") };

    public static Lang Instance { get; } = new();
    string _code = "fr";
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Code
    {
        get => _code;
        set { if (_code == value) return; _code = value; PropertyChanged?.Invoke(this, new(nameof(Code))); }
    }

    public string Name => All.First(l => l.Code == _code).Name;

    /// <summary>Un texte pas encore traduit s'affiche en anglais.</summary>
    public static string T(LangText fr, LangText en) => Instance._code switch
    {
        "fr" => fr.ToString(),
        "en" => en.ToString(),
        var c => Translations.Find(c, en.Key) is { } t ? en.Fill(t) : en.ToString(),
    };

    /// <summary>Choix enregistré, sinon la langue de Windows, sinon l'anglais.</summary>
    public static void Init(string? saved)
    {
        var want = saved ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        Instance.Code = All.Any(l => l.Code == want) ? want : "en";
    }
}
