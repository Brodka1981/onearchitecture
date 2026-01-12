using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.Config.Entities;

namespace Aruba.Config.Validation
{
    public class ValidationRulesCollection
    {
        readonly Dictionary<string, Dictionary<string, ILookup<ValidationRuleSelector, ValidationRule>>> rulesTree;
        
        public ValidationRulesCollection(IList<ValidationRule> rules)
        {
            if (rules == null)
            {
                throw new ArgumentNullException("rules");
            }
            this.Rules = rules;
            this.rulesTree = this.BuildRulesTree(rules);
        }

        public IList<ValidationRule> Rules { get; private set; }

        public IDictionary<string, ILookup<ValidationRuleSelector, ValidationRule>> GetRulesForEntity(string entityName)
        {
            if (String.IsNullOrEmpty(entityName))
            {
                throw new ArgumentNullException("entityName");
            }
            Dictionary<string, ILookup<ValidationRuleSelector, ValidationRule>> rules;
            return this.rulesTree.TryGetValue(entityName, out rules)
                ? rules
                : new Dictionary<string, ILookup<ValidationRuleSelector, ValidationRule>>();
        }

        public ILookup<ValidationRuleSelector, ValidationRule> GetRulesForEntityProperty(string entityName, string propertyName)
        {
            if (String.IsNullOrEmpty(entityName))
            {
                throw new ArgumentNullException("entityName");
            }
            if (String.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentNullException("propertyName");
            }
            ILookup<ValidationRuleSelector, ValidationRule> rules;
            return this.GetRulesForEntity(entityName).TryGetValue(propertyName, out rules)
                ? rules
                : Enumerable.Empty<ValidationRule>().ToLookup<ValidationRule, ValidationRuleSelector>(rule => null);
        }

        public IEnumerable<ValidationRule> GetRulesExactlyMatchingSelector(string entityName, string propertyName, ValidationRuleSelector selector)
        {
            if (String.IsNullOrEmpty(entityName))
            {
                throw new ArgumentNullException("entityName");
            }
            if (String.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentNullException("propertyName");
            }
            if (selector == null)
            {
                selector = ValidationRuleSelector.Empty;
            }
            return this.GetRulesForEntityProperty(entityName, propertyName)[selector];
        }

        public IEnumerable<ValidationRule> GetRulesExactlyMatchingSelector(string entityName, string propertyName,
            int? companyID = null, int? productFamilyID = null, int? productID = null)
        {
            return this.GetRulesExactlyMatchingSelector(entityName, propertyName, new ValidationRuleSelector(companyID, productFamilyID, productID));
        }

        public IEnumerable<ValidationRule> GetRulesMatchingSelector(string entityName, string propertyName, ValidationRuleSelector selector)
        {
            if (String.IsNullOrEmpty(entityName))
            {
                throw new ArgumentNullException("entityName");
            }
            if (String.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentNullException("propertyName");
            }
            if (selector == null)
            {
                selector = ValidationRuleSelector.Empty;
            }
            return GetRulesMatchingSelector(this.GetRulesForEntityProperty(entityName, propertyName), selector);
        }

        public IEnumerable<ValidationRule> GetRulesMatchingSelector(string entityName, string propertyName,
            int? companyID = null, int? productFamilyID = null, int? productID = null)
        {
            return this.GetRulesMatchingSelector(entityName, propertyName, new ValidationRuleSelector(companyID, productFamilyID, productID));
        }

        Dictionary<string, Dictionary<string, ILookup<ValidationRuleSelector, ValidationRule>>> BuildRulesTree(IList<ValidationRule> rules)
        {
            return rules
                .GroupBy(rule => rule.EntityName)
                .ToDictionary(entityGroup => entityGroup.Key, entityGroup => entityGroup
                    .GroupBy(rule => rule.PropertyName)
                    .ToDictionary(propertyGroup => propertyGroup.Key, propertyGroup => propertyGroup
                        .ToLookup(rule => new ValidationRuleSelector(rule.CompanyID, rule.ProductFamilyID, rule.ProductID))));
        }

        internal static IEnumerable<ValidationRule> GetRulesMatchingSelector(ILookup<ValidationRuleSelector, ValidationRule> rules, ValidationRuleSelector selector)
        {
            if (rules == null)
            {
                throw new ArgumentNullException("rules");
            }
            if (selector == null)
            {
                throw new ArgumentNullException("selector");
            }
            var matchedRules = rules[selector];
            while (matchedRules.Count() == 0 && selector != null)
            {
                selector = selector.CreateMoreGenericSelector();
                if (selector != null)
                {
                    matchedRules = rules[selector];
                }
            }
            return matchedRules;
        }
    }
}