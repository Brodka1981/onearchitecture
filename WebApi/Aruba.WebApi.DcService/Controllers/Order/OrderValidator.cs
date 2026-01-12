using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Microsoft.Ajax.Utilities;
using WebGrease;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using ExtensionsDTO = Aruba.Common.Extensions.DTO;
using DsRules = Aruba.Common.Extensions.DedicatedServerCustomCatalogRules.Rules;

namespace Aruba.WebApi.DcService.Controllers.Order
{
    public class PostOrderDedicatedServersValidator : Aruba.Workflow.WebApi.Common.Validators.PostOrderValidator
    {
        private COMM_ReadModelInterface readModelInterface;
        private List<ReadModel.ServerDetailsInfoElement> serverDetails;

        private List<ReadModel.CatalogRuleInfo> catalogRules = new List<ReadModel.CatalogRuleInfo>();
        private Dictionary<string, ReadModel.ProductInternal> orderProducts = new Dictionary<string, ReadModel.ProductInternal>();
        private Dictionary<string, int> orderProductIDs = new Dictionary<string, int>();
        private List<string> orderProductCode = new List<string>();

        public PostOrderDedicatedServersValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public void Validate(DTO.OrderInternal order, List<ReadModel.ServerDetailsInfoElement> serverDetails)
        {
            this.serverDetails = serverDetails;

            Validate(order);
        }

        public override void Validate(DTO.OrderInternal order)
        {
            base.Validate(order);

            readModelInterface = new COMM_ReadModelInterface(Controller.UserContext);

            readModelInterface.InitializeCatalogData(order.BrandCodeCI, null);

            catalogRules = readModelInterface.UserCatalogRules.Select(rule => new ReadModel.CatalogRuleInfo
            {
                ApplicabilityVerifier = rule.ApplicabilityVerifier,
                CategoryACode = rule.ProductCategoryA != null ? rule.ProductCategoryA.ProductCategoryCode : null,
                CategoryBCode = rule.ProductCategoryB != null ? rule.ProductCategoryB.ProductCategoryCode : null,
                Maxquantity = rule.MaxQuantity,
                MinQuantity = rule.MinQuantity,
                ProductACode = rule.ProductA != null ? rule.ProductA.ProductCode : null,
                ProductBCode = rule.ProductB != null ? rule.ProductB.ProductCode : null,
                RuleTypeID = rule.CatalogRuleTypeID,
                Locked = rule.Locked
            }).ToList();

            orderProductCode = order.OrderElements
                .Select(element => element.ProductCodeCI)
                .ToList();

            orderProducts = readModelInterface.UserProducts.Values
                .Where(product => orderProductCode.Contains(product.ProductCodeCI))
                .ToDictionary(product => product.ProductCodeCI);

            orderProductIDs = orderProducts.Values
                .ToDictionary(orderProduct => orderProduct.ProductCodeCI, orderProduct => orderProduct.ProductID);

            ValidateCustomCatalogRules(order);

            if (serverDetails != null)
            {
                ValidateLockedAddons(order);
            }
        }

