using System;

namespace Aruba.Config.Entities
{
    public class ValidationRule
    {
        public int ID { get; internal set; }
        public string EntityName { get; internal set; }
        public string PropertyName { get; internal set; }
        public int? CompanyID { get; internal set; }
        public int? ProductFamilyID { get; internal set; }
        public int? ProductID { get; internal set; }
        public bool IsMandatory { get; internal set; }
        public string ValidationRegex { get; internal set; }
        public int ErrorCodeID { get; internal set; }
        public decimal? MinValue { get; internal set; }
        public decimal? MaxValue { get; internal set; }
        public ValidationRule ReferencePropertyValidationRule { get; internal set; }
        public string CustomValidationKey { get; set; }
        internal int? ReferencePropertyValidationRuleID { get; set; }
        public bool IsReadonly { get; set; }

        public ValidationRule(int id, string entityName, string propertyName, int? companyID, int? productFamilyID, int? productID, bool isMandatory, string validationRegex, int errorCodeID, decimal? minValue, decimal? maxValue, ValidationRule referencePropertyValidationRule, string customValidationKey, bool isRadonly)
        { 
            ID = id;
            EntityName = entityName;
            PropertyName = propertyName;
            CompanyID = companyID;
            ProductFamilyID = productFamilyID;
            ProductID = productFamilyID;
            IsMandatory = isMandatory;
            ValidationRegex = validationRegex;
            ErrorCodeID = errorCodeID;
            MinValue = minValue;
            MaxValue = maxValue;
            ReferencePropertyValidationRule = referencePropertyValidationRule;
            CustomValidationKey = customValidationKey;
            IsReadonly = isRadonly;
        }

        internal ValidationRule() { }

        public override string ToString()
        {
            return string.Format("{0}.{1}", EntityName, PropertyName);
        }
    }
}