using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class BaseCatalogProduct : CatalogProductInfo
    {
        public List<ProductPricing> ProductPricings { get; set; }
        public List<ProvisioningType> ProvisioningTypes { get; set; }

        public List<ProductFeature> ProductFeatures { get; set; }
        public List<ProductVariant> ProductVariants { get; set; }
    }
}
