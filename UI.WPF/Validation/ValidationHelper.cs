using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Sorted.UI.WPF.Validation
{
    public static class ValidationHelper
    {
        public static Dictionary<string, List<string>> ValidateObject(object obj)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(obj);
            var errors = new Dictionary<string, List<string>>();

            if (!Validator.TryValidateObject(obj, context, results, true))
            {
                foreach (var result in results)
                {
                    foreach (var memberName in result.MemberNames)
                    {
                        if (!errors.ContainsKey(memberName))
                        {
                            errors[memberName] = new List<string>();
                        }
                        errors[memberName].Add(result.ErrorMessage ?? "Validation Error");
                    }
                }
            }

            return errors;
        }

        public static List<string> ValidateProperty(object obj, string propertyName, object value)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(obj) { MemberName = propertyName };
            var errors = new List<string>();

            if (!Validator.TryValidateProperty(value, context, results))
            {
                foreach (var result in results)
                {
                    errors.Add(result.ErrorMessage ?? "Validation Error");
                }
            }

            return errors;
        }
    }
}
