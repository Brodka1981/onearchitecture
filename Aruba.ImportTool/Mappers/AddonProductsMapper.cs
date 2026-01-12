using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.ImportTool.Enums;
using Aruba.ImportTool.Models;

namespace Aruba.ImportTool.Mappers
{
    public class AddonProductsMapper
    {
        public List<ImportCatalogRule> Mapper(List<ImportAddonProduct> addonProducts, List<ImportProductFeature> productFeatures, List<ImportCatalogRule> catalogRules)
        {
            var result = new List<ImportCatalogRule>();

            var servers = addonProducts.First().ServerProducts.Select(server => server.Key);
            var categories = addonProducts.Where(addon => addon.CategoryCode != "BC" && addon.CategoryCode != "BF").Select(addon => addon.CategoryCode).Distinct();
            foreach (var server in servers)
            {
                foreach (var category in categories)
                {
                    var exist = addonProducts.Any(addon => addon.CategoryCode == category && addon.ServerProducts.Any(s => s.Key == server && ((s.Value.YesNo.HasValue && !s.Value.YesNo.Value) || s.Value.Price.HasValue)));
                    if (exist)
                    {
                        int tempVal;
                        int? minQuantity = null, maxQuantity = null;
                        if (category.ToUpperInvariant() == "HDD")
                        {
                            var featureMinDisk = productFeatures.FirstOrDefault(feature => feature.ProductCode == server && feature.ProductFeatureCode == "MIN_DISK");
                            var featureMaxDisk = productFeatures.FirstOrDefault(feature => feature.ProductCode == server && feature.ProductFeatureCode == "MAX_DISK");

                            if (featureMinDisk != null && Int32.TryParse(featureMinDisk.Value, out tempVal))
                                minQuantity = tempVal;

                            if (featureMaxDisk != null && Int32.TryParse(featureMaxDisk.Value, out tempVal))
                                maxQuantity = tempVal;
                        }

                        if (!catalogRules.Any(rule => rule.ProductCategoryACode == category && rule.ProductBCode == server))
                        {
                            result.Add(new ImportCatalogRule
                            {
                                ProductCategoryACode = category,
                                ProductBCode = server,
                                CatalogRuleType = CatalogRuleType.Incompatible,
                                MinQuantity = minQuantity,
                                MaxQuantity = maxQuantity
                            });
                        }
                    }
                }
            }

            return result;
        }
    }
}