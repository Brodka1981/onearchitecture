namespace Aruba.Business.ReadModel
{
    public class CatalogRule
    {
        public int CatalogRuleID { get; set; }
        public int? ProductAID { get; set; }
        public int? ProductBID { get; set; }
        public int? CatalogRuleTypeID { get; set; }
        public string BrandCode { get; set; }
        public int? ProductCategoryAID { get; set; }
        public int? ProductCategoryBID { get; set; }
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }
        public string ApplicabilityVerifier { get; set; }
    }
}