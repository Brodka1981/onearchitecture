using System;

namespace Aruba.Business.ReadModel
{
    public class ProductPricing
    {
        public string PriceListCode { get; set; }
        public int PriceListElementID { get; set; }
        public decimal Price { get; set; }
        public int? MaxDurationPeriods { get; set; }
        public int DurationPeriods { get; set; }
        public int PeriodTypeID { get; set; }
        //public string PeriodTypeDescription { get; set; }
        public int PricingTypeID { get; set; }
        //public string PricingTypeDescrption { get; set; }
        public int StatusID { get; set; }

        public DateTime? ValidityBeginUtc { get; set; }
        public DateTime? ValidityEndUtc { get; set; }
    }
}
