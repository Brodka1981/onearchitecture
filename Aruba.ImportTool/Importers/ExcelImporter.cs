using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Aruba.ImportTool.Enums;
using Aruba.ImportTool.Importers.Excel;
using Aruba.ImportTool.Importers.Excel.Consts;
using Aruba.ImportTool.Importers.Excel.Enums;
using Aruba.ImportTool.Interfaces;
using Aruba.ImportTool.Models;
using Aruba.ImportTool.Models.Helpers;
using Excel;

namespace Aruba.ImportTool.Importers
{
    public class ExcelImporter : IImporter
    {
        private FileStream stream;
        private DataSet result;

        public Dictionary<string, object> Params { get; set; }

        public ExportResult Execute()
        {
            var inputPath = Params.Single(p => p.Key == "InputPath").Value.ToString();
            stream = File.Open(inputPath, FileMode.Open, FileAccess.Read);
            IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            excelReader.IsFirstRowAsColumnNames = true;
            result = excelReader.AsDataSet();

            return new ExportResult()
            {
                MainProducts = ImportMainProducts(),
                NonValueProducts = ImportNonValueProducts(),
                BaseConfigurations = ImportBaseConfigurations(),
                AddonProducts = ImportAddonProducts("AddOn")
                    .Concat(ImportAddonProducts("AddOn2")).ToList(),
                CatalogRules = ImportCatalogRules(),
                ProductCategories = ImportProductCategories(),
                ProductFeatures = ImportProductFeatures(),
                BundleMappings = ImportBundleMappings("BundleMappings"),
                BasicBundleMappings = ImportBundleMappings("BasicBundleMappings"),
                FirewallMappings = ImportFirewallMappings(),
                CustomPriceModifiers = ImportCustomPriceModifiers()
            };
        }

        private List<ImportMainProduct> ImportMainProducts()
        {
            var tabProdottiPrincipali = result.Tables["ProdottiPrincipali"];

            if (tabProdottiPrincipali == null)
            {
                throw new SheetNotExistException("ProdottiPrincipali");
            }

            var mainProducts = new List<ImportMainProduct>();
            for (int i = 0; i < tabProdottiPrincipali.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrWhiteSpace(tabProdottiPrincipali.Rows[i][(int)MainProduct.CategoryCode].ToString()))
                        break;

                    mainProducts.Add(new ImportMainProduct()
                    {
                        ProductCategoryCode = tabProdottiPrincipali.Rows[i][(int)MainProduct.CategoryCode].ToString(),
                        ProductCode = tabProdottiPrincipali.Rows[i][(int)MainProduct.ProductCode].ToString(),
                        Name = tabProdottiPrincipali.Rows[i][(int)MainProduct.ProductName].ToString(),
                        Price = Decimal.Parse(tabProdottiPrincipali.Rows[i][(int)MainProduct.Prezzo].ToString()),
                        OldArticleId = Int32.Parse(tabProdottiPrincipali.Rows[i][(int)MainProduct.OldArticleId].ToString()),
                        OldArticleIdManaged = Int32.Parse(tabProdottiPrincipali.Rows[i][(int)MainProduct.OldArticleIdManaged].ToString()),
                        OldArticleIdWebMatrix = Int32.Parse(tabProdottiPrincipali.Rows[i][(int)MainProduct.OldArticleIdWebMatrix].ToString())
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException("ProdottiPrincipali", i + 1);
                }
            }

            return mainProducts;
        }

        private List<ImportNonValueProduct> ImportNonValueProducts()
        {
            var tabCaratterisitcheProdotti = result.Tables["CaratterisitcheProdotti"];

            if (tabCaratterisitcheProdotti == null)
            {
                throw new SheetNotExistException("CaratterisitcheProdotti");
            }

            var nonvalueProducts = new List<ImportNonValueProduct>();
            for (int i = 0; i < tabCaratterisitcheProdotti.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrEmpty(tabCaratterisitcheProdotti.Rows[i][(int)NonValueProduct.CategoryCode].ToString()))
                        break;

                    nonvalueProducts.Add(new ImportNonValueProduct()
                    {
                        CategoryCode = tabCaratterisitcheProdotti.Rows[i][(int)NonValueProduct.CategoryCode].ToString(),
                        ProductCode = tabCaratterisitcheProdotti.Rows[i][(int)NonValueProduct.ProductCode].ToString(),
                        Description = tabCaratterisitcheProdotti.Rows[i][(int)NonValueProduct.Descrizione].ToString(),
                        Price = Decimal.Parse(tabCaratterisitcheProdotti.Rows[i][(int)NonValueProduct.Prezzo].ToString())
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException("CaratterisitcheProdotti", i + 1);
                }
            }

            return nonvalueProducts;
        }

