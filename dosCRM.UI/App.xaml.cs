using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace dosCRM.UI
{
    public partial class App : Application
    {
        public App()
        {
            // WPF bruger som standard amerikansk sprog til datoer og tal.
            // Her får hele appen computerens sprog (dansk: 03-12-2026).
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(
                    XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));
        }
    }
}