namespace Aruba.Business.ReadModel
{
    public class PriceModifierRuleInfo
    {
        public int PriceModifierRuleID { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public string CustomModifier { get; set; }
        public string ParentProductCode { get; set; }
        public string ParentProductName { get; set; }
        public string ParentCategoryCode { get; set; }
        public string ParentCategoryName { get; set; }
        public string ProvisioningParameterName { get; set; }
        public string ProvisioningParameterValueExpression { get; set; }
        public int? PricingTypeID { get; set; }
        public string PricingType { get; set; }
        public decimal Price { get; set; }
    }
}