using Aruba.Config.Entities;
using System;

namespace Aruba.Config.Validation.ValueValidators
{
    internal class ReferenceValueValidator : ValueValidator
    {
        protected override bool PerformValidation(object value, Type valueType, ValidationRule rule)
        {
            return !(rule.IsMandatory && value == null);
        }
    }
}