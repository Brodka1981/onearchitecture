using System;
namespace Aruba.Business.ReadModel
{
    public class PriceListInfo
    {
        public string PriceListCode { get; set; }
        public string Name { get; set; }
        public string ProductCategoryCode { get; set; }

        //public int CurrencyID { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencyEnglishName { get; set; }

        public string BrandCode { get; set; }
        public string BrandName { get; set; }

        public string CompanyCode { get; set; }

        public DateTime ValidityBeginUtc { get; set; }

        public DateTime? CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }

        public DateTime? ModifyOnUtc { get; set; }
        public string ModifiedBy { get; set; }
    }
}
