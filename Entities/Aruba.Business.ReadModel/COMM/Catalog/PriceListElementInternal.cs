using System;

namespace Aruba.Business.ReadModel
{
    public class PriceListElementInternal
    {
        public int PriceListElementID { get; set; }
        public string PriceListCode { get; set; }
        public string PriceListCodeCI { get { return PriceListCode.ToUpperInvariantSmart(); } }
        public decimal Price { get; set; }
        public int? MaxDurationPeriods { get; set; }
        public int DurationPeriods { get; set; }
        public int PeriodTypeID { get; set; }
        public int PricingTypeID { get; set; }
        public int ProductID { get; set; }
        public int StatusID { get; set; }
        public int PriceListID { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifyOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifierCallback { get; set; }
        public DateTime? ValidityBeginUtc { get; set; }
        public DateTime? ValidityEndUtc { get; set; }
    }
}