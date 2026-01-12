using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProductInternal
    {
        private List<ProductFeatureInternal> productFeatures = new List<ProductFeatureInternal>();
        private List<ProductVariantInternal> productVariants = new List<ProductVariantInternal>();

        public ProductInternal() { }

        public ProductInternal(ProductInternal source)
        {
            ProductID = source.ProductID;
            ProductCode = source.ProductCode;
            ProductName = source.ProductName;
            CompanyCode = source.CompanyCode;
            VatRateID = source.VatRateID;
            VatRate = source.VatRate;
            ProductCategoryID = source.ProductCategoryID;
            DisplayName = source.DisplayName;
            ProductCategory = source.ProductCategory;
            MinQuantity = source.MinQuantity;
            MaxQuantity = source.MaxQuantity;
            productFeatures = source.ProductFeatures;
            productVariants = source.ProductVariants;
        }

        public int ProductID { get; set; }
        public string ProductCode { get; set; }
        public string ProductCodeCI { get { return ProductCode.ToUpperInvariantSmart(); } }
        public string ProductName { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyCodeCI { get { return CompanyCode.ToUpperInvariantSmart(); } }
        public int VatRateID { get; set; }
        public decimal VatRate { get; set; }
        public int ProductCategoryID { get; set; }
        public string DisplayName { get; set; }
        public ProductCategoryInternal ProductCategory { get; set; }
        public Dictionary<string, int?> OrderIndexByBrandCode { get; set; }
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }

        public List<ProductFeatureInternal> ProductFeatures
        {
            get { return productFeatures; }
        }

        public List<ProductVariantInternal> ProductVariants
        {
            get { return productVariants; }
        }
    }
}