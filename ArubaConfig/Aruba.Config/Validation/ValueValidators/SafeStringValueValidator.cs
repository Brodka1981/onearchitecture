using Aruba.Config.Entities;
using System;
using System.Text.RegularExpressions;


namespace Aruba.Config.Validation.ValueValidators
{
    internal class SafeStringValueValidator : ValueValidator
    {
        protected override bool PerformValidation(object value, Type valueType, ValidationRule rule)
        {


            var secString = value as SecureString;

            string valueToValidate = secString != null ? secString.GetClearTextValue() : null;

            return String.IsNullOrWhiteSpace(valueToValidate)
                || String.IsNullOrWhiteSpace(rule.ValidationRegex)
                || Regex.IsMatch(valueToValidate, rule.ValidationRegex);
        }
    }
}
