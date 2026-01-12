using System;

namespace Aruba.Business.ReadModel.COMM
{
    public class ConventionProductPrice
    {
        public string ConventionCode { get; set; }
        public int ConventionID { get; set; }
        public int PriceListElementID { get; set; }
        public decimal Price { get; set; }
        public Nullable<int> MaxDurationPeriods { get; set; }
        public int DurationPeriods { get; set; }
        public int PeriodTypeID { get; set; }
        public int PricingTypeID { get; set; }
        public int ProductID { get; set; }
        public string ProductCode { get; set; }
        public int StatusID { get; set; }
        public int PriceListID { get; set; }
        public string ModifierCallback { get; set; }
        public Nullable<System.DateTime> ValidityBeginUtc { get; set; }
        public Nullable<System.DateTime> ValidityEndUtc { get; set; }
    }
}
