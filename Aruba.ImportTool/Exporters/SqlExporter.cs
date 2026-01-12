using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Aruba.ImportTool.Enums;
using Aruba.ImportTool.Exporters.Sql.Consts;
using Aruba.ImportTool.Interfaces;
using Aruba.ImportTool.Models;

namespace Aruba.ImportTool.Exporters
{
    public class SqlExporter : IExporter
    {
        public Dictionary<string, object> Params { get; set; }

        private string brandID;
        private string companyID;
        private string priceListCode;
        private string priceListBeginDate;
        private string ProductCategoryCode;


        public void Execute(ExportResult exportResult)
        {
            brandID = Params.Single(p => p.Key == "BrandID").Value.ToString();
            companyID = Params.Single(p => p.Key == "CompanyID").Value.ToString();
            priceListCode = Params.Single(p => p.Key == "PriceListCode").Value.ToString();
            priceListBeginDate = Params.Single(p => p.Key == "PriceListBeginDate").Value.ToString();
            ProductCategoryCode = Params.Single(p => p.Key == "ProductCategoryCode").Value.ToString();

            var sb = new StringBuilder();

            InsertBrand(sb);
            InsertPriceList(sb);
            UpdateBrand(sb);
            InsertVatRate(sb);
            InsertUnitsOfMeasurement(sb);
            InsertCategories(exportResult.ProductCategories, sb);
            InsertMainProducts(exportResult.MainProducts, sb);
            InsertPriceListElementsForMainProducts(exportResult.MainProducts, sb);
            InsertCatalogRulesForMainProducts(exportResult.MainProducts, sb);
            InsertAddonProducts(exportResult.AddonProducts, sb);
            InsertProductsAndPriceListElements(exportResult.NonValueProducts, sb);
            InsertProductFeatures(exportResult.ProductFeatures, sb);
            InsertBaseConfigurations(exportResult.MappedBaseConfigurations, sb);
            InsertCatalogRules(exportResult.CatalogRules, sb);
            InsertBundleMappings(exportResult.BundleMappings, sb);
            InsertBasicBundleMappings(exportResult.BasicBundleMappings, sb);
            InsertFirewallMappings(exportResult.FirewallMappings, sb);
            InsertElementTypeMappings(sb);
            InsertCustomPriceModifiers(exportResult.CustomPriceModifiers, sb);

            WrapInTransaction(sb);

            var script = sb.ToString();
            script = script.Replace(" = NULL", " IS NULL");
            script = script.Replace(" = (NULL)", " IS NULL");

            script = "use ArubaCommSys" + "\r\n\r\n" + script;

            //script = script + "update COMM_PriceLists set ValidityBeginUtc = GETDATE() where ValidityBeginUtc ='20150101 00:00:00.000' and PriceListCode = 'default2015'";

            SaveResult(script);
        }

        private void SaveResult(string result)
        {
            var outputPath = Params.Single(p => p.Key == "OutputPath").Value.ToString();
            File.WriteAllText(outputPath, result);
        }

        private void WrapInTransaction(StringBuilder sb)
        {
            sb.Insert(0, Environment.NewLine)
                .Insert(0, Environment.NewLine)
                .Insert(0, "BEGIN TRAN")
                .Insert(0, Environment.NewLine)
                .Insert(0, "SET XACT_ABORT ON");

            sb.AppendLine("COMMIT");
        }

        private String SelectForProductID(string productCode)
        {
            return String.Format("SELECT ProductID FROM {0} WHERE ProductCode = '{1}' AND SellerSubjectID = {2}", Tables.Products, productCode, companyID);
        }

        private String SelectForPriceListID(string priceListCode)
        {
            return String.Format("SELECT PriceListID FROM {0} WHERE PriceListCode = '{1}' AND BrandID = {2}", Tables.PriceLists, priceListCode, brandID);
        }

        private String SelectForProductCategoryID(string productCategoryCode)
        {
            return String.Format("SELECT ProductCategoryID FROM {0} WHERE ProductCategoryCode = '{1}' AND SellerSubjectID = {2}", Tables.ProductCategories, productCategoryCode, companyID);
        }

        private void InsertBrand(StringBuilder sb)
        {
            sb.AppendLine(String.Format("IF (NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE BrandID = {1})) INSERT INTO {0} ([BrandId], [OwnerSubjectID], [Name], [StatusId], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [PriceListID], [DefaultLanguage]) VALUES ({1}, {2}, 'Aruba', 1, {3}, '{4}', {3}, '{4}', NULL, 'it')", Tables.Brands, brandID, companyID, Commons.CreatedOn, Commons.CreatedBy));
            sb.AppendLine(String.Format("DECLARE {0} INT;", Parameters.BrandID));
            sb.AppendLine(String.Format("SELECT {0} = BrandId FROM {1} WHERE Name = 'Aruba' AND OwnerSubjectID = {2}", Parameters.BrandID, Tables.Brands, companyID));
            sb.AppendLine();
        }

