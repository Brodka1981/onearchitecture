using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Common.ServiceOrder
{
    public class ServiceOrderContentsValidator
    {
        private readonly List<ServiceOrderItem> serviceOrderItems;

        public ServiceOrderContentsValidator(List<ServiceOrderItem> serviceOrderItems)
        {
            this.serviceOrderItems = serviceOrderItems;
        }

        public void ValidateBundlingDiscounts(ServiceOrderDiscountMatcher discountMatcher, List<ReadModel.FiberServiceDiscountType> discountTypes)
        {
            if (serviceOrderItems.Count == 0) return;
            ReadModel.Catalog catalog = serviceOrderItems[0].Catalog;

            List<ReadModel.Discount> bundlingDiscounts = discountMatcher.GetFirstPurchaseBundlingDiscounts(catalog, discountTypes);

            List<ReadModel.BaseCatalogProduct> bundledProducts = bundlingDiscounts
                .Select(discount => catalog.Products.SingleOrDefault(product => product.ProductCode == discount.ProductCode))
                .Where(product => product != null)
                .ToList();

            if (bundledProducts.Count == 0 || bundledProducts.All(product => serviceOrderItems.Any(item => item.Product.ProductCode == product.ProductCode))) return;

            if (bundledProducts.Any(IsExtraDownloadProduct) && !serviceOrderItems.Any(item => IsExtraDownloadProduct(item.Product)))
            {
                // exact extra download product included by the bundling discount doesn't need to be present in the order
                // but in such case another extra download product must be present (1:1 substitution/upgrade)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_PRODUCTMISSING.AddPar("FIBER_BANDWIDTH"));
            }
        }

        private static bool IsExtraDownloadProduct(ReadModel.BaseCatalogProduct product) => product.CategoryCode == "FIBER_BANDWIDTH" && IsProductCharacteristicPresent(product, "EXTRA_DOWNLOAD");

        private static bool IsProductCharacteristicPresent(ReadModel.BaseCatalogProduct product, string flag)
        {
            return product.ProductFeatures?.FirstOrDefault(feature => feature.ProductFeatureCode == "FIBER_CHARACTERISTICS")?.Value?
                .Split(';')
                .Select(value => value.Trim())
                .Where(value => !string.IsNullOrEmpty(value))
                .Contains(flag, StringComparer.InvariantCultureIgnoreCase) ?? false;
        }
    }
}