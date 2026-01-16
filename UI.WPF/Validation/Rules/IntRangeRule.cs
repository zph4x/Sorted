using System;

namespace Sorted.UI.WPF.Validation.Rules
{
    public class IntRangeRule : ValidationRuleBase
    {
        public int Min { get; set; } = int.MinValue;
        public int Max { get; set; } = int.MaxValue;

        protected override bool IsValid(object value)
        {
            if (value == null) return false;

            int intValue;
            if (value is int i)
            {
                intValue = i;
            }
            else if (!int.TryParse(value.ToString(), out intValue))
            {
                return false;
            }

            return intValue >= Min && intValue <= Max;
        }
    }
}
