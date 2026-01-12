using System;
using System.Collections.Generic;
using Aruba.Config.Entities;

namespace Aruba.Config.Validation.Tests
{
    internal static class ValidationRuleHelper
    {
        internal static ValidationRule CreateRuleForTestEntity1(string propertyName, int ruleID = 1)
        {
            return new ValidationRule()
            {
                ID = ruleID,
                EntityName = "Aruba.Config.Validation.Tests.TestEntity1",
                PropertyName = propertyName
            };
        }

        internal static ValidationRule CreateRuleForTestEntity2(string propertyName, int ruleID = 1)
        {
            return new ValidationRule()
            {
                ID = ruleID,
                EntityName = "Aruba.Config.Validation.Tests.TestEntity2",
                PropertyName = propertyName
            };
        }

        internal static ValidationRulesCollection ToValidationRulesCollection(this ValidationRule rule)
        {
            return new ValidationRulesCollection(new List<ValidationRule>() { rule });
        }

        internal static decimal DateTimeToDecimal(DateTime date)
        {
            return Convert.ToDecimal(date.ToString("yyyyMMddHHmmss"));
        }
    }
}