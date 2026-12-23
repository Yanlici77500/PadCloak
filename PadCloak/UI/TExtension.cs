using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using PadCloak.Core;

namespace PadCloak;

/// <summary>Texte XAML traduit, mis à jour en direct : {l:T 'français', 'English'}.</summary>
[MarkupExtensionReturnType(typeof(object))]
public sealed class TExtension : MarkupExtension, IValueConverter
{
    readonly LangText _fr, _en;
    public TExtension(string fr, string en) { _fr = fr; _en = en; }
    TExtension(LangText fr, LangText en) { _fr = fr; _en = en; }

    public static Binding Bind(LangText fr, LangText en) =>
        new(nameof(Lang.Code)) { Source = Lang.Instance, Mode = BindingMode.OneWay, Converter = new TExtension(fr, en) };

    public override object ProvideValue(IServiceProvider sp) => Bind(_fr, _en).ProvideValue(sp);
    public object Convert(object v, Type t, object p, CultureInfo c) => Lang.T(_fr, _en);
    public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotSupportedException();
}
