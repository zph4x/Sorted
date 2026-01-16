using System.Globalization;
using System.Windows.Controls;

namespace Sorted.UI.WPF.Validation.Rules
{
    public class NonEmptyValidationRule : ValidationRule
    {
        public string ErrorMessage { get; set; } = "Field cannot be empty.";

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult(false, ErrorMessage);
            }

            return ValidationResult.ValidResult;
        }
    }
}
