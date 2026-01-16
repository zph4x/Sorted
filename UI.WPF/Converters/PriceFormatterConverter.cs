using System;
using System.Globalization;
using System.Windows.Data;

namespace UI.WPF.Converters
{
    public class PriceFormatterConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "0";

            if (value is int i)
            {
                return i.ToString("N0");
            }
            if (value is long l)
            {
                return l.ToString("N0");
            }
            if (value is double d)
            {
                return d.ToString("N0");
            }
            if (value is decimal m)
            {
                return m.ToString("N0");
            }

            return value?.ToString() ?? "0";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s)
            {
                if (long.TryParse(s.Replace(",", "").Replace(".", ""), out long result))
                {
                    return result; // Or int depending on target property, but simple return here might be enough if binding handles type conversion
                }
            }
            return 0;
        }
    }
}
