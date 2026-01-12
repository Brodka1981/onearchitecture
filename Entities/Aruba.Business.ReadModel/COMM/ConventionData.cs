using System;

namespace Aruba.Business.ReadModel
{
    public class ConventionData
    {
        public int ConventionID { get; set; }
        public string ConventionCode { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> ActivatedOnUtc { get; set; }
        public Nullable<System.DateTime> ExpiresOnUtc { get; set; }
        public int PriceListID { get; set; }
        public string PriceListCode { get; set; }
        public int ProductCategoryID { get; set; }
        public string ProductCategoryCode { get; set; }
        public int ConventionTypeID { get; set; }
        public string ConventionTypeDescription { get; set; }
        public Nullable<int> ConventionPayerTypeID { get; set; }
    }
}
