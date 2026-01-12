using Aruba.Config.Entities;
using System;

namespace Aruba.Config.Validation.ValueValidators
{
    internal class RequiredValueValidator : ValueValidator
    {
        internal RequiredValueValidator() : base() { }

        internal RequiredValueValidator(ValueValidator nextValidator) : base(nextValidator) { }

        protected override bool PerformValidation(object value, Type valueType, ValidationRule rule)
        {
            var isNullable = valueType.IsGenericType && valueType.GetGenericTypeDefinition() == typeof(Nullable<>);
            var isString = valueType == typeof(string);
            return !(isNullable && value == null || isString && String.IsNullOrWhiteSpace(Convert.ToString(value)));
        }
    }
}