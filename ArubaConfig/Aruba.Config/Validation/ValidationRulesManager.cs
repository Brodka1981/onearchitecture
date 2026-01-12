using Aruba.Config.Entities;
using System;
using System.Collections.Generic;
using System.Data.Common;

namespace Aruba.Config.Validation
{
    public class ValidationRulesManager
    {
        const string FetchReferencePropertyValidationRulesQuery = @"
            SELECT 
                ValidationRuleID,
                EntityName, 
                PropertyName, 
                CompanyID, 
                ProductFamilyID,
                ProductId,
                IsMandatory,
                ValidationRegex,
                ErrorCodeID,
                MinValue,
                MaxValue,
                ReferencePropertyValidationRuleID,
                CustomValidationKey,
                IsReadonly
            FROM 
                ValidationRules t1
            WHERE
                EXISTS (SELECT * FROM ValidationRules t2 WHERE t2.ReferencePropertyValidationRuleID = t1.ValidationRuleID)
        ";

        const string FetchValidationRulesQuery = @"
            SELECT 
                ValidationRuleID,
                EntityName, 
                PropertyName, 
                CompanyID, 
                ProductFamilyID,
                ProductId,
                IsMandatory,
                ValidationRegex,
                ErrorCodeID,
                MinValue,
                MaxValue,
                ReferencePropertyValidationRuleID,
                CustomValidationKey,
                IsReadonly
            FROM 
                ValidationRules t1
            WHERE
                NOT EXISTS (SELECT * FROM ValidationRules t2 WHERE t2.ReferencePropertyValidationRuleID = t1.ValidationRuleID)
                AND EntityName <> '*'
        ";

        readonly Dictionary<int, ValidationRule> referencePropertyValidationRulesTemp = new Dictionary<int, ValidationRule>();
        readonly DbDataFetchHelper dbDataFetchHelper;

        public ValidationRulesManager(string dbConnectionString, string dbProviderName = "System.Data.SqlClient")
        {
            if (String.IsNullOrEmpty(dbConnectionString))
            {
                throw new ArgumentNullException("dbConnectionString");
            }
            if (String.IsNullOrEmpty(dbProviderName))
            {
                throw new ArgumentNullException("dbProviderName");
            }
            this.dbDataFetchHelper = new DbDataFetchHelper(dbConnectionString, dbProviderName);
        }

        public ValidationRulesCollection Rules { get; private set; }

        public void Load()
        {
            var rules = new List<ValidationRule>();
            try
            {
                this.dbDataFetchHelper.FetchDataWithIndex(FetchReferencePropertyValidationRulesQuery, this.referencePropertyValidationRulesTemp,
                    this.CreateValidationRule, rule => rule.ID);
                foreach (var referenceRule in this.referencePropertyValidationRulesTemp.Values)
                {
                    this.ResolveReferencePropertyValidationRule(referenceRule);
                }

                this.dbDataFetchHelper.FetchData(FetchValidationRulesQuery, rules, this.CreateValidationRule);
                foreach (var validationRule in rules)
                {
                    this.ResolveReferencePropertyValidationRule(validationRule);
                    if (this.CheckReferenceRuleCircuralReferences(validationRule))
                    {
                        throw new InvalidOperationException(String.Format("Circural reference found for rule ID={0}.", validationRule.ID));
                    }
                }

                this.referencePropertyValidationRulesTemp.Clear();
            }
            catch (Exception e)
            {
                throw new InvalidOperationException("Unable to retrieve validation rules from database. Check InnerException for more details.", e);
            }
            this.Rules = new ValidationRulesCollection(rules);
        }

        void ResolveReferencePropertyValidationRule(ValidationRule rule)
        {
            var ruleID = rule.ID;
            var referenceRuleID = rule.ReferencePropertyValidationRuleID;
            if (referenceRuleID.HasValue)
            {
                if (referenceRuleID == ruleID)
                {
                    throw new InvalidOperationException(String.Format("Circual referencing rule found with ID={0}.", ruleID));
                }
                ValidationRule referenceRule = null;
                if (!this.referencePropertyValidationRulesTemp.TryGetValue(referenceRuleID.Value, out referenceRule) || referenceRule.EntityName != "*")
                {
                    throw new InvalidOperationException(String.Format("Invalid referenced validation rule with ID={0}.", referenceRuleID));
                }
                rule.ReferencePropertyValidationRule = referenceRule;
            }
        }

        bool CheckReferenceRuleCircuralReferences(ValidationRule rule)
        {
            var referenceRuleIDs = new List<int>();
            var referenceRule = rule.ReferencePropertyValidationRule;
            while (referenceRule != null)
            {
                var referenceRuleID = referenceRule.ID;
                if (referenceRuleIDs.Contains(referenceRuleID))
                {
                    return true;
                }
                referenceRuleIDs.Add(referenceRuleID);
                referenceRule = referenceRule.ReferencePropertyValidationRule;
            }
            return false;
        }

        ValidationRule CreateValidationRule(DbDataReader reader)
        {
            var rule = new ValidationRule(
                (int)reader["ValidationRuleID"],
                (string)reader["EntityName"],
                (string)reader["PropertyName"],
                reader["CompanyID"] != DBNull.Value ? (int?)reader["CompanyID"] : null,
                reader["ProductFamilyID"] != DBNull.Value ? (int?)reader["ProductFamilyID"] : null,
                reader["ProductID"] != DBNull.Value ? (int?)reader["ProductID"] : null,
                (bool)reader["IsMandatory"],
                reader["ValidationRegex"] != DBNull.Value ? (string)reader["ValidationRegex"] : null,
                (int)reader["ErrorCodeID"],
                reader["MinValue"] != DBNull.Value ? (decimal?)reader["MinValue"] : null,
                reader["MaxValue"] != DBNull.Value ? (decimal?)reader["MaxValue"] : null,
                null,
                reader["CustomValidationKey"] != DBNull.Value ? (string)reader["CustomValidationKey"] : null,
                (bool)reader["IsReadonly"]
            );
            rule.ReferencePropertyValidationRuleID = reader["ReferencePropertyValidationRuleID"] != DBNull.Value ? (int?)reader["ReferencePropertyValidationRuleID"] : null;
            return rule;
        }
    }
}