        private void InsertPriceList(StringBuilder sb)
        {
            var selectForCurrency = String.Format("SELECT CurrencyID FROM {0} WHERE CurrencyCode = '{1}'", Tables.Currencies, Commons.Currencies_Eur);
            sb.AppendLine(String.Format("DECLARE {0} INT", Parameters.ProductCategoryID_PriceList));
            sb.AppendLine(String.Format("SELECT {0} = ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = '{1}' AND SellerSubjectID = {2} ", Parameters.ProductCategoryID_PriceList, ProductCategoryCode, companyID));
            sb.AppendLine(String.Format("IF (NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE PriceListCode = '{1}' AND BrandID = {2} AND ProductCategoryID = {7})) INSERT INTO {0} ([PriceListCode], [Name], [CurrencyID], [BrandID], [CompanyID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ValidityBeginUtc], [ProductCategoryID]) VALUES ('{1}', '{1}', ({4}), {2}, {3}, {5}, '{6}', NULL, NULL, GETDATE(), {7})", Tables.PriceLists, priceListCode, Parameters.BrandID, companyID, selectForCurrency, Commons.CreatedOn, Commons.CreatedBy, Parameters.ProductCategoryID_PriceList));
            sb.AppendLine(String.Format("DECLARE {0} INT;", Parameters.PriceListID));
            sb.AppendLine(String.Format("SELECT {0} = PriceListID FROM {1} WHERE PriceListCode = '{2}' AND BrandID = {3}", Parameters.PriceListID, Tables.PriceLists, priceListCode, Parameters.BrandID));
            sb.AppendLine();
        }

        private void UpdateBrand(StringBuilder sb)
        {
            sb.AppendLine(String.Format("UPDATE {0} SET PriceListID = {1} WHERE BrandID = {2}", Tables.Brands, Parameters.PriceListID, Parameters.BrandID));
            sb.AppendLine();
        }

        private void InsertVatRate(StringBuilder sb)
        {
            sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE Rate = {2}) INSERT INTO {0} ([VatRateID], [Rate]) VALUES ({1}, {2})", Tables.VatRate, VatRates.DefaultID, VatRates.DefaultRate));
            sb.AppendLine(String.Format("DECLARE {0} INT;", Parameters.VatRateID));
            sb.AppendLine(String.Format("SELECT {0} = VatRateID FROM {1} WHERE Rate = {2}", Parameters.VatRateID, Tables.VatRate, VatRates.DefaultRate));
            sb.AppendLine();
        }