        private List<ImportBaseConfiguration> ImportBaseConfigurations()
        {
            var tabConfigurazioniProdotti = result.Tables["ConfigurazioniProdotti"];

            if (tabConfigurazioniProdotti == null)
            {
                throw new SheetNotExistException("ConfigurazioniProdotti");
            }

            var baseConfigurations = new List<ImportBaseConfiguration>();
            for (int i = 0; i < tabConfigurazioniProdotti.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrEmpty(tabConfigurazioniProdotti.Rows[i][(int)BaseConfiguration.MainProductCode].ToString()))
                        continue;

                    baseConfigurations.Add(new ImportBaseConfiguration()
                    {
                        MainProductCode = tabConfigurazioniProdotti.Rows[i][(int)BaseConfiguration.MainProductCode].ToString(),
                        ProductCode = tabConfigurazioniProdotti.Rows[i][(int)BaseConfiguration.ProductCode].ToString(),
                        Quantity = Int32.Parse(tabConfigurazioniProdotti.Rows[i][(int)BaseConfiguration.Qta].ToString()),
                        BaseConfigurationName = tabConfigurazioniProdotti.Rows[i][(int)BaseConfiguration.BaseConfigurationName].ToString(),
                        BaseConfigurationCategoryCode = tabConfigurazioniProdotti.Rows[i][(int)BaseConfiguration.BaseConfigurationCategoryCode].ToString(),
                        Mandatory = tabConfigurazioniProdotti.Rows[i][(int)BaseConfiguration.Mandatory].ToString() == "SI" ? true : false
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException("ConfigurazioniProdotti", i + 1);
                }
            }

            return baseConfigurations;
        }

        private List<ImportAddonProduct> ImportAddonProducts(string sheetName)
        {
            var tabAddOn = result.Tables[sheetName];
            
            if (tabAddOn == null)
            {
                throw new SheetNotExistException(sheetName);
            }

            var addonProducts = new List<ImportAddonProduct>();
            for (int i = 0; i < tabAddOn.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrWhiteSpace(tabAddOn.Rows[i][(int)AddonProduct.CategoryCode].ToString()))
                        continue;
                    if (String.IsNullOrWhiteSpace(tabAddOn.Rows[i][(int)AddonProduct.ProductCode].ToString()))
                        continue;
                    if (String.IsNullOrWhiteSpace(tabAddOn.Rows[i][(int)AddonProduct.Prezzo].ToString())
                        && String.IsNullOrWhiteSpace(tabAddOn.Rows[i][(int)AddonProduct.PrezzoUT].ToString())
                        && String.IsNullOrWhiteSpace(tabAddOn.Rows[i][(int)AddonProduct.RenewPrezzo].ToString()))
                        continue;

                    var servers = new Dictionary<string, AddonCustomColumn>();
                    for (int j = 7; j < tabAddOn.Columns.Count; j++)
                    {
                        if (String.IsNullOrWhiteSpace(tabAddOn.Columns[j].ColumnName))
                            break;
                        if (String.IsNullOrWhiteSpace(tabAddOn.Rows[i][j].ToString()))
                            break;

                        bool? yesno = null;
                        decimal? price = null;
                        var value = tabAddOn.Rows[i][j].ToString();
                        if (value.ToUpperInvariant().Contains("SI"))
                            yesno = true;
                        else if (value.ToUpperInvariant().Contains("NO"))
                            yesno = false;
                        else
                            price = Decimal.Parse(value);
                    
                        servers.Add(tabAddOn.Columns[j].ColumnName, new AddonCustomColumn() { YesNo = yesno, Price = price });
                    }

                    decimal prezzo = 0, onetimeprezzo = 0, renewprezzo = 0;
                    int oldArticleId = 0;
                    var isPrezzo = Decimal.TryParse(tabAddOn.Rows[i][(int)AddonProduct.Prezzo].ToString(), out prezzo);
                    var isPrezzoUT = Decimal.TryParse(tabAddOn.Rows[i][(int)AddonProduct.PrezzoUT].ToString(), out onetimeprezzo);
                    var isRenewPrezzo = Decimal.TryParse(tabAddOn.Rows[i][(int)AddonProduct.RenewPrezzo].ToString(), out renewprezzo);
                    var hasOldArticleId = Int32.TryParse(tabAddOn.Rows[i][(int)AddonProduct.OldArticleId].ToString(), out oldArticleId);
                    addonProducts.Add(new ImportAddonProduct()
                    {
                        CategoryCode = tabAddOn.Rows[i][(int)AddonProduct.CategoryCode].ToString(),
                        ProductCode = tabAddOn.Rows[i][(int)AddonProduct.ProductCode].ToString(),
                        Description = tabAddOn.Rows[i][(int)AddonProduct.Description].ToString(),
                        Price = isPrezzo ? (decimal?)prezzo : null,
                        OneTimePrice = isPrezzoUT ? (decimal?)onetimeprezzo : null,
                        RenewPrice = isRenewPrezzo ? (decimal?)renewprezzo : null,
                        OldArticleId = hasOldArticleId ? (int?)oldArticleId : null,
                        ServerProducts = servers
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException(sheetName, i + 1);
                }
            }

            return addonProducts;
        }

