using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class Catalog
    {
        public ProductCategory Category { get; set; }
        public List<BaseCatalogProduct> Products { get; set; }
        public List<CatalogRuleInfo> CatalogRules { get; set; }
        public List<PriceModifierRule> PriceModifierRules { get; set; }
        public List<BaseConfiguration> BaseConfigurations { get; set; }
        public List<Discount> ActiveDiscounts { get; set; }
        public PriceListInfo PriceList { get; set; }
        // TODO: remove when FE does not need anymore
        public List<CatalogProduct> CatalogProducts { get; set; }
        public CacheManager CacheManagerInfo { get; set; }
    }
}
