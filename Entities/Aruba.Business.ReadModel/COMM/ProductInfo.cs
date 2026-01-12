namespace Aruba.Business.ReadModel
{
    public class ProductBase
    {
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public int ProductID { get; set; }
        public string ProductCategoryCode { get; set; }
        public string ProductCategoryName { get; set; }
    }

    public class ProductInfo : ProductBase
    {
        public int CompanyID { get; set; }
        public int? VatRateID { get; set; }
        public decimal? Rate { get; set; }        
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }
    }
}