        private List<ImportProductFeature> ImportProductFeatures()
        {
            var tabFeatures = result.Tables["Features"];

            if (tabFeatures == null)
            {
                throw new SheetNotExistException("Features");
            }

            var productFeatures = new List<ImportProductFeature>();
            for (int i = 0; i < tabFeatures.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrEmpty(tabFeatures.Rows[i][(int)ProductFeature.ProductCode].ToString()))
                        break;

                    productFeatures.Add(new ImportProductFeature()
                    {
                        ProductCode = tabFeatures.Rows[i][(int)ProductFeature.ProductCode].ToString(),
                        Name = tabFeatures.Rows[i][(int)ProductFeature.Name].ToString(),
                        ProductFeatureCode = tabFeatures.Rows[i][(int)ProductFeature.ProductFeatureCode].ToString(),
                        MeasureUnit = tabFeatures.Rows[i][(int)ProductFeature.UM].ToString(),
                        Value = tabFeatures.Rows[i][(int)ProductFeature.Value].ToString()
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException("Features", i + 1);
                }
            }

            return productFeatures;
        }

        private List<ImportProductCategory> ImportProductCategories()
        {
            var tabCategories = result.Tables["Categorie"];

            if (tabCategories == null)
            {
                throw new SheetNotExistException("Categorie");
            }

            var productCategories = new List<ImportProductCategory>();
            for (int i = 0; i < tabCategories.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrEmpty(tabCategories.Rows[i][(int)ProductCategory.CategoryCode].ToString()))
                        break;

                    productCategories.Add(new ImportProductCategory()
                    {
                        Name = tabCategories.Rows[i][(int)ProductCategory.Description].ToString(),
                        ParentCategoryCode = tabCategories.Rows[i][(int)ProductCategory.ParentCategoryCode].ToString(),
                        ProductCategoryCode = tabCategories.Rows[i][(int)ProductCategory.CategoryCode].ToString()
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException("Categorie", i + 1);
                }
            }

            return productCategories;
        }

        private List<ImportCatalogRule> ImportCatalogRules()
        {
            var tabCatalogRules = result.Tables["Regole"];;

            if (tabCatalogRules == null)
            {
                throw new SheetNotExistException("Regole");
            }

            var productCategories = new List<ImportCatalogRule>();
            for (int i = 0; i < tabCatalogRules.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrEmpty(tabCatalogRules.Rows[i][(int) CatalogRules.ProductCodeA].ToString())
                        && String.IsNullOrEmpty(tabCatalogRules.Rows[i][(int)CatalogRules.ProductCodeB].ToString())
                        && String.IsNullOrEmpty(tabCatalogRules.Rows[i][(int)CatalogRules.CategoryCodeA].ToString())
                        && String.IsNullOrEmpty(tabCatalogRules.Rows[i][(int)CatalogRules.CategoryCodeB].ToString()))
                        break;

                    int tempVal;
                    var minQuantity = int.TryParse(tabCatalogRules.Rows[i][(int) CatalogRules.Min].ToString(), out tempVal) ? (int?) tempVal : null;
                    var maxQuantity = int.TryParse(tabCatalogRules.Rows[i][(int) CatalogRules.Max].ToString(), out tempVal) ? (int?) tempVal : null;

                    productCategories.Add(new ImportCatalogRule()
                    {
                        ProductACode = tabCatalogRules.Rows[i][(int) CatalogRules.ProductCodeA].ToString(),
                        ProductBCode = tabCatalogRules.Rows[i][(int) CatalogRules.ProductCodeB].ToString(),
                        ProductCategoryBCode = tabCatalogRules.Rows[i][(int) CatalogRules.CategoryCodeB].ToString(),
                        ProductCategoryACode = tabCatalogRules.Rows[i][(int) CatalogRules.CategoryCodeA].ToString(),
                        CatalogRuleType = tabCatalogRules.Rows[i][(int)CatalogRules.Tipo].ToString() == CatalogRuleTypes.Addon 
                            ? CatalogRuleType.Addon 
                            : CatalogRuleType.Incompatible,
                        MinQuantity = minQuantity,
                        MaxQuantity = maxQuantity,
                        ApplicabilityVerifier = tabCatalogRules.Rows[i][(int)CatalogRules.ApplicabilityVerifier].ToString(),
                        Locked = tabCatalogRules.Rows[i][(int)CatalogRules.Locked].ToString() == "SI",
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException("Regole", i + 1);
                }
            }

            return productCategories;
        }

