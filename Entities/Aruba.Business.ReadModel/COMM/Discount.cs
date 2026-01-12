using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class Discount
    {
        public string DiscountCode { get; set; }
        public string BrandCode { get; set; }
        public string PriceListCode { get; set; }
        public string ProductCode { get; set; }
        public string CategoryCode { get; set; }
        public int? PricingTypeID { get; set; }
        public string ProvisioningParameterName { get; set; }
        public string ProvisioningParameterValueExpression { get; set; }
        public string Context { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? DiscountRate { get; set; }
        public int? FromQuantity { get; set; }
        public int? ToQuantity { get; set; }
        public int? FromDuration { get; set; }
        public int? ToDuration { get; set; }
        public DiscountBehaviourType BehaviourType { get; set; }
        public string ProductCodeDiscount { get; set; }
        public int? ApplyDuration { get; set; }
        public int? ApplyQuantity { get; set; }
        public int? OrderIndex { get; set; }
        public DateTime ValidityBeginUtc { get; set; }
        public DateTime? ValidityEndUtc { get; set; }
        public bool ApplyToOrder { get; set; }
        public int? AddDuration { get; set; }
        public int? RecurringApplicabilityDuration { get; set; }
    }
}