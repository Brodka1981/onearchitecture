using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Common.ServiceOrder
{
    public class ServiceOrderContents
    {
        public ContentProduct FiberProduct { get; set; }
        public ContentProduct RouterProduct { get; set; }
        public List<ContentProduct> AdditionalServiceProducts { get; set; }
        public List<ContentProduct> OneTimeExtraCostProducts { get; set; }
        public List<ContentProduct> RecurringExtraCostProducts { get; set; }

        public class ContentProduct
        {
            public static ContentProduct Create(string productCode, string priceListCode) => !string.IsNullOrWhiteSpace(productCode) ? new ContentProduct(productCode, priceListCode) : null;

            private ContentProduct(string productCode, string priceListCode)
            {
                ProductCode = productCode;
                PriceListCode = priceListCode;
            }

            public string ProductCode { get; }
            public string PriceListCode { get; set; }

            public ServiceOrderItem ToServiceOrderItem(Func<string, ReadModel.Catalog> priceListCatalogResolver, List<string> relatedProductCodes, ReadModel.Enums.PricingType pricingType)
            {
                ReadModel.Catalog catalog = priceListCatalogResolver(PriceListCode);
                var orderHelper = new CatalogOrderHelper(catalog);

                ReadModel.BaseCatalogProduct catalogProduct = catalog.Products.Single(product => product.ProductCode == ProductCode);

                var serviceOrderItem = new ServiceOrderItem
                {
                    Product = catalogProduct,
                    Catalog = catalog,
                    PricingType = pricingType,
                    Price = orderHelper.GetProductPrice(ProductCode, relatedProductCodes, pricingType)
                };

                if (pricingType == ReadModel.Enums.PricingType.FirstPurchase)
                {
                    decimal? extraOneTimePrice = orderHelper.TryGetProductPrice(ProductCode, relatedProductCodes, ReadModel.Enums.PricingType.Activation);
                    if (extraOneTimePrice.HasValue)
                    {
                        serviceOrderItem.ExtraOrderItems.Add(new ServiceOrderItem
                        {
                            Product = catalogProduct,
                            Catalog = catalog,
                            PricingType = ReadModel.Enums.PricingType.Activation,
                            Price = extraOneTimePrice.Value,
                            RelatedOrderItem = serviceOrderItem
                        });
                    }
                }

                return serviceOrderItem;
            }
        }

        public static ServiceOrderContents FromService(ReadModel.FiberService service, List<ReadModel.FiberServiceAdditionalService> billableAdditionalServices, List<ReadModel.FiberServiceAppliedExtraCost> billableExtraCosts) => new ServiceOrderContents
        {
            FiberProduct = ContentProduct.Create(service.FiberServiceTypeCode, service.PriceListCode),
            RouterProduct = ContentProduct.Create(service.RouterTypeCode, service.PriceListCode),
            AdditionalServiceProducts = billableAdditionalServices.Select(additionalService => ContentProduct.Create(additionalService.ProductCode, !string.IsNullOrWhiteSpace(additionalService.PriceListCode) ? additionalService.PriceListCode : service.PriceListCode)).ToList(),
            OneTimeExtraCostProducts = null,
            RecurringExtraCostProducts = billableExtraCosts.Select(extraCost => ContentProduct.Create(extraCost.ProductCode, service.PriceListCode)).ToList()
        };

        public static ServiceOrderContents FromConnectivityOrder(DTO.ConnectivityOrder order) => new ServiceOrderContents
        {
            FiberProduct = ContentProduct.Create(order.ProductCode, order.PriceListCode),
            RouterProduct = ContentProduct.Create(order.RouterProductCode, order.PriceListCode),
            AdditionalServiceProducts = order.AdditionalServiceProductCodes?.Select(productCode => ContentProduct.Create(productCode, order.PriceListCode)).ToList(),
            OneTimeExtraCostProducts = order.OneTimeExtraCostProductCodes?.Select(productCode => ContentProduct.Create(productCode, order.PriceListCode)).ToList(),
            RecurringExtraCostProducts = order.RecurringExtraCostProductCodes?.Select(productCode => ContentProduct.Create(productCode, order.PriceListCode)).ToList()
        };

        public List<ContentProduct> ToContainedProductList() => (new[] { FiberProduct, RouterProduct })
            .Concat(AdditionalServiceProducts ?? new List<ContentProduct>())
            .Concat(OneTimeExtraCostProducts ?? new List<ContentProduct>())
            .Concat(RecurringExtraCostProducts ?? new List<ContentProduct>())
            .Where(product => product != null)
            .ToList();

        public List<string> ToProductCodeList() => ToContainedProductList().Select(product => product.ProductCode).ToList();

        public void ChangePriceList(string priceListCode)
        {
            foreach (ContentProduct containedProduct in ToContainedProductList())
            {
                containedProduct.PriceListCode = priceListCode;
            }
        }

        public List<ServiceOrderItem> ToFirstPurchaseItems(Func<string, ReadModel.Catalog> priceListCatalogResolver)
        {
            List<string> productCodesInOrder = ToProductCodeList();

            var serviceOrderItems = new List<ServiceOrderItem>
            {
                FiberProduct.ToServiceOrderItem(priceListCatalogResolver, productCodesInOrder, ReadModel.Enums.PricingType.FirstPurchase)
            };

            if (RouterProduct != null)
            {
                serviceOrderItems.Add(RouterProduct.ToServiceOrderItem(priceListCatalogResolver, productCodesInOrder, ReadModel.Enums.PricingType.FirstPurchase));
            }

            if (AdditionalServiceProducts != null)
            {
                serviceOrderItems.AddRange(AdditionalServiceProducts.Select(additionalServiceProduct => additionalServiceProduct.ToServiceOrderItem(priceListCatalogResolver, productCodesInOrder, ReadModel.Enums.PricingType.FirstPurchase)));
            }

            if (OneTimeExtraCostProducts != null)
            {
                serviceOrderItems.AddRange(OneTimeExtraCostProducts.Select(extraCostProduct => extraCostProduct.ToServiceOrderItem(priceListCatalogResolver, productCodesInOrder, ReadModel.Enums.PricingType.Activation)));
            }

            if (RecurringExtraCostProducts != null)
            {
                serviceOrderItems.AddRange(RecurringExtraCostProducts.Select(extraCostProduct => extraCostProduct.ToServiceOrderItem(priceListCatalogResolver, productCodesInOrder, ReadModel.Enums.PricingType.FirstPurchase)));
            }

            List<ServiceOrderItem> extraOrderItems = serviceOrderItems.SelectMany(item => item.ExtraOrderItems).ToList();
            serviceOrderItems.AddRange(extraOrderItems);

            // don't include items with price 0 in the order
            return serviceOrderItems.Where(item => item.Product.ProductCode == FiberProduct.ProductCode || item.Price > 0).ToList();
        }

        public List<ServiceOrderItem> ToRenewItems(Func<string, ReadModel.Catalog> priceListCatalogResolver)
        {
            List<string> productCodesInOrder = ToProductCodeList();

            var serviceOrderItems = new List<ServiceOrderItem>
            {
                FiberProduct.ToServiceOrderItem(priceListCatalogResolver, productCodesInOrder, ReadModel.Enums.PricingType.Renew)
            };

            if (RouterProduct != null)
            {
                serviceOrderItems.Add(RouterProduct.ToServiceOrderItem(priceListCatalogResolver, productCodesInOrder, ReadModel.Enums.PricingType.Renew));
            }

            if (AdditionalServiceProducts != null)
            {
                serviceOrderItems.AddRange(AdditionalServiceProducts.Select(additionalServiceProduct => additionalServiceProduct.ToServiceOrderItem(priceListCatalogResolver, productCodesInOrder, ReadModel.Enums.PricingType.Renew)));
            }

            if (RecurringExtraCostProducts != null)
            {
                serviceOrderItems.AddRange(RecurringExtraCostProducts.Select(extraCostProduct => extraCostProduct.ToServiceOrderItem(priceListCatalogResolver, productCodesInOrder, ReadModel.Enums.PricingType.Renew)));
            }

            // don't include items with price 0 in the order
            return serviceOrderItems.Where(item => item.Product.ProductCode == FiberProduct.ProductCode || item.Price > 0).ToList();
        }

        public void Remove(string productCode)
        {
            if (FiberProduct?.ProductCode == productCode)
            {
                FiberProduct = null;
            }

            if (RouterProduct?.ProductCode == productCode)
            {
                RouterProduct = null;
            }

            AdditionalServiceProducts?.RemoveAll(product => product.ProductCode == productCode);
            OneTimeExtraCostProducts?.RemoveAll(product => product.ProductCode == productCode);
            RecurringExtraCostProducts?.RemoveAll(product => product.ProductCode == productCode);
        }
    }

    public class ServiceOrderItem
    {
        public ReadModel.BaseCatalogProduct Product { get; set; }
        public ReadModel.Catalog Catalog { get; set; }
        public decimal Price { get; set; }
        public ReadModel.Enums.PricingType PricingType { get; set; }
        public bool IsOneTime => PricingType == ReadModel.Enums.PricingType.Activation;

        public List<ServiceOrderItem> ExtraOrderItems { get; } = new List<ServiceOrderItem>();
        public ServiceOrderItem RelatedOrderItem { get; set; }

        private int? articleId;
        public int ArticleId
        {
            get
            {
                if (!articleId.HasValue) throw new InvalidOperationException("ArticleId value is optional. If you need it, you need to call SetArticleId first.");
                return articleId.Value;
            }
        }

        public void SetArticleId(COMM_ReadModelInterface commReadModelInterface)
        {
            articleId = IsOneTime && RelatedOrderItem != null
                ? commReadModelInterface.GetTechnorailActivationArticleIdByCommSysProductCode(Product.ProductCode)
                : commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(Product.ProductCode);

            if (!articleId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ARTICLEID_MAPPING_NOT_FOUND.AddPar(Product.ProductCode));
            }
        }
    }
}