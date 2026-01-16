using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using Sorted.Core.Enums;

namespace UI.WPF.Converters
{
    public class CharTypeToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int intValue)
            {
                var charType = (ECharType)intValue;
                
                if (charType == ECharType.All)
                    return "All Characters";

                var selectedChars = new List<string>();
                foreach (ECharType type in Enum.GetValues(typeof(ECharType)))
                {
                    if (type != ECharType.All && charType.HasFlag(type))
                    {
                        selectedChars.Add(type.ToString());
                    }
                }

                if (selectedChars.Count == 0)
                    return "None";

                return string.Join(" | ", selectedChars);
            }
            return "Unknown";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
