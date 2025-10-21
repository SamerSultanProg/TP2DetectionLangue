using System;
using System.Globalization;
using System.Windows.Data;

namespace TP2Remise.Helpers
{
    public class BoolToOuiNonConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => (value is bool b && b) ? "Oui" : "Non";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => (value?.ToString()?.ToLower() == "oui");
    }
}
