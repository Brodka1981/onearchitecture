using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CatalogProduct : CatalogProductInfo
    {
        public List<ProductPricing> ProductPricings { get; set; }
        public List<ProvisioningType> ProvisioningTypes { get; set; }

        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }
        public List<CatalogAdditionalProduct> Addons { get; set; }
    }
}
