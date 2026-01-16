namespace Sorted.UI.WPF.Validation.Rules
{
    public class NonEmptyRule : ValidationRuleBase
    {
        protected override bool IsValid(object value)
        {
            if (value == null) return false;
            return !string.IsNullOrWhiteSpace(value.ToString());
        }
    }
}