        private List<ImportBundleMapping> ImportBundleMappings(string sheetName)
        {
            var tabBundles = result.Tables[sheetName];

            if (tabBundles == null)
            {
                throw new SheetNotExistException(sheetName);
            }

            var bundleMappings = new List<ImportBundleMapping>();

            for (int i = 0; i < tabBundles.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrEmpty(tabBundles.Rows[i][(int)BundleMapping.ServerCode].ToString()))
                        break;
                    if (String.IsNullOrEmpty(tabBundles.Rows[i][(int)BundleMapping.BandwidthCode].ToString()))
                        break;

                    var products = new Dictionary<string, int>();
                    for (int j = 2; j < tabBundles.Columns.Count; j++)
                    {
                        if (String.IsNullOrWhiteSpace(tabBundles.Columns[j].ColumnName))
                            break;
                        if (String.IsNullOrWhiteSpace(tabBundles.Rows[i][j].ToString()))
                            continue;

                        products.Add(tabBundles.Columns[j].ColumnName, Int32.Parse(tabBundles.Rows[i][j].ToString()));
                    }

                    bundleMappings.Add(new ImportBundleMapping()
                    {
                        ServerCode = tabBundles.Rows[i][(int)BundleMapping.ServerCode].ToString(),
                        BandwidthCode = tabBundles.Rows[i][(int)BundleMapping.BandwidthCode].ToString(),
                        Products = products
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException(sheetName, i + 1);
                }
            }

            return bundleMappings;
        }

        private List<ImportFirewallMapping> ImportFirewallMappings()
        {
            var tabFirewall = result.Tables["FirewallMapping"];

            if (tabFirewall == null)
            {
                throw new SheetNotExistException("FirewallMapping");
            }

            var firewallMappings = new List<ImportFirewallMapping>();

            for (int i = 0; i < tabFirewall.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrEmpty(tabFirewall.Rows[i][(int)FirewallMapping.ServerCategoryCode].ToString()))
                        break;
                    if (String.IsNullOrEmpty(tabFirewall.Rows[i][(int)FirewallMapping.FirewallProductCode].ToString()))
                        break;

                    var products = new Dictionary<string, int>();
                    for (int j = 2; j < tabFirewall.Columns.Count; j++)
                    {
                        if (String.IsNullOrWhiteSpace(tabFirewall.Columns[j].ColumnName))
                            break;
                        if (String.IsNullOrWhiteSpace(tabFirewall.Rows[i][j].ToString()))
                            continue;

                        products.Add(tabFirewall.Columns[j].ColumnName, Int32.Parse(tabFirewall.Rows[i][j].ToString()));
                    }

                    firewallMappings.Add(new ImportFirewallMapping()
                    {
                        ServerCategoryCode = tabFirewall.Rows[i][(int)FirewallMapping.ServerCategoryCode].ToString(),
                        FirewallProductCode = tabFirewall.Rows[i][(int)FirewallMapping.FirewallProductCode].ToString(),
                        Products = products
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException("FirewallMapping", i + 1);
                }
            }

            return firewallMappings;
        }

        private List<ImportCustomPriceModifier> ImportCustomPriceModifiers()
        {
            var tabCustomPriceModifiers = result.Tables["CustomPriceModifiers"];

            if (tabCustomPriceModifiers == null)
            {
                throw new SheetNotExistException("CustomPriceModifiers");
            }

            var priceModifiers = new List<ImportCustomPriceModifier>();
            for (int i = 0; i < tabCustomPriceModifiers.Rows.Count; i++)
            {
                try
                {
                    if (String.IsNullOrWhiteSpace(tabCustomPriceModifiers.Rows[i][(int)CustomPriceModifier.ProductCode].ToString()))
                        break;
                    if (String.IsNullOrWhiteSpace(tabCustomPriceModifiers.Rows[i][(int)CustomPriceModifier.Modifier].ToString()))
                        continue;

                    priceModifiers.Add(new ImportCustomPriceModifier()
                    {
                        ProductCode = tabCustomPriceModifiers.Rows[i][(int)CustomPriceModifier.ProductCode].ToString(),
                        Modifier = tabCustomPriceModifiers.Rows[i][(int)CustomPriceModifier.Modifier].ToString()
                    });
                }
                catch (Exception)
                {
                    throw new InvalidRecordDataException("CustomPriceModifiers", i + 1);
                }
            }

            return priceModifiers;
        }
    }
}