using Aruba.Config.Entities;
using System;
using System.Text.RegularExpressions;
using System.Globalization;

namespace Aruba.Config.Validation.ValueValidators
{
    internal class NumericValueValidator : ValueValidator
    {
        protected override bool PerformValidation(object value, Type valueType, ValidationRule rule)
        {
            if (value == null)
            {
                return true;
            }
            var valueToValidate = Convert.ToDecimal(value);
            return !(rule.MinValue.HasValue && valueToValidate < rule.MinValue || rule.MaxValue.HasValue && valueToValidate > rule.MaxValue)
                && (String.IsNullOrWhiteSpace(rule.ValidationRegex) || Regex.IsMatch(valueToValidate.ToString(CultureInfo.InvariantCulture), rule.ValidationRegex));
        }
    }
}