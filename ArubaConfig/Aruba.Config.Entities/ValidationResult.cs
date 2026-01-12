using System;

namespace Aruba.Config.Entities
{
    public class ValidationResult
    {
        public ValidationResult(string entityName, string propertyName, int validationRuleID, int errorCodeID)
        {
            if (String.IsNullOrEmpty(entityName))
            {
                throw new ArgumentNullException("entityName");
            }
            if (String.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentNullException("propertyName");
            }
            this.EntityName = entityName;
            this.PropertyName = propertyName;
            this.ValidationRuleID = validationRuleID;
            this.ErrorCodeID = errorCodeID;
        }

        public ValidationResult()
        { }

        public ValidationResult(ValidationRule rule)
        {
            if (rule == null)
            {
                throw new ArgumentNullException("rule");
            }
            this.EntityName = rule.EntityName;
            this.PropertyName = rule.PropertyName;
            this.ValidationRuleID = rule.ID;
            this.ErrorCodeID = rule.ErrorCodeID;
        }

        public ValidationResult(ValidationRule rule, Exception ex)
        {
            if (rule == null)
            {
                throw new ArgumentNullException("rule");
            }
            this.EntityName = rule.EntityName;
            this.PropertyName = rule.PropertyName;
            this.ValidationRuleID = rule.ID;
            this.ErrorCodeID = rule.ErrorCodeID;

            HasInternalExceptionError = true;
            InternalExceptionError = ex;
        }

        public string EntityName { get; set; }
        public string PropertyName { get; set; }
        public int ValidationRuleID { get; set; }
        public int ErrorCodeID { get; set; }

        public bool HasInternalExceptionError { get; set; }
        public Exception InternalExceptionError { get; set; }

        public override string ToString()
        {
            return string.Format("{0}.{1}: {2} {3}", EntityName, PropertyName, ErrorCodeID, HasInternalExceptionError ? "- (HasInternalExceptionError)" : "");
        }
    }
}