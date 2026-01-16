using System;
using System.Globalization;
using System.Windows.Data;

namespace Sorted.UI.WPF.Theme
{
    /// <summary>
    /// Converts between AppTheme enum and boolean for radio button bindings.
    /// </summary>
    public class ThemeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is AppTheme theme && parameter is AppTheme targetTheme)
            {
                return theme == targetTheme;
            }
            if (value is AppTheme themeVal && parameter is string paramString && Enum.TryParse(paramString, out AppTheme targetThemeParsed))
            {
                return themeVal == targetThemeParsed;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked)
            {
                if (parameter is AppTheme targetTheme)
                {
                    return targetTheme;
                }
                if (parameter is string paramString && Enum.TryParse(paramString, out AppTheme targetThemeParsed))
                {
                    return targetThemeParsed;
                }
            }
            return Binding.DoNothing;
        }
    }
}
