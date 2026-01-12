using System;
namespace Aruba.Business.DTO
{
    public class PriceModifierRule
    {
        public int PriceModifierRuleID { get; set; }
        public string BrandCode { get; set; }
        public string CustomerCode { get; set; }
        public string PriceListCode { get; set; }
        public string ProductCode { get; set; }
        public string CategoryCode { get; set; }
        public string ParentProductCode { get; set; }
        public string ParentCategoryCode { get; set; }
        public string ProvisioningParameterName { get; set; }
        public string ProvisioningParameterValueExpression { get; set; }
        public int? PricingTypeID { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountRate { get; set; }
    }
}
