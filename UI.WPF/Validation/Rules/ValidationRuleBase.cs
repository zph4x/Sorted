using System.Globalization;
using System.Windows.Controls;

namespace Sorted.UI.WPF.Validation.Rules
{
    public abstract class ValidationRuleBase : ValidationRule
    {
        public string ErrorMessage { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (!IsValid(value))
            {
                return new ValidationResult(false, ErrorMessage ?? "Validation failed.");
            }
            return ValidationResult.ValidResult;
        }

        protected abstract bool IsValid(object value);
    }
}
