using System.Globalization;
using System.Windows.Controls;

namespace Sorted.UI.WPF.Validation.Rules
{
    public class RangeValidationRule : ValidationRule
    {
        public int Min { get; set; }
        public int Max { get; set; } = int.MaxValue;
        public string ErrorMessage { get; set; } = "Value is out of range.";

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "Value cannot be null.");
            }

            if (!int.TryParse(value.ToString(), out int intValue))
            {
                return new ValidationResult(false, "Value must be a valid integer.");
            }

            if (intValue < Min || intValue > Max)
            {
                return new ValidationResult(false, string.Format("Value must be between {0} and {1}.", Min, Max));
            }

            return ValidationResult.ValidResult;
        }
    }
}
