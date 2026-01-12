using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.ImportTool.Enums;
using Aruba.ImportTool.Models;

namespace Aruba.ImportTool.Mappers
{
    public class BaseConfigurationMapper
    {
        public List<MappedBaseConfiguration> GetBaseConfiguration(List<ImportBaseConfiguration> baseConfigurations)
        {
            List<MappedBaseConfiguration> result = new List<MappedBaseConfiguration>();

            foreach (var item in baseConfigurations)
            {
                if (!result.Exists(x => x.MainProductCode == item.MainProductCode))
                {
                    MappedBaseConfiguration baseconfig = new MappedBaseConfiguration();
                    baseconfig.MainProductCode = item.MainProductCode;
                    baseconfig.BaseConfigurationName = item.BaseConfigurationName;
                    baseconfig.BaseConfigurationCategoryCode = item.BaseConfigurationCategoryCode;
                    baseconfig.BaseConfigurationProducts = new List<MappedBaseConfigurationProduct>();

                    result.Add(baseconfig);
                }

                MappedBaseConfigurationProduct congigprod = new MappedBaseConfigurationProduct();
                congigprod.MainProductCode = item.MainProductCode;
                congigprod.ProductCode = item.ProductCode;
                congigprod.Quantity = item.Quantity;
                
                if (item.Mandatory)
                {
                    ImportCatalogRule catrule = new ImportCatalogRule();
                    catrule.ProductACode = item.MainProductCode;
                    catrule.ProductBCode = item.ProductCode;
                    catrule.CatalogRuleType = CatalogRuleType.Addon;
                    catrule.MinQuantity = 1;
                    catrule.MaxQuantity = 1;

                    congigprod.CatalogRule = catrule;
                }

                var mainProductBaseConfig = result.Where(x => x.MainProductCode == item.MainProductCode).FirstOrDefault();
                if (mainProductBaseConfig != null)
                {
                    mainProductBaseConfig.BaseConfigurationProducts.Add(congigprod);
                }
            }

            return result;
        }
    }
}