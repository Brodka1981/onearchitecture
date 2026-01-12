using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using Aruba.Config.Entities;

namespace Aruba.Config.Validation
{
    internal class EntityValidator
    {
        readonly object entity;
        readonly Type entityType;
        readonly ValidationRulesCollection rules;
        readonly IDictionary<string, ILookup<ValidationRuleSelector, ValidationRule>> entityRules;
        readonly ValidationRuleSelector ruleSelector;

        internal EntityValidator(object entity, ValidationRulesCollection rules, ValidationRuleSelector ruleSelector)
        {
            if (entity == null)
            {
                throw new ArgumentNullException("entity");
            }
            if (rules == null)
            {
                throw new ArgumentNullException("rules");
            }
            if (ruleSelector == null)
            {
                throw new ArgumentNullException("ruleSelector");
            }
            this.entity = entity;
            this.entityType = entity.GetType();
            this.rules = rules;
            this.entityRules = rules.GetRulesForEntity(this.entityType.FullName);
            this.ruleSelector = ruleSelector;
        }

        internal ValidationResultSummary ValidateEntity()
        {
            var details = new List<ValidationResult>();
            foreach (var group in this.entityRules)
            {
                var propertyInfo = this.GetPropertyInfoAndValue(group.Key);
                if (propertyInfo != null)
                {
                    var validateProp = this.ValidateProperty(propertyInfo);
                    details.AddRange(validateProp);
                }
            }
            return new ValidationResultSummary(details);
        }

        IList<ValidationResult> ValidateProperty(ChainedPropertyInfo propertyInfo)
        {
            var result = new List<ValidationResult>();
            var matchedRules = ValidationRulesCollection.GetRulesMatchingSelector(this.entityRules[propertyInfo.ChainedName], this.ruleSelector);
            foreach (var rule in matchedRules)
            {
                try
                {
                    var checkReferencePropertyConditionChain = this.CheckReferencePropertyConditionChain(rule);
                    var validateValue = !this.ValidateValue(propertyInfo.Value, propertyInfo.PropertyInfo.PropertyType, rule);
                    if (checkReferencePropertyConditionChain && validateValue)
                    {
                        result.Add(new ValidationResult(rule));
                    }
                }
                catch (Exception ex)
                {
                    result.Add(new ValidationResult(rule, ex));
                }
            }
            return result;
        }

        bool ValidateValue(object value, Type valueType, ValidationRule rule)
        {
            var validator = ValueValidator.GetValidator(valueType, rule.IsMandatory);
            return validator.ValidateValue(value, valueType, rule);
        }

        bool CheckReferencePropertyConditionChain(ValidationRule rule)
        {
            var referenceRule = rule.ReferencePropertyValidationRule;
            if (referenceRule == null)
            {
                return true;
            }
            return this.CheckReferencePropertyCondition(referenceRule)
                && this.CheckReferencePropertyConditionChain(referenceRule);
        }

        bool CheckReferencePropertyCondition(ValidationRule referencePropertyValidationRule)
        {
            var referencePropertyInfo = this.GetPropertyInfoAndValue(referencePropertyValidationRule.PropertyName);
            return referencePropertyInfo != null
                && this.ValidateValue(referencePropertyInfo.Value, referencePropertyInfo.PropertyInfo.PropertyType, referencePropertyValidationRule);
        }

        ChainedPropertyInfo GetPropertyInfoAndValue(string propertyChain)
        {
            if (String.IsNullOrWhiteSpace(propertyChain))
            {
                return null;
            }
            var propertySegments = propertyChain.Split('.');
            var currentLevel = 1;
            var currentLevelType = this.entityType;
            var currentLevelValue = this.entity;
            PropertyInfo currentLevelInfo = null;
            foreach (var propertyName in propertySegments)
            {
                currentLevelInfo = currentLevelType.GetProperty(propertyName);
                if (currentLevelInfo == null)
                {
                    return null;
                }
                currentLevelType = currentLevelInfo.PropertyType;
                currentLevelValue = currentLevelInfo.GetValue(currentLevelValue);
                if (currentLevelValue == null && currentLevel < propertySegments.Length)
                {
                    return null;
                }
                currentLevel++;
            }
            return new ChainedPropertyInfo(propertyChain, currentLevelInfo, currentLevelValue);
        }
    }
}