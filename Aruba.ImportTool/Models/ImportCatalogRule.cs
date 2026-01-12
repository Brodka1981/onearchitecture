using System;
using Aruba.ImportTool.Enums;

namespace Aruba.ImportTool.Models
{
    public class ImportCatalogRule
    {
        public int? ProductAID { get; set; }
        public string ProductACode { get; set;}
        public int? ProductBID { get; set; }
        public string ProductBCode { get; set;}
        public int? ProductCategoryAID { get; set; }
        public string ProductCategoryACode { get; set; }
        public int? ProductCategoryBID { get; set; }
        public string ProductCategoryBCode { get; set; }
        public CatalogRuleType? CatalogRuleType { get; set; }
        public int? BrandID { get; set; }
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }
        public string ApplicabilityVerifier { get; set; }
        public bool Locked { get; set; }

        public override string ToString()
        {
            return String.Format("ProductACode: {0}, ProductBCode: {1}, ProductCategoryACode: {2}, ProductCategoryBCode: {3}, CatalogRuleType: {4}",
                ProductACode, ProductBCode, ProductCategoryACode, ProductCategoryBCode, CatalogRuleType);
        }
    }
}