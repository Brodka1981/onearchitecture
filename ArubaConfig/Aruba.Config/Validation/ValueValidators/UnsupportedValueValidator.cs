using Aruba.Config.Entities;
using System;

namespace Aruba.Config.Validation.ValueValidators
{
    internal class UnsupportedValueValidator : ValueValidator
    {
        protected override bool PerformValidation(object value, Type valueType, ValidationRule rule)
        {
            throw new InvalidOperationException(String.Format("Rule with ID={0} tried to validate unsupported type.", rule.ID));
        }
    }
}