        private void InsertUnitsOfMeasurement(StringBuilder sb)
        {
            sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE Abbreviation = '{1}') INSERT INTO {0} ([UnitOfMeasurementID], [Abbreviation], [EnglishName]) VALUES ({2}, '{1}', '{3}')", Tables.UnitsOfMeasurement, UnitsOfMeasurements.UntAbbreavation, UnitsOfMeasurements.UnitID, UnitsOfMeasurements.UntEnglishName));
            sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE Abbreviation = '{1}') INSERT INTO {0} ([UnitOfMeasurementID], [Abbreviation], [EnglishName]) VALUES ({2}, '{1}', '{3}')", Tables.UnitsOfMeasurement, UnitsOfMeasurements.FlgAbbreavation, UnitsOfMeasurements.FlagID, UnitsOfMeasurements.FlgEnglishName));
            sb.AppendLine();
        }

        private void InsertCategories(List<ImportProductCategory> categories, StringBuilder sb)
        {
            foreach (var item in categories)
            {
                var selectForParentCategory = !String.IsNullOrWhiteSpace(item.ParentCategoryCode) ? SelectForProductCategoryID(item.ParentCategoryCode) : "NULL";

                if (String.IsNullOrWhiteSpace(item.ProductCategoryCode))
                    throw new PropertyEmptyException("ProductCategoryCode", item.ToString());

                if (String.IsNullOrWhiteSpace(item.Name))
                    throw new PropertyEmptyException("Name", item.ToString());

                sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductCategoryCode = '{1}' AND SellerSubjectID = {2}) INSERT INTO {0} ([ProductCategoryCode], [Name], [ParentCategoryID], [SellerSubjectID]) VALUES('{1}', '{3}', ({4}), {2})", Tables.ProductCategories, item.ProductCategoryCode, companyID, item.Name, selectForParentCategory));
            }

            sb.AppendLine();
        }

        private void InsertMainProducts(List<ImportMainProduct> products, StringBuilder sb)
        {
            foreach (var item in products)
            {
                if (String.IsNullOrWhiteSpace(item.ProductCategoryCode))
                    throw new PropertyEmptyException("ProductCategoryCode", item.ToString());
                if (String.IsNullOrWhiteSpace(item.ProductCode))
                    throw new PropertyEmptyException("ProductCode", item.ToString());
                if (String.IsNullOrWhiteSpace(item.Name))
                    throw new PropertyEmptyException("Name", item.ToString());

                sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductCode = '{1}' AND SellerSubjectID = {4}) INSERT INTO {0} ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES ('{1}', '{2}', {3}, {4}, ({5}), '{2}')", Tables.Products, item.ProductCode, item.Name, VatRates.DefaultID, companyID, SelectForProductCategoryID(item.ProductCategoryCode)));
                InsertArticleMappingForMainProducts(item, sb);
            }

            sb.AppendLine();
        }

        private void InsertArticleMappingForMainProducts(ImportMainProduct product, StringBuilder sb)
        {
            sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = ({2})) INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) VALUES ({1}, ({2}), ({3}))", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ServiceClassToArticleForDedicatedServer, SelectForProductID(product.ProductCode), product.OldArticleId));
            sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = ({2})) INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) VALUES ({1}, ({2}), ({3}))", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ServiceClassToArticleForManagedServer, SelectForProductID(product.ProductCode), product.OldArticleIdManaged));
            sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = ({2})) INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) VALUES ({1}, ({2}), ({3}))", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ServiceClassToArticleForWebMatrix, SelectForProductID(product.ProductCode), product.OldArticleIdWebMatrix));
        }

        private void InsertCatalogRulesForMainProducts(List<ImportMainProduct> products, StringBuilder sb)
        {
            sb.AppendLine(String.Format("DECLARE {0} INT;", Parameters.RootCatalogRuleTypeID));
            sb.AppendLine(String.Format("SELECT {0} = CatalogRuleTypeID FROM {1} WHERE Name = '{2}'", Parameters.RootCatalogRuleTypeID, Tables.CatalogRuleTypes, CatalogRuleTypes.RootName));

            foreach (var item in products)
            {
                if (String.IsNullOrWhiteSpace(item.ProductCode))
                    throw new PropertyEmptyException("ProductCode", item.ToString());

                sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE CatalogRuleTypeID = {1} AND ProductAID = ({2})) INSERT INTO {0} ([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) VALUES (({2}), NULL, {1}, {3}, NULL, NULL, NULL, NULL, NULL)", Tables.CatalogRules, Parameters.RootCatalogRuleTypeID, SelectForProductID(item.ProductCode), Parameters.BrandID));
            }

            sb.AppendLine();
        }

        private void InsertPriceListElementsForMainProducts(List<ImportMainProduct> products, StringBuilder sb)
        {
            foreach (var item in products)
            {
                if (String.IsNullOrWhiteSpace(item.ProductCode))
                    throw new PropertyEmptyException("ProductCode", item.ToString());

                sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({1}) and PriceListID = {8} and PricingTypeID = {6} ) INSERT INTO {0} ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES({2}, {3}, {4}, {5}, {6}, ({1}), {7}, {8}, {9}, '{10}', NULL, NULL, NULL)", Tables.PriceListElements, SelectForProductID(item.ProductCode), item.Price.ToString(CultureInfo.InvariantCulture), Commons.MaxDurationPeriods, Commons.DurationPeriods, Commons.PeriodTypeID, PricingTypes.FirstPurchaseID, Commons.ProductID, Parameters.PriceListID, Commons.CreatedOn, Commons.CreatedBy));
                sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({1}) and PriceListID = {8} and PricingTypeID = {6} ) INSERT INTO {0} ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES({2}, {3}, {4}, {5}, {6}, ({1}), {7}, {8}, {9}, '{10}', NULL, NULL, NULL)", Tables.PriceListElements, SelectForProductID(item.ProductCode), item.Price.ToString(CultureInfo.InvariantCulture), Commons.MaxDurationPeriods, Commons.DurationPeriods, Commons.PeriodTypeID, PricingTypes.RenewID, Commons.ProductID, Parameters.PriceListID, Commons.CreatedOn, Commons.CreatedBy));
            }

            sb.AppendLine();
        }

        private void InsertProductsAndPriceListElements(List<ImportNonValueProduct> nonValueProducts, StringBuilder sb)
        {
            foreach (var nonValueProduct in nonValueProducts)
            {
                if (String.IsNullOrWhiteSpace(nonValueProduct.CategoryCode))
                    throw new PropertyEmptyException("CategoryCode", nonValueProduct.ToString());

                if (String.IsNullOrWhiteSpace(nonValueProduct.ProductCode))
                    throw new PropertyEmptyException("ProductCode", nonValueProduct.ToString());

                if (String.IsNullOrWhiteSpace(nonValueProduct.Description))
                    throw new PropertyEmptyException("Description", nonValueProduct.ToString());

                sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductCode = '{1}' AND SellerSubjectID = {4}) INSERT INTO {0} ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES ('{1}', '{2}', {3}, {4}, ({5}), '{2}')", Tables.Products, nonValueProduct.ProductCode, nonValueProduct.Description, Parameters.VatRateID, companyID, SelectForProductCategoryID(nonValueProduct.CategoryCode)));
                sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({1}) and PriceListID = {8} and PricingTypeID = {6} ) INSERT INTO {0} ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES({2}, {3}, {4}, {5}, {6}, ({1}), {7}, {8}, {9}, '{10}', NULL, NULL, NULL)", Tables.PriceListElements, SelectForProductID(nonValueProduct.ProductCode), nonValueProduct.Price.ToString(CultureInfo.InvariantCulture), Commons.MaxDurationPeriods, Commons.DurationPeriods, Commons.PeriodTypeID, PricingTypes.FirstPurchaseID, Commons.ProductID, Parameters.PriceListID, Commons.CreatedOn, Commons.CreatedBy));
                sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({1}) and PriceListID = {8} and PricingTypeID = {6}  ) INSERT INTO {0} ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES({2}, {3}, {4}, {5}, {6}, ({1}), {7}, {8}, {9}, '{10}', NULL, NULL, NULL)", Tables.PriceListElements, SelectForProductID(nonValueProduct.ProductCode), nonValueProduct.Price.ToString(CultureInfo.InvariantCulture), Commons.MaxDurationPeriods, Commons.DurationPeriods, Commons.PeriodTypeID, PricingTypes.RenewID, Commons.ProductID, Parameters.PriceListID, Commons.CreatedOn, Commons.CreatedBy));
            }

            sb.AppendLine();
        }

        private void InsertProductFeatures(List<ImportProductFeature> productFeatures, StringBuilder sb)
        {
            foreach (var productFeature in productFeatures)
            {
                if (String.IsNullOrWhiteSpace(productFeature.ProductCode))
                    throw new PropertyEmptyException("ProductCode", productFeature.ToString());

                if (String.IsNullOrWhiteSpace(productFeature.ProductFeatureCode))
                    throw new PropertyEmptyException("ProductFeatureCode", productFeature.ToString());

                if (String.IsNullOrWhiteSpace(productFeature.Name))
                    throw new PropertyEmptyException("Name", productFeature.ToString());

                if (String.IsNullOrWhiteSpace(productFeature.Value))
                    throw new PropertyEmptyException("Value", productFeature.ToString());

                var unitOfMeasurementID = productFeature.MeasureUnit.ToUpperInvariant() == "UNIT" ? UnitsOfMeasurements.UnitID : UnitsOfMeasurements.FlagID;
                sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({1}) AND ProductFeatureCode = '{2}') INSERT INTO {0} ([ProductID], [ProductVariantID], [ProductFeatureCode], [Name], [Value], [UnitOfMeasurementID]) VALUES(({1}), NULL, '{2}', '{3}', '{4}', {5})", Tables.ProductFeatures, SelectForProductID(productFeature.ProductCode), productFeature.ProductFeatureCode, productFeature.Name, productFeature.Value, unitOfMeasurementID));
            }

            sb.AppendLine();
        }

        private void InsertCatalogRules(List<ImportCatalogRule> catalogRules, StringBuilder sb)
        {
            foreach (var catalogRule in catalogRules)
            {
                var productAID = !String.IsNullOrWhiteSpace(catalogRule.ProductACode) ? SelectForProductID(catalogRule.ProductACode) : "NULL";
                var productBID = !String.IsNullOrWhiteSpace(catalogRule.ProductBCode) ? SelectForProductID(catalogRule.ProductBCode) : "NULL";

                var productCategoryAID = !String.IsNullOrWhiteSpace(catalogRule.ProductCategoryACode) ? SelectForProductCategoryID(catalogRule.ProductCategoryACode) : "NULL";
                var productCategoryBID = !String.IsNullOrWhiteSpace(catalogRule.ProductCategoryBCode) ? SelectForProductCategoryID(catalogRule.ProductCategoryBCode) : "NULL";

                var catalogRuleTypeId = catalogRule.CatalogRuleType == CatalogRuleType.Incompatible ? CatalogRuleTypes.IncompatibileID : CatalogRuleTypes.AddonID;
                var minQuantity = catalogRule.MinQuantity.HasValue ? catalogRule.MinQuantity.Value.ToString() : "NULL";
                var maxQuantity = catalogRule.MaxQuantity.HasValue ? catalogRule.MaxQuantity.Value.ToString() : "NULL";
                var applicabilityVerifier = !String.IsNullOrWhiteSpace(catalogRule.ApplicabilityVerifier) ? String.Format("'{0}'", catalogRule.ApplicabilityVerifier) : "NULL";
                var locked = catalogRule.Locked ? 1 : 0;

                var whereClause = String.Format("[CatalogRuleTypeID] = ({0}) AND [ProductAID] = ({1}) AND [ProductBID] = ({2}) AND [ProductCategoryAID] = ({3}) AND [ProductCategoryBID] = ({4}) AND [MinQuantity] = {5} AND [MaxQuantity] = {6} AND [BrandID] = {7}", catalogRuleTypeId, productAID, productBID, productCategoryAID, productCategoryBID, minQuantity, maxQuantity, Parameters.BrandID);

                sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE {1}) INSERT INTO {0} ([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier], [Locked]) VALUES(({2}), ({3}), {4}, {5}, ({6}), ({7}), {8}, {9}, {10}, {11})", Tables.CatalogRules, whereClause, productAID, productBID, catalogRuleTypeId, Parameters.BrandID, productCategoryAID, productCategoryBID, minQuantity, maxQuantity, applicabilityVerifier, locked));
            }

            sb.AppendLine();
        }

        private void InsertBaseConfigurations(List<MappedBaseConfiguration> baseConfigurations, StringBuilder sb)
        {
            foreach (var baseconf in baseConfigurations)
            {
                if (String.IsNullOrWhiteSpace(baseconf.BaseConfigurationCategoryCode))
                    throw new PropertyEmptyException("BaseConfigurationCategoryCode", baseconf.ToString());

                if (String.IsNullOrWhiteSpace(baseconf.BaseConfigurationName))
                    throw new PropertyEmptyException("BaseConfigurationName", baseconf.ToString());

                if (String.IsNullOrWhiteSpace(baseconf.MainProductCode))
                    throw new PropertyEmptyException("MainProductCode", baseconf.ToString());

                sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MainProductCode = '{4}') INSERT INTO {0} ([BrandID], [CategoryID], [Name], [DisplayName], [MainProductCode]) VALUES ({1}, ({2}), '{3}', '{3}', '{4}')", Tables.BaseConfigurations, Parameters.BrandID, SelectForProductCategoryID(baseconf.BaseConfigurationCategoryCode), baseconf.BaseConfigurationName, baseconf.MainProductCode));

                var searchForBaseConfiguration = String.Format("SELECT BaseConfigurationID FROM {0} WHERE MainProductCode = '{1}'", Tables.BaseConfigurations, baseconf.MainProductCode);
                foreach (var confprod in baseconf.BaseConfigurationProducts)
                {
                    if (String.IsNullOrWhiteSpace(confprod.ProductCode))
                        throw new PropertyEmptyException("ProductCode", confprod.ToString());

                    if (String.IsNullOrWhiteSpace(confprod.MainProductCode))
                        throw new PropertyEmptyException("MainProductCode", confprod.ToString());

                    sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE BaseConfigurationID = ({1}) AND ProductID = ({2})) INSERT INTO {0} ([BaseConfigurationID], [ProductID], [Quantity]) VALUES (({1}), ({2}), {3})", Tables.BaseConfigurationsProducts, searchForBaseConfiguration, SelectForProductID(confprod.ProductCode), confprod.Quantity));

                    if (confprod.CatalogRule == null)
                        continue;

                    if (!confprod.CatalogRule.CatalogRuleType.HasValue)
                        throw new PropertyEmptyException("CatalogRule.CatalogRuleType", confprod.ToString());

                    var searchForAddon = String.Format("SELECT CatalogRuleTypeID FROM {0} WHERE Name = '{1}'", Tables.CatalogRuleTypes, confprod.CatalogRule.CatalogRuleType == CatalogRuleType.Addon ? CatalogRuleTypes.AddonName : CatalogRuleTypes.IncompatibileName);
                    sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductAID = ({1}) AND ProductBID = ({2})) INSERT INTO {0} ([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) VALUES (({1}), ({2}), ({3}), {4}, NULL, NULL, {5}, {6}, NULL)", Tables.CatalogRules, SelectForProductID(confprod.ProductCode), SelectForProductID(confprod.MainProductCode), searchForAddon, Parameters.BrandID, confprod.CatalogRule.MinQuantity, confprod.CatalogRule.MaxQuantity));
                }
            }

            sb.AppendLine();
        }

        private void InsertAddonProducts(List<ImportAddonProduct> addonProducts, StringBuilder sb)
        {
            if (addonProducts.Count > 0)
                sb.AppendLine(String.Format("DECLARE {0} INT;", Parameters.IncompatibleCatalogRuleTypeID));

            sb.AppendLine(String.Format("SELECT {0} = CatalogRuleTypeID FROM {1} WHERE Name = '{2}'", Parameters.IncompatibleCatalogRuleTypeID, Tables.CatalogRuleTypes, CatalogRuleTypes.IncompatibileName));

            foreach (var item in addonProducts)
            {
                if (String.IsNullOrWhiteSpace(item.CategoryCode))
                    throw new PropertyEmptyException("CategoryCode", item.ToString());

                if (String.IsNullOrWhiteSpace(item.ProductCode))
                    throw new PropertyEmptyException("ProductCode", item.ToString());

                if (String.IsNullOrWhiteSpace(item.Description))
                    throw new PropertyEmptyException("Description", item.ToString());

                sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductCode = '{1}' AND SellerSubjectID = {4}) INSERT INTO {0} ([ProductCode], [Name], [VatRateID], [SellerSubjectID], [ProductCategoryID], [DisplayName]) VALUES ('{1}', '{2}', {3}, {4}, ({5}), '{2}')", Tables.Products, item.ProductCode, item.Description, Parameters.VatRateID, companyID, SelectForProductCategoryID(item.CategoryCode)));

                if (item.Price.HasValue)
                {
                    sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({1}) and PriceListID = {8} and PricingTypeID = {6}  ) INSERT INTO {0} ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES ({2}, {3}, {4}, {5}, {6}, ({1}), {7}, {8}, {9}, '{10}', NULL, NULL, NULL)", Tables.PriceListElements, SelectForProductID(item.ProductCode), item.Price.Value.ToString(CultureInfo.InvariantCulture), Commons.MaxDurationPeriods, Commons.DurationPeriods, Commons.PeriodTypeID, PricingTypes.FirstPurchaseID, Commons.ProductID, Parameters.PriceListID, Commons.CreatedOn, Commons.CreatedBy));
                }

                if (item.OneTimePrice.HasValue)
                {
                    sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({1}) and PriceListID = {8} and PricingTypeID = {6}  ) INSERT INTO {0} ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES ({2}, {3}, {4}, {5}, {6}, ({1}), {7}, {8}, {9}, '{10}', NULL, NULL, NULL)", Tables.PriceListElements, SelectForProductID(item.ProductCode), item.OneTimePrice.Value.ToString(CultureInfo.InvariantCulture), Commons.MaxDurationPeriods, Commons.DurationPeriods, Commons.PeriodTypeID, PricingTypes.ActivationID, Commons.ProductID, Parameters.PriceListID, Commons.CreatedOn, Commons.CreatedBy));
                }

                if (item.RenewPrice.HasValue)
                {
                    sb.AppendLine(String.Format("IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({1}) and PriceListID = {8} and PricingTypeID = {6}  ) INSERT INTO {0} ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) VALUES ({2}, {3}, {4}, {5}, {6}, ({1}), {7}, {8}, {9}, '{10}', NULL, NULL, NULL)", Tables.PriceListElements, SelectForProductID(item.ProductCode), item.RenewPrice.Value.ToString(CultureInfo.InvariantCulture), Commons.MaxDurationPeriods, Commons.DurationPeriods, Commons.PeriodTypeID, PricingTypes.RenewID, Commons.ProductID, Parameters.PriceListID, Commons.CreatedOn, Commons.CreatedBy));
                }

                foreach (var server in item.ServerProducts)
                {
                    if (server.Value.YesNo.HasValue && !server.Value.YesNo.Value)
                    {
                        sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE CatalogRuleTypeID = {1} AND ProductAID = ({2}) AND ProductBID = ({3})) INSERT INTO {0} ([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier]) VALUES (({2}), ({3}), {4}, {5}, NULL, NULL, NULL, NULL, NULL)", Tables.CatalogRules, Parameters.IncompatibleCatalogRuleTypeID, SelectForProductID(item.ProductCode), SelectForProductID(server.Key), Parameters.IncompatibleCatalogRuleTypeID, Parameters.BrandID));
                    }
                    else if (server.Value.Price.HasValue)
                    {
                        sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({3}) AND ParentProductID = ({4})) INSERT INTO {0} ([BrandID], [CustomerID], [PriceListID], [ProductID], [CategoryID], [ParentProductID], [ParentCategoryID], [ProvisioningParameterName], [ProvisioningParameterValueExpression], [PricingTypeID], [DiscountRate], [Price]) VALUES ({1}, NULL, {2}, ({3}), NULL, ({4}), NULL, NULL, NULL, {5}, NULL, {6})", Tables.PriceModifierRules, Parameters.BrandID, Parameters.PriceListID, SelectForProductID(item.ProductCode), SelectForProductID(server.Key), PricingTypes.FirstPurchaseID, server.Value.Price.Value.ToString(CultureInfo.InvariantCulture)));
                        sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({3}) AND ParentProductID = ({4})) INSERT INTO {0} ([BrandID], [CustomerID], [PriceListID], [ProductID], [CategoryID], [ParentProductID], [ParentCategoryID], [ProvisioningParameterName], [ProvisioningParameterValueExpression], [PricingTypeID], [DiscountRate], [Price]) VALUES ({1}, NULL, {2}, ({3}), NULL, ({4}), NULL, NULL, NULL, {5}, NULL, {6})", Tables.PriceModifierRules, Parameters.BrandID, Parameters.PriceListID, SelectForProductID(item.ProductCode), SelectForProductID(server.Key), PricingTypes.RenewID, server.Value.Price.Value.ToString(CultureInfo.InvariantCulture)));
                    }
                }

                if (item.OldArticleId.HasValue)
                {
                    if (categoryIsNotNV(item.CategoryCode))
                    {
                        InsertArticleMappingsForAddons(item, sb);
                    }
                }
            }

            sb.AppendLine();
        }

        private bool categoryIsNotNV(string CategoryCode)
        {
            string category = CategoryCode.ToUpper();

            switch (category)
            {
                case "ACCESSORIESNV":
                case "CPUNV":
                case "RAMNV":
                case "HWNV":
                case "HDDNV":
                case "POWNV":
                case "RAIDNV":
                    return false;
                default:
                    return true;
            }
        }

        private void InsertArticleMappingsForAddons(ImportAddonProduct addon, StringBuilder sb)
        {
            sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = ({2})) INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) VALUES ({1}, ({2}), ({3}))", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToArticle, SelectForProductID(addon.ProductCode), addon.OldArticleId.Value));
        }

        private void InsertBundleMappings(List<ImportBundleMapping> bundleMappings, StringBuilder sb)
        {
            foreach (var bundle in bundleMappings)
            {
                var serverTypeCategoryID = SelectForProductCategoryID(bundle.ServerCode);
                var bandwidthCategoryID = SelectForProductCategoryID(bundle.BandwidthCode);

                foreach (var serviceClass in bundle.Products)
                {
                    sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ServerTypeProductID], [ServiceClassProductID], [ProductID], [TechnorailID]) SELECT 1, T1.ProductID, ({1}), T2.ProductID, {2} FROM (SELECT * FROM {3} WHERE [ProductCategoryID] = ({4})) AS T1 CROSS JOIN (SELECT * FROM {3} WHERE [ProductCategoryID] = ({5})) AS T2 WHERE NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ServerTypeProductID = T1.ProductID AND ServiceClassProductID = ({1}) AND ProductID = T2.ProductID AND MappingTypeID = 1)", Tables.ProductTechnorailCorrelationMappings, SelectForProductID(serviceClass.Key), serviceClass.Value, Tables.Products, serverTypeCategoryID, bandwidthCategoryID));
                }
            }
            sb.AppendLine();
        }

        private void InsertBasicBundleMappings(List<ImportBundleMapping> bundleMappings, StringBuilder sb)
        {
            foreach (var bundle in bundleMappings)
            {
                var serverTypeCategoryID = SelectForProductCategoryID(bundle.ServerCode);
                var bandwidthProductID = SelectForProductID(bundle.BandwidthCode);

                foreach (var serviceClass in bundle.Products)
                {
                    sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ServerTypeProductID], [ServiceClassProductID], [ProductID], [TechnorailID]) SELECT 1, T1.ProductID, ({1}), T2.ProductID, {2} FROM (SELECT * FROM {3} WHERE [ProductCategoryID] = ({4})) AS T1 CROSS JOIN (SELECT * FROM {3} WHERE [ProductID] = ({5})) AS T2 WHERE NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ServerTypeProductID = T1.ProductID AND ServiceClassProductID = ({1}) AND ProductID = T2.ProductID AND MappingTypeID = 1)", Tables.ProductTechnorailCorrelationMappings, SelectForProductID(serviceClass.Key), serviceClass.Value, Tables.Products, serverTypeCategoryID, bandwidthProductID));
                }
            }
            sb.AppendLine();
        }

        private void InsertFirewallMappings(List<ImportFirewallMapping> firewallMappings, StringBuilder sb)
        {
            foreach (var firewall in firewallMappings)
            {
                var serverCategoryID = SelectForProductCategoryID(firewall.ServerCategoryCode);
                var firewallProductID = SelectForProductID(firewall.FirewallProductCode);

                foreach (var serviceClass in firewall.Products)
                {
                    sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ServerTypeProductID], [ServiceClassProductID], [ProductID], [TechnorailID]) SELECT 2, T1.ProductID, ({1}), T2.ProductID, {2} FROM (SELECT * FROM {3} WHERE [ProductCategoryID] = ({4})) AS T1 CROSS JOIN (SELECT * FROM {3} WHERE [ProductID] = ({5})) AS T2 WHERE NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ServerTypeProductID = T1.ProductID AND ServiceClassProductID = ({1}) AND ProductID = T2.ProductID AND MappingTypeID = 2)", Tables.ProductTechnorailCorrelationMappings, SelectForProductID(serviceClass.Key), serviceClass.Value, Tables.Products, serverCategoryID, firewallProductID));
                }
            }
            sb.AppendLine();
        }

        private void InsertElementTypeMappings(StringBuilder sb)
        {
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID WHERE P.SellerSubjectID = {5} AND C.ProductCategoryCode = '{6}' AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 1, Tables.Products, Tables.ProductCategories, companyID, "TSSD"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID WHERE P.SellerSubjectID = {5} AND C.ProductCategoryCode = '{6}' AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 2, Tables.Products, Tables.ProductCategories, companyID, "TSM"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID WHERE P.SellerSubjectID = {5} AND C.ProductCategoryCode = '{6}' AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 3, Tables.Products, Tables.ProductCategories, companyID, "TSWM"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID JOIN {7} AS PLE ON PLE.ProductID = P.ProductID AND PLE.PriceListID = {8} WHERE PLE.Price <> 0.00 AND P.SellerSubjectID = {5} AND (C.ProductCategoryCode = '{6}' OR P.ProductCategoryID IN (SELECT ProductCategoryID FROM [GetAllSubcategoriesForProduct] ((SELECT ProductCategoryID FROM {4} WHERE ProductCategoryCode = '{6}' AND SellerSubjectID = {5})))) AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 4, Tables.Products, Tables.ProductCategories, companyID, "BANDE", Tables.PriceListElements, Parameters.PriceListID));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID WHERE P.SellerSubjectID = {5} AND (C.ProductCategoryCode = '{6}' OR P.ProductCategoryID IN (SELECT ProductCategoryID FROM [GetAllSubcategoriesForProduct] ((SELECT ProductCategoryID FROM {4} WHERE ProductCategoryCode = '{6}' AND SellerSubjectID = {5})))) AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 5, Tables.Products, Tables.ProductCategories, companyID, "ACCESSORIES"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID WHERE P.SellerSubjectID = {5} AND C.ProductCategoryCode IN ({6}) AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 6, Tables.Products, Tables.ProductCategories, companyID, "'BASIC', 'STANDARD', 'PROFESSIONAL'"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID JOIN {7} AS PLE ON PLE.ProductID = P.ProductID AND PLE.PriceListID = {8} WHERE PLE.Price = 0.00 AND P.SellerSubjectID = {5} AND (C.ProductCategoryCode = '{6}' OR P.ProductCategoryID IN (SELECT ProductCategoryID FROM [GetAllSubcategoriesForProduct] ((SELECT ProductCategoryID FROM {4} WHERE ProductCategoryCode = '{6}' AND SellerSubjectID = {5})))) AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 7, Tables.Products, Tables.ProductCategories, companyID, "BANDE", Tables.PriceListElements, Parameters.PriceListID));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID AND P.SellerSubjectID = {5} AND (C.ProductCategoryCode = '{6}' OR P.ProductCategoryID IN (SELECT ProductCategoryID FROM [GetAllSubcategoriesForProduct] ((SELECT ProductCategoryID FROM {4} WHERE ProductCategoryCode = '{6}' AND SellerSubjectID = {5})))) AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 8, Tables.Products, Tables.ProductCategories, companyID, "OS"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID AND P.SellerSubjectID = {5} AND (C.ProductCategoryCode = '{6}' OR P.ProductCategoryID IN (SELECT ProductCategoryID FROM [GetAllSubcategoriesForProduct] ((SELECT ProductCategoryID FROM {4} WHERE ProductCategoryCode = '{6}' AND SellerSubjectID = {5})))) AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 9, Tables.Products, Tables.ProductCategories, companyID, "PSK"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID AND P.SellerSubjectID = {5} AND (C.ProductCategoryCode = '{6}' OR P.ProductCategoryID IN (SELECT ProductCategoryID FROM [GetAllSubcategoriesForProduct] ((SELECT ProductCategoryID FROM {4} WHERE ProductCategoryCode = '{6}' AND SellerSubjectID = {5})))) AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 9, Tables.Products, Tables.ProductCategories, companyID, "PSKL"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID AND P.SellerSubjectID = {5} AND (C.ProductCategoryCode = '{6}' OR P.ProductCategoryID IN (SELECT ProductCategoryID FROM [GetAllSubcategoriesForProduct] ((SELECT ProductCategoryID FROM {4} WHERE ProductCategoryCode = '{6}' AND SellerSubjectID = {5})))) AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 10, Tables.Products, Tables.ProductCategories, companyID, "POW"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID AND P.SellerSubjectID = {5} AND (C.ProductCategoryCode = '{6}' OR P.ProductCategoryID IN (SELECT ProductCategoryID FROM [GetAllSubcategoriesForProduct] ((SELECT ProductCategoryID FROM {4} WHERE ProductCategoryCode = '{6}' AND SellerSubjectID = {5})))) AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 10, Tables.Products, Tables.ProductCategories, companyID, "POWNV"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID WHERE P.SellerSubjectID = {5} AND C.ProductCategoryCode = '{6}' AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 11, Tables.Products, Tables.ProductCategories, companyID, "HOUSING"));
            sb.AppendLine(String.Format("INSERT INTO {0} ([MappingTypeID], [ProductID], [TechnorailID]) SELECT {1}, P.[ProductID], {2} FROM {3} AS P INNER JOIN {4} AS C ON P.ProductCategoryID = C.ProductCategoryID WHERE P.SellerSubjectID = {5} AND C.ProductCategoryCode = '{6}' AND NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE MappingTypeID = {1} AND ProductID = P.[ProductID])", Tables.ProductTechnorailSingleMappings, ProductTechnorailMappingTypes.ProductToDedicatedServerOrderElementType, 7, Tables.Products, Tables.ProductCategories, companyID, "BANDE-OLD"));
            sb.AppendLine();
        }

        private void InsertCustomPriceModifiers(List<ImportCustomPriceModifier> priceModifiers, StringBuilder sb)
        {
            foreach (var modifier in priceModifiers)
            {
                sb.AppendLine(String.Format("IF NOT EXISTS(SELECT TOP 1 1 AS 'X' FROM {0} WHERE ProductID = ({3}) AND PriceListID = {2}) INSERT INTO {0} ([BrandID], [CustomerID], [PriceListID], [ProductID], [CategoryID], [ParentProductID], [ParentCategoryID], [ProvisioningParameterName], [ProvisioningParameterValueExpression], [PricingTypeID], [DiscountRate], [Price], [CustomModifier]) VALUES ({1}, NULL, {2}, ({3}), NULL, NULL, NULL, NULL, NULL, {4}, NULL, {5}, '{6}') ELSE UPDATE {0} SET [CustomModifier] = '{6}' WHERE ProductID = ({3}) AND PriceListID = {2}", Tables.PriceModifierRules, Parameters.BrandID, Parameters.PriceListID, SelectForProductID(modifier.ProductCode), PricingTypes.FirstPurchaseID, 0, modifier.Modifier));
            }
            sb.AppendLine();
        }
    }
}