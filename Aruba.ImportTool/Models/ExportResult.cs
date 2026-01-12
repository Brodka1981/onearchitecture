using System.Collections.Generic;

namespace Aruba.ImportTool.Models
{
    public class ExportResult
    {
        public List<ImportProductCategory> ProductCategories { get; set; }
        public List<ImportMainProduct> MainProducts { get; set; }
        public List<ImportNonValueProduct> NonValueProducts { get; set; }
        public List<ImportAddonProduct> AddonProducts { get; set; }
        public List<ImportBaseConfiguration> BaseConfigurations { get; set; }
        public List<MappedBaseConfiguration> MappedBaseConfigurations { get; set; }
        public List<ImportCatalogRule> CatalogRules { get; set; }
        public List<ImportProductFeature> ProductFeatures { get; set; }
        public List<ImportBundleMapping> BundleMappings { get; set; }
        public List<ImportBundleMapping> BasicBundleMappings { get; set; }
        public List<ImportFirewallMapping> FirewallMappings { get; set; }
        public List<ImportCustomPriceModifier> CustomPriceModifiers { get; set; }
    }
}