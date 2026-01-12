using System;

namespace Aruba.Business.ReadModel
{
    public class CatalogRuleInternal
    {
        public CatalogRuleInternal() { }
        
        public CatalogRuleInternal(CatalogRuleInternal source)
        {
            CatalogRuleID = source.CatalogRuleID;
            ProductAID = source.ProductAID;
            ProductBID = source.ProductBID;
            CatalogRuleTypeID = source.CatalogRuleTypeID;
            BrandCode = source.BrandCode;
            ProductCategoryAID = source.ProductCategoryAID;
            ProductCategoryBID = source.ProductCategoryBID;
            MinQuantity = source.MinQuantity;
            MaxQuantity = source.MaxQuantity;
            ApplicabilityVerifier = source.ApplicabilityVerifier;
            Locked = source.Locked;
        }

        public int CatalogRuleID { get; set; }
        public int? ProductAID { get; set; }
        public int? ProductBID { get; set; }
        public int CatalogRuleTypeID { get; set; }
        public string BrandCode { get; set; }
        public string BrandCodeCI { get { return BrandCode.ToUpperInvariantSmart(); } }
        public int? ProductCategoryAID { get; set; }
        public int? ProductCategoryBID { get; set; }
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }
        public string ApplicabilityVerifier { get; set; }
        public bool Locked { get; set; }

        public ProductInternal ProductA { get; set; }
        public ProductInternal ProductB { get; set; }

        public ProductCategoryInternal ProductCategoryA { get; set; }
        public ProductCategoryInternal ProductCategoryB { get; set; }
    }
}