        private void ValidateCustomCatalogRules(DTO.OrderInternal order)
        {
            var orderProductVariants =
                COMM_ReadModelInterface.ProductVariantsCache.Values.Where(variant => orderProductIDs.Values.Contains(variant.ProductID))
                    .ToDictionary(variant => variant.ProductVariantID);
            var orderProductFeatures = COMM_ReadModelInterface.ProductFeaturesCache.Values.Where(feature =>
                feature.ProductID.HasValue && orderProductIDs.Values.Contains(feature.ProductID.Value) ||
                feature.ProductVariantID.HasValue && orderProductVariants.ContainsKey(feature.ProductVariantID.Value))
                .ToLookup(
                    feature => feature.ProductID.HasValue ? feature.ProductID.Value : orderProductVariants[feature.ProductVariantID.Value].ProductID,
                    feature => new ReadModel.ProductFeature
                    {
                        Name = feature.Name,
                        ProductFeatureCode = feature.ProductFeatureCode,
                        UnitAbbreviation = feature.UnitAbbreviation,
                        UnitName = feature.UnitName,
                        Value = feature.Value
                    });

            var products = new List<ExtensionsDTO.Product>();
            foreach (var element in order.OrderElements)
            {
                ReadModel.ProductInternal product;
                if (!orderProducts.TryGetValue(element.ProductCodeCI, out product))
                {
                    throw new InvalidOperationException(String.Format("Invalid ProductCode: {0}.", element.ProductCode));
                }

                var parentCategoryCodes = new List<string>();
                foreach (var categoryID in readModelInterface.UserSupCategories[product.ProductCategoryID])
                {
                    parentCategoryCodes.Add(readModelInterface.UserProductCategories[categoryID].ProductCategoryCodeCI);
                }

                products.Add(new ExtensionsDTO.Product
                {
                    Quantity = element.Quantity,
                    ProductCode = element.ProductCode,
                    ProductCategoryCode = product.ProductCategory.ProductCategoryCode,
                    ProductFeatures = orderProductFeatures[product.ProductID].ToList(),
                    ProductParentCategoryCodes = parentCategoryCodes
                });
            }

            var ramRule = new DsRules.RamRule();
            var ramRuleResult = ramRule.Apply(new ExtensionsDTO.CatalogRuleInput()
            {
                Rules = catalogRules,
                OrderedProducts = products,
                EvaluatedProductCodes = orderProductIDs.Keys.ToList()
            });
            if (!ramRuleResult.Success)
            {
                var failedProductCodes = ramRuleResult.RuleApplicability.Where(rule => rule.Value == false).Select(rule => rule.Key).ToList();
                throw new WorkflowOperationException(
                    MessageCodesDcsOrder.VLD_DCSORDER_CUSTOM_CATALOG_RULE_RAM_FAILED.AddPar(String.Join(", ", failedProductCodes)));
            }

            var diskRule = new DsRules.DiskRule();
            var diskRuleResult = diskRule.Apply(new ExtensionsDTO.CatalogRuleInput
            {
                Rules = catalogRules,
                OrderedProducts = products,
                EvaluatedProductCodes = new List<string>()
            });
            if (!diskRuleResult.Success)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.VLD_DCSORDER_CUSTOM_CATALOG_RULE_HDD_FAILED.AddPar(diskRuleResult.ErrorCode));
            }
        }

        private void ValidateLockedAddons(DTO.OrderInternal order)
        {
            var lockedOrderProducts = new List<ReadModel.ServerDetailsInfoElement>();

            var oldOrderProductIDs = serverDetails.Select(serverDetail => serverDetail.ProductId);

            var oldOrderProducts = readModelInterface.UserProducts.Values
                .Where(product => oldOrderProductIDs.Contains(product.ProductID))
                .ToDictionary(product => product.ProductCodeCI);

            foreach (var serverDetail in serverDetails)
            {
                ReadModel.ProductInternal productInternal;
                if (!oldOrderProducts.TryGetValue(serverDetail.ProductCode.ToUpperInvariantSmart(), out productInternal))
                {
                    throw new InvalidOperationException(String.Format("Invalid ProductCode: {0}.", serverDetail.ProductCode));
                }

                var parentCategoryCodes = new List<string>();
                foreach (var categoryID in readModelInterface.UserSupCategories[productInternal.ProductCategoryID])
                {
                    parentCategoryCodes.Add(readModelInterface.UserProductCategories[categoryID].ProductCategoryCodeCI);
                }

                var isLocked = catalogRules.Any(rule => rule.Locked
                        && (!String.IsNullOrWhiteSpace(rule.ProductACode) && rule.ProductACode.ToUpperInvariantSmart() == serverDetail.ProductCode.ToUpperInvariantSmart()
                            || !String.IsNullOrWhiteSpace(rule.CategoryACode) && (productInternal.ProductCategory.ProductCategoryCodeCI == rule.CategoryACode.ToUpperInvariantSmart()
                                || parentCategoryCodes.Contains(rule.CategoryACode.ToUpperInvariantSmart()))));

                if (isLocked)
                {
                    lockedOrderProducts.Add(serverDetail);
                }
            }

            var missingAddons = lockedOrderProducts
                .Where(product => !order.OrderElements.Any(element => element.ProductCodeCI == product.ProductCode.ToUpperInvariantSmart()))
                .Select(product => product.ProductCode)
                .ToList();

            if (missingAddons.Count > 0)
            {
                throw new LockedAddonException("Locked addons cannot be removed",
                    missingAddons.Select(missingAddon => new KeyValuePair<int, string>(0, missingAddon)).ToList());
            }

            var lockedAddons = lockedOrderProducts
                .Where(product => order.OrderElements.Any(element => element.ProductCodeCI == product.ProductCode.ToUpperInvariantSmart() && element.Quantity != product.Quantity))
                .ToDictionary(lockedAddon => order.OrderElements.First(element => element.ProductCodeCI == lockedAddon.ProductCode.ToUpperInvariantSmart()).ElementNumber, lockedAddon => lockedAddon.ProductCode);

            if (lockedAddons.Count > 0)
            {
                throw new LockedAddonException("Locked addons cannot be modified",
                    lockedAddons.Select(lockedAddon => new KeyValuePair<int, string>(lockedAddon.Key, lockedAddon.Value)).ToList());
            }
        }
    }

    public class LockedAddonException : ApplicationException
    {
        private List<KeyValuePair<int, string>> lockedAddons = new List<KeyValuePair<int, string>>();

        public List<KeyValuePair<int, string>> LockedAddons
        {
            get
            {
                return lockedAddons;
            }
        }

        public LockedAddonException(string message, List<KeyValuePair<int, string>> lockedAddons)
            : base(message)
        {
            this.lockedAddons = lockedAddons;
        }
    }
}