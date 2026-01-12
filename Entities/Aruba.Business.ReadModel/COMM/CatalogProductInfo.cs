namespace Aruba.Business.ReadModel
{
    public class CatalogProductInfo
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductDisplayName { get; set; }
        public string CategoryCode { get; set; }
        public VatRate VatRate { get; set; }
    }
}
