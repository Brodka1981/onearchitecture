using Aruba.Config.Entities;
using System;

namespace Aruba.Config.Validation
{
    public static class Validator
    {
        public static ValidationResultSummary Validate(this object input, ValidationRulesCollection rules,
            int? companyID = null, int? productFamilyID = null, int? productID = null)
        {
            var entityValidator = new EntityValidator(input, rules, new ValidationRuleSelector(companyID, productFamilyID, productID));
            return entityValidator.ValidateEntity();
        }
    }
}