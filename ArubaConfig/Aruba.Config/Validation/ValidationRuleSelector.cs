using System;

namespace Aruba.Config.Validation
{
    public class ValidationRuleSelector
    {
        public static readonly ValidationRuleSelector Empty = new ValidationRuleSelector(null, null, null);

        public ValidationRuleSelector(int? companyID = null, int? productFamilyID = null, int? productID = null)
        {
            this.CompanyID = companyID;
            this.ProductFamilyID = productFamilyID;
            this.ProductID = productID;
        }

        public int? CompanyID { get; set; }
        public int? ProductFamilyID { get; set; }
        public int? ProductID { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException("obj");
            }
            var rule = obj as ValidationRuleSelector;
            if (rule == null)
            {
                return false;
            }
            return this.CompanyID == rule.CompanyID
                && this.ProductID == rule.ProductID
                && this.ProductFamilyID == rule.ProductFamilyID;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                int multiplier = 31;
                hash = hash * multiplier + this.CompanyID.HasValue.GetHashCode();
                hash = hash * multiplier + this.CompanyID.GetHashCode();
                hash = hash * multiplier + this.ProductID.HasValue.GetHashCode();
                hash = hash * multiplier + this.ProductID.GetHashCode();
                hash = hash * multiplier + this.ProductFamilyID.HasValue.GetHashCode();
                hash = hash * multiplier + this.ProductFamilyID.GetHashCode();
                return hash;
            }
        }

        public ValidationRuleSelector CreateMoreGenericSelector()
        {
            var newSelector = new ValidationRuleSelector(this.CompanyID, this.ProductFamilyID, this.ProductID);
            if (newSelector.ProductID != null)
            {
                newSelector.ProductID = null;
                return newSelector;
            }
            if (newSelector.ProductFamilyID != null)
            {
                newSelector.ProductFamilyID = null;
                return newSelector;
            }
            if (newSelector.CompanyID != null)
            {
                newSelector.CompanyID = null;
                return newSelector;
            }
            return null;
        }
    }
}