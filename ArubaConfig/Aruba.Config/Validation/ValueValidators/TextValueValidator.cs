using Aruba.Config.Entities;
using System;
using System.Text.RegularExpressions;

namespace Aruba.Config.Validation.ValueValidators
{
    internal class TextValueValidator : ValueValidator
    {
        protected override bool PerformValidation(object value, Type valueType, ValidationRule rule)
        {
            var valueToValidate = Convert.ToString(value);
            return String.IsNullOrWhiteSpace(valueToValidate) 
                || String.IsNullOrWhiteSpace(rule.ValidationRegex) 
                || Regex.IsMatch(valueToValidate, rule.ValidationRegex);
        }
    }
}