using Aruba.Business.DTO.ExternalServices;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.AUTH;
using Aruba.Business.ReadModel.COMM;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Common.Extensions.Helpers;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel.Cache;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Provisioning.Gateway.DNSLookup;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;
using DTOEnums = Aruba.Business.DTO.Enums;
using AddebitiService = Aruba.ServiceReferences.AddebitiService;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace Aruba.Interfaces.ReadModel
{
    public class COMM_ReadModelInterface : ModelInterfaceBase, IConventionReadModelInterface
    {
        private ArubaCommSysReadDAL dal = new ArubaCommSysReadDAL();
        private ArubaConfigReadDAL configDal = new ArubaConfigReadDAL();
        private ArubaDeliveryReadDAL deliverDal = new ArubaDeliveryReadDAL();
        private ArubaTechnorailDAL technorailDal = new ArubaTechnorailDAL();
        private static List<ArubaVatRate> ArubaVatRates = null;
        private static Object lockInsVatRates = new Object();
        private static Object lockInsVatRate = new Object();

        private static Object lockGetMyDatacenterBaseConfiguration = new Object();
        private static List<MyDatacenterBaseConfiguration> _myDatacenterBaseConfigurations = null;

        public COMM_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public List<ProductPrevisioningParameters> GetAllProductsProvisioningParameters(string productCode = null)
        {
            /*var ProvisioningParameters = deliverDal.Context.GetAllProvisioningParameters().Select(p => new ProvisioningParameterInternal
            {
                ProvisioningTypeID = p.PrevisioningTypeID,
                ParameterTypeID = p.ParameterTypeID,
                ParameterName = p.ParameterName,
                IsUserSpecified = p.IsUserSpecified,
                UnitOfMeasureID = p.UoMID,
                CopyEverywhere = p.CopyEverywhere,
                IsDescriptive = p.IsDescriptive,
                IsMandatory = p.IsMandatory,
                ParameterTypeName = p.ParameterTypeName
            }).ToList();

            return dal.Context.GetAllProductProvisioningTypes(productCode).Select(p => new ProductPrevisioningParameters()
            {
                ProductCode = p.ProductCode,
                ProvisioningParameters = ProvisioningParameters.Where(a => a.ProvisioningTypeID == p.PrevisioningTypeID).ToList()
            }).ToList();*/

            // HACK to avoid to deploy ArubaDelivery
            return new List<ProductPrevisioningParameters>();
        }

        public List<CatalogProductInfo> GetCatalogProductInfos(string categoryCode = null, string companyCode = null)
        {
            return dal.Context.GetCatalogProducts(categoryCode, companyCode).Select(p => new CatalogProductInfo()
            {
                CategoryCode = p.ProductCategoryCode,
                ProductCode = p.ProductCode,
                ProductDisplayName = p.DisplayName,
                ProductName = p.ProductName,
                VatRate = new VatRate() { Rate = p.Rate.Value, VatRateID = p.VatRateID.Value }
            }).ToList();
        }

        public List<ProductCategory> GetCategoryTree(string categoryCode)
        {
            return dal.Context.GetCategoriesTree(categoryCode).Select(cat => new ProductCategory()
            {
                ProductCategoryID = cat.ProductCategoryID,
                ProductCategoryCode = cat.ProductCategoryCode,
                Name = cat.Name
            }).ToList();
        }

        public List<CatalogRule> GetCatalogRules(string brandCode)
        {
            return dal.Context.GetAllCatalogRules(brandCode).Select(catalog => new CatalogRule()
            {
                BrandCode = catalog.BrandCode,
                CatalogRuleID = catalog.CatalogRuleID,
                CatalogRuleTypeID = catalog.CatalogRuleTypeID,
                MaxQuantity = catalog.MaxQuantity,
                MinQuantity = catalog.MinQuantity,
                ProductAID = catalog.ProductAID,
                ProductBID = catalog.ProductBID,
                ProductCategoryAID = catalog.ProductCategoryAID,
                ProductCategoryBID = catalog.ProductCategoryBID
            }).ToList();
        }

        public string GetProductCategoryCode(string productCode, string brandCode)
        {
            InitializeCatalogData(brandCode, null);
            var prod = UserProducts.Values.FirstOrDefault(p => p.ProductCode == productCode);
            if (prod != null)
            {
                return prod.ProductCategory.ProductCategoryCode;
            }
            return null;
        }

        #region GetCatalog methods

        private CatalogProduct GetCatalogProduct(ProductInternal product, string priceListCode)
        {
            var newCatalogProduct = new CatalogProduct();
            newCatalogProduct.ProductName = product.ProductName;
            newCatalogProduct.ProductCode = product.ProductCode;
            newCatalogProduct.ProductDisplayName = product.DisplayName;
            newCatalogProduct.MinQuantity = product.MinQuantity;
            newCatalogProduct.MaxQuantity = product.MaxQuantity;
            newCatalogProduct.CategoryCode = product.ProductCategory.ProductCategoryCode;
            newCatalogProduct.ProductPricings = new List<ProductPricing>();

            newCatalogProduct.VatRate = new VatRate
            {
                Rate = product.VatRate,
                VatRateID = product.VatRateID
            };

            var priceListElements = allPriceListElements.Values.Where(element => element.PriceListCode == priceListCode && element.ProductID == product.ProductID && ((!element.ValidityEndUtc.HasValue || element.ValidityEndUtc.Value > DateTime.UtcNow) || product.ProductCode.StartsWith("OF-")));

            if (priceListElements.Any())
            {
                newCatalogProduct.ProductPricings = priceListElements.Select(p => new ProductPricing()
                {
                    DurationPeriods = p.DurationPeriods,
                    PeriodTypeID = p.PeriodTypeID,
                    Price = p.Price,
                    PriceListElementID = p.PriceListElementID,
                    PricingTypeID = p.PricingTypeID,
                    StatusID = p.StatusID,
                    PriceListCode = p.PriceListCode,
                    ValidityBeginUtc = p.ValidityBeginUtc,
                    ValidityEndUtc = p.ValidityEndUtc,
                    MaxDurationPeriods = p.MaxDurationPeriods
                }).ToList();
            }

            newCatalogProduct.ProvisioningTypes = new List<ProvisioningType>();

            var productProvisioningTypes = ProductProvisioningTypesCache.Where(type => type.ProductID == product.ProductID);
            foreach (var productProvisioningType in productProvisioningTypes)
            {
                var newProvisioningType = new ProvisioningType
                {
                    Description = Enum.GetName(typeof(Aruba.Provisioning.Gateway.ProvisioningType), productProvisioningType.ProvisioningTypeID),
                    ProvisioningTypeID = productProvisioningType.ProvisioningTypeID,
                    ProvisioningParameters = new List<ProvisioningParameter>()
                };

                var provisioningParameters = ProvisioningParametersCache.Where(parameter => parameter.IsUserSpecified && parameter.ProvisioningTypeID == productProvisioningType.ProvisioningTypeID);
                foreach (var provisioningParameter in provisioningParameters)
                {
                    newProvisioningType.ProvisioningParameters.Add(new ProvisioningParameter()
                    {
                        ParameterName = provisioningParameter.ParameterName,
                        ParameterTypeID = provisioningParameter.ProvisioningTypeID
                    });
                }

                newCatalogProduct.ProvisioningTypes.Add(newProvisioningType);
            }

            return newCatalogProduct;
        }

        //private void GetAddons(CatalogAdditionalProduct addon, ProductInternal addonInternal)
        //{
        //    addon.Addons = new List<CatalogAdditionalProduct>();

        //    foreach (var rule in GetCatalogRules(addonInternal, CatalogRuleType.Addon))
        //    {
        //        var innerAddon = rule.ProductA;
        //        var addonCatalogProduct = GetCatalogProduct(innerAddon);

        //        var catalogAdditionalProduct = new CatalogAdditionalProduct
        //        {
        //            Addons = new List<CatalogAdditionalProduct>(),
        //            IncompatibleProductIDs = new List<string>(),
        //            MaxQuantity = addonCatalogProduct.MaxQuantity,
        //            MinQuantity = addonCatalogProduct.MinQuantity,
        //            ProductCode = addonCatalogProduct.ProductCode,
        //            ProductName = addonCatalogProduct.ProductName,
        //            ProductDisplayName = addonCatalogProduct.ProductDisplayName,
        //            ProvisioningTypes = addonCatalogProduct.ProvisioningTypes,
        //            VatRate = new VatRate()
        //            {
        //                Rate = addonCatalogProduct.VatRate.Rate,
        //                VatRateID = addonCatalogProduct.VatRate.VatRateID
        //            }
        //        };

        //        var incompatibleProducts = GetCatalogRules(addonInternal, CatalogRuleType.Incompatible);
        //        if (incompatibleProducts != null)
        //        {
        //            catalogAdditionalProduct.IncompatibleProductIDs = new List<string>();
        //            catalogAdditionalProduct.IncompatibleProductIDs = incompatibleProducts.Select(p => p.ProductA.ProductCode).ToList();
        //        }

        //        //if (innerAddon.HasAddons.Value > 0)
        //        GetAddons(catalogAdditionalProduct, innerAddon);

        //        addon.Addons.Add(catalogAdditionalProduct);
        //    }
        //}

        //private void GetAddons(CatalogProduct catalogProduct, ProductInternal catalogProductInternal)
        //{
        //    catalogProduct.Addons = new List<CatalogAdditionalProduct>();

        //    foreach (var rule in GetCatalogRules(catalogProductInternal, CatalogRuleType.Addon))
        //    {
        //        var additionalProduct = rule.ProductA;
        //        var addonCatalogProduct = GetCatalogProduct(additionalProduct);

        //        var catalogAdditionalProduct = new CatalogAdditionalProduct();
        //        catalogAdditionalProduct.IncompatibleProductIDs = new List<string>();
        //        catalogAdditionalProduct.MaxQuantity = addonCatalogProduct.MaxQuantity;
        //        catalogAdditionalProduct.MinQuantity = addonCatalogProduct.MinQuantity;
        //        catalogAdditionalProduct.ProductCode = addonCatalogProduct.ProductCode;
        //        catalogAdditionalProduct.ProductName = addonCatalogProduct.ProductName;
        //        catalogAdditionalProduct.CategoryCode = addonCatalogProduct.CategoryCode;
        //        catalogAdditionalProduct.ProductPricings = addonCatalogProduct.ProductPricings;
        //        catalogAdditionalProduct.ProvisioningTypes = addonCatalogProduct.ProvisioningTypes;
        //        catalogAdditionalProduct.VatRate = new VatRate() { Rate = additionalProduct.VatRate, VatRateID = additionalProduct.VatRateID };

        //        var incompatibleProducts = GetCatalogRules(additionalProduct, CatalogRuleType.Incompatible);
        //        if (incompatibleProducts != null)
        //            catalogAdditionalProduct.IncompatibleProductIDs = incompatibleProducts.Select(p => p.ProductA.ProductCode).ToList();

        //        //if (additionalProduct.HasAddons.Value > 0)
        //        GetAddons(catalogAdditionalProduct, additionalProduct);

        //        catalogProduct.Addons.Add(catalogAdditionalProduct);
        //    }
        //}

        public List<ProductInfo> GetProductsOfCompany()
        {
            return dal.Context.GetProductsOfCompany(UserContext.CompanyID).Select(prod => new ProductInfo()
            {
                ProductID = prod.ProductID,
                ProductCode = prod.ProductCode,
                ProductName = prod.ProductName,
                CompanyID = prod.CompanyID,
                VatRateID = prod.VatRateID,
                Rate = prod.Rate,
                ProductCategoryCode = prod.ProductCategoryCode,
                ProductCategoryName = prod.ProductCategoryName
            }).ToList();
        }

        #region Helpers for GetCatalog

        private static DateTime? globalCacheLogger = new DateTime();
        private static Dictionary<string, DateTime> cacheLogger = new Dictionary<string, DateTime>();

        // locks
        private static object productsCacheLock = new object();

        private static object catalogRulesCacheLock = new object();
        private static object productCategoriesCacheLock = new object();
        private static object productProvisioningTypesCacheLock = new object();
        private static object provisioningParametersCacheLock = new object();
        private static object brandsCacheLock = new object();
        private static object productFeaturesCacheLock = new object();
        private static object productVariantsCacheLock = new object();
        private static object technorailProductIDToArticleIDMappingsCacheLock = new object();
        private static object technorailArticleIDToProductIDMappingsCacheLock = new object();
        private static object technorailProductIDToArticleIDInDedicatedServerMappingsCacheLock = new object();
        private static object technorailArticleIDToProductIDInDedicatedServerMappingsCacheLock = new object();
        private static object technorailProductIDToArticleIDInManagedServerMappingsCacheLock = new object();
        private static object technorailArticleIDToProductIDInManagedServerMappingsCacheLock = new object();
        private static object technorailProductIDToArticleIDInWebMatrixMappingsCacheLock = new object();
        private static object technorailArticleIDToProductIDInWebMatrixMappingsCacheLock = new object();
        private static object technorailProductIDToArticleIDCorrelationMappingsCacheLock = new object();
        private static object technorailArticleIDToProductIDCorrelationMappingsCacheLock = new object();
        private static object technorailProductIDToArticleIDBundleMappingsCacheLock = new object();
        private static object technorailArticleIDToProductIDBundleMappingsCacheLock = new object();
        private static object technorailProductIDToElementTypeMappingsCacheLock = new object();

        private static Dictionary<string, List<Discount>> allDiscounts = new Dictionary<string, List<Discount>>();
        private static Dictionary<string, List<PriceListInfo>> allPriceLists = new Dictionary<string, List<PriceListInfo>>();
        private static List<CustomPriceListInfo> allCustomPriceLists = new List<CustomPriceListInfo>();

        private static Dictionary<int, ProductInternal> allProductsDic = new Dictionary<int, ProductInternal>();
        private static Dictionary<string, List<CatalogRuleInternal>> allCatalogRules = new Dictionary<string, List<CatalogRuleInternal>>();
        private static Dictionary<int, ProductCategoryInternal> allProductCategoriesDic = new Dictionary<int, ProductCategoryInternal>();
        private static List<ProductProvisioningTypeInternal> allProductProvisioningTypes = new List<ProductProvisioningTypeInternal>();
        private static List<ProvisioningParameterInternal> allProvisioningParameters = new List<ProvisioningParameterInternal>();
        private static Dictionary<string, string> allBrands = new Dictionary<string, string>();
        private static Dictionary<int, ProductFeatureInternal> allProductFeatures = new Dictionary<int, ProductFeatureInternal>();
        private static Dictionary<int, ProductVariantInternal> allProductVariants = new Dictionary<int, ProductVariantInternal>();

        private static Dictionary<int, int> allTechnorailProductIDToArticleIDMappings = new Dictionary<int, int>();
        private static Dictionary<int, int> allTechnorailArticleIDToProductIDMappings = new Dictionary<int, int>();

        private static Dictionary<int, int> allTechnorailProductIDToArticleIDInDedicatedServerMappings = new Dictionary<int, int>();
        private static Dictionary<int, int> allTechnorailArticleIDToProductIDInDedicatedServerMappings = new Dictionary<int, int>();

        private static Dictionary<int, int> allTechnorailProductIDToArticleIDInManagedServerMappings = new Dictionary<int, int>();
        private static Dictionary<int, int> allTechnorailArticleIDToProductIDInManagedServerMappings = new Dictionary<int, int>();

        private static Dictionary<int, int> allTechnorailProductIDToArticleIDInWebMatrixMappings = new Dictionary<int, int>();
        private static Dictionary<int, int> allTechnorailArticleIDToProductIDInWebMatrixMappings = new Dictionary<int, int>();

        private static Dictionary<ProductTechnorailCorrelationMappingSelector, int> allTechnorailProductIDToArticleIDCorrelationMappings = new Dictionary<ProductTechnorailCorrelationMappingSelector, int>();
        private static Dictionary<ProductTechnorailCorrelationMappingSelector, List<ProductTechnorailMappingPair>> allTechnorailArticleIDToProductIDCorrelationMappings = new Dictionary<ProductTechnorailCorrelationMappingSelector, List<ProductTechnorailMappingPair>>();

        private static Dictionary<ProductTechnorailCorrelationMappingSelector, int> allTechnorailProductIDToArticleIDBundleMappings = new Dictionary<ProductTechnorailCorrelationMappingSelector, int>();
        private static Dictionary<ProductTechnorailCorrelationMappingSelector, List<ProductTechnorailMappingPair>> allTechnorailArticleIDToProductIDBundleMappings = new Dictionary<ProductTechnorailCorrelationMappingSelector, List<ProductTechnorailMappingPair>>();

        private static Dictionary<int, OrderElementType> allTechnorailProductIDToElementTypeMappings = new Dictionary<int, OrderElementType>();

        public Dictionary<int, ProductInternal> UserProducts { get; set; }
        public Dictionary<int, ProductCategoryInternal> UserProductCategories { get; set; }
        public Dictionary<int, List<int>> UserSubCategories { get; set; }
        public Dictionary<int, List<int>> UserSupCategories { get; set; }
        public List<CatalogRuleInternal> UserCatalogRules { get; set; }
        public List<CatalogRuleInternal> UserResolvedCatalogRules { get; set; }

        public static Dictionary<int, ProductInternal> ProductsCache
        {
            get
            {
                lock (productsCacheLock)
                {
                    return allProductsDic;
                }
            }
            set
            {
                lock (productsCacheLock)
                {
                    allProductsDic = value;
                }
            }
        }

        public static Dictionary<string, List<CatalogRuleInternal>> CatalogRulesCache
        {
            get
            {
                lock (catalogRulesCacheLock)
                {
                    return allCatalogRules;
                }
            }
            set
            {
                lock (catalogRulesCacheLock)
                {
                    allCatalogRules = value;
                }
            }
        }

        public static Dictionary<int, ProductCategoryInternal> ProductCategoriesCache
        {
            get
            {
                lock (productCategoriesCacheLock)
                {
                    return allProductCategoriesDic;
                }
            }
            set
            {
                lock (productCategoriesCacheLock)
                {
                    allProductCategoriesDic = value;
                }
            }
        }

        public static List<ProductProvisioningTypeInternal> ProductProvisioningTypesCache
        {
            get
            {
                lock (productProvisioningTypesCacheLock)
                {
                    return allProductProvisioningTypes;
                }
            }
            set
            {
                lock (productProvisioningTypesCacheLock)
                {
                    allProductProvisioningTypes = value;
                }
            }
        }

        public static List<ProvisioningParameterInternal> ProvisioningParametersCache
        {
            get
            {
                lock (provisioningParametersCacheLock)
                {
                    return allProvisioningParameters;
                }
            }
            set
            {
                lock (provisioningParametersCacheLock)
                {
                    allProvisioningParameters = value;
                }
            }
        }

        public static Dictionary<string, string> BrandsCache
        {
            get
            {
                lock (brandsCacheLock)
                {
                    return allBrands;
                }
            }
            set
            {
                lock (brandsCacheLock)
                {
                    allBrands = value;
                }
            }
        }

        public static Dictionary<int, ProductFeatureInternal> ProductFeaturesCache
        {
            get
            {
                lock (productFeaturesCacheLock)
                {
                    return allProductFeatures;
                }
            }
            set
            {
                lock (productFeaturesCacheLock)
                {
                    allProductFeatures = value;
                }
            }
        }

        public static Dictionary<int, ProductVariantInternal> ProductVariantsCache
        {
            get
            {
                lock (productVariantsCacheLock)
                {
                    return allProductVariants;
                }
            }
            set
            {
                lock (productVariantsCacheLock)
                {
                    allProductVariants = value;
                }
            }
        }

        public static Dictionary<int, int> TechnorailProductIDToArticleIDMappingsCache
        {
            get
            {
                lock (technorailProductIDToArticleIDMappingsCacheLock)
                {
                    return allTechnorailProductIDToArticleIDMappings;
                }
            }
            set
            {
                lock (technorailProductIDToArticleIDMappingsCacheLock)
                {
                    allTechnorailProductIDToArticleIDMappings = value;
                }
            }
        }

        public static Dictionary<int, int> TechnorailArticleIDToProductIDMappingsCache
        {
            get
            {
                lock (technorailArticleIDToProductIDMappingsCacheLock)
                {
                    return allTechnorailArticleIDToProductIDMappings;
                }
            }
            set
            {
                lock (technorailArticleIDToProductIDMappingsCacheLock)
                {
                    allTechnorailArticleIDToProductIDMappings = value;
                }
            }
        }

        public static Dictionary<int, int> TechnorailProductIDToArticleIDInDedicatedServerMappingsCache
        {
            get
            {
                lock (technorailProductIDToArticleIDInDedicatedServerMappingsCacheLock)
                {
                    return allTechnorailProductIDToArticleIDInDedicatedServerMappings;
                }
            }
            set
            {
                lock (technorailProductIDToArticleIDInDedicatedServerMappingsCacheLock)
                {
                    allTechnorailProductIDToArticleIDInDedicatedServerMappings = value;
                }
            }
        }

        public static Dictionary<int, int> TechnorailArticleIDToProductIDInDedicatedServerMappingsCache
        {
            get
            {
                lock (technorailArticleIDToProductIDInDedicatedServerMappingsCacheLock)
                {
                    return allTechnorailArticleIDToProductIDInDedicatedServerMappings;
                }
            }
            set
            {
                lock (technorailArticleIDToProductIDInDedicatedServerMappingsCacheLock)
                {
                    allTechnorailArticleIDToProductIDInDedicatedServerMappings = value;
                }
            }
        }

        public static Dictionary<int, int> TechnorailProductIDToArticleIDInManagedServerMappingsCache
        {
            get
            {
                lock (technorailProductIDToArticleIDInManagedServerMappingsCacheLock)
                {
                    return allTechnorailProductIDToArticleIDInManagedServerMappings;
                }
            }
            set
            {
                lock (technorailProductIDToArticleIDInManagedServerMappingsCacheLock)
                {
                    allTechnorailProductIDToArticleIDInManagedServerMappings = value;
                }
            }
        }

        public static Dictionary<int, int> TechnorailArticleIDToProductIDInManagedServerMappingsCache
        {
            get
            {
                lock (technorailArticleIDToProductIDInManagedServerMappingsCacheLock)
                {
                    return allTechnorailArticleIDToProductIDInManagedServerMappings;
                }
            }
            set
            {
                lock (technorailArticleIDToProductIDInManagedServerMappingsCacheLock)
                {
                    allTechnorailArticleIDToProductIDInManagedServerMappings = value;
                }
            }
        }

        public static Dictionary<int, int> TechnorailProductIDToArticleIDInWebMatrixMappingsCache
        {
            get
            {
                lock (technorailProductIDToArticleIDInWebMatrixMappingsCacheLock)
                {
                    return allTechnorailProductIDToArticleIDInWebMatrixMappings;
                }
            }
            set
            {
                lock (technorailProductIDToArticleIDInWebMatrixMappingsCacheLock)
                {
                    allTechnorailProductIDToArticleIDInWebMatrixMappings = value;
                }
            }
        }

        public static Dictionary<int, int> TechnorailArticleIDToProductIDInWebMatrixMappingsCache
        {
            get
            {
                lock (technorailArticleIDToProductIDInWebMatrixMappingsCacheLock)
                {
                    return allTechnorailArticleIDToProductIDInWebMatrixMappings;
                }
            }
            set
            {
                lock (technorailArticleIDToProductIDInWebMatrixMappingsCacheLock)
                {
                    allTechnorailArticleIDToProductIDInWebMatrixMappings = value;
                }
            }
        }

        public static Dictionary<ProductTechnorailCorrelationMappingSelector, int> TechnorailProductIDToArticleIDCorrelationMappingsCache
        {
            get
            {
                lock (technorailProductIDToArticleIDCorrelationMappingsCacheLock)
                {
                    return allTechnorailProductIDToArticleIDCorrelationMappings;
                }
            }
            set
            {
                lock (technorailProductIDToArticleIDCorrelationMappingsCacheLock)
                {
                    allTechnorailProductIDToArticleIDCorrelationMappings = value;
                }
            }
        }

        public static Dictionary<ProductTechnorailCorrelationMappingSelector, List<ProductTechnorailMappingPair>> TechnorailArticleIDToProductIDCorrelationMappingsCache
        {
            get
            {
                lock (technorailArticleIDToProductIDCorrelationMappingsCacheLock)
                {
                    return allTechnorailArticleIDToProductIDCorrelationMappings;
                }
            }
            set
            {
                lock (technorailArticleIDToProductIDCorrelationMappingsCacheLock)
                {
                    allTechnorailArticleIDToProductIDCorrelationMappings = value;
                }
            }
        }

        public static Dictionary<ProductTechnorailCorrelationMappingSelector, int> TechnorailProductIDToArticleIDBundleMappingsCache
        {
            get
            {
                lock (technorailProductIDToArticleIDBundleMappingsCacheLock)
                {
                    return allTechnorailProductIDToArticleIDBundleMappings;
                }
            }
            set
            {
                lock (technorailProductIDToArticleIDBundleMappingsCacheLock)
                {
                    allTechnorailProductIDToArticleIDBundleMappings = value;
                }
            }
        }

        public static Dictionary<ProductTechnorailCorrelationMappingSelector, List<ProductTechnorailMappingPair>> TechnorailArticleIDToProductIDBundleMappingsCache
        {
            get
            {
                lock (technorailArticleIDToProductIDBundleMappingsCacheLock)
                {
                    return allTechnorailArticleIDToProductIDBundleMappings;
                }
            }
            set
            {
                lock (technorailArticleIDToProductIDBundleMappingsCacheLock)
                {
                    allTechnorailArticleIDToProductIDBundleMappings = value;
                }
            }
        }

        public static Dictionary<int, OrderElementType> TechnorailProductIDToElementTypeMappingsCache
        {
            get
            {
                lock (technorailProductIDToElementTypeMappingsCacheLock)
                {
                    return allTechnorailProductIDToElementTypeMappings;
                }
            }
            set
            {
                lock (technorailProductIDToElementTypeMappingsCacheLock)
                {
                    allTechnorailProductIDToElementTypeMappings = value;
                }
            }
        }

        private Dictionary<int, PriceListElementInternal> allPriceListElements = new Dictionary<int, PriceListElementInternal>();

        private void GetAllProducts()
        {
            ProductsCache = dal.Context.GetAllProducts().Select(p => new ProductInternal()
            {
                CompanyCode = p.CompanyCode,
                ProductCode = p.ProductCode,
                VatRateID = p.VatRateID,
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                DisplayName = p.DisplayName,
                ProductCategoryID = p.ProductCategoryID,
                VatRate = p.Rate
            }).ToDictionary(product => product.ProductID);
        }

        private void GetAllProductCategories()
        {
            ProductCategoriesCache = dal.Context.GetAllProductCategories().Select(p => new ProductCategoryInternal()
            {
                CompanyCode = p.CompanyCode != null ? p.CompanyCode.ToUpperInvariant() : null,
                ProductCategoryCode = p.ProductCategoryCode != null ? p.ProductCategoryCode.ToUpperInvariant() : null,
                ProductCategoryID = p.ProductCategoryID,
                ProductCategoryName = p.ProductCategoryName,
                ParentCategoryID = p.ParentCategoryID
            }).ToDictionary(category => category.ProductCategoryID);
        }

        private void GetAllBrandCodes()
        {
            BrandsCache = dal.Context.GetBrandsCode()
                .ToDictionary(brand => brand.BrandCode.ToUpperInvariant(), brand => brand.CompanyCode != null ? brand.CompanyCode.ToUpperInvariant() : null);
        }

        private void InitializeBrandInAllProducts()
        {
            foreach (var product in ProductsCache)
            {
                product.Value.OrderIndexByBrandCode = new Dictionary<string, int?>();
                foreach (var brand in BrandsCache.Keys)
                {
                    product.Value.OrderIndexByBrandCode.Add(brand, null);
                }
            }
        }

        private void InitializeBrandInAllProductCategories()
        {
            foreach (var category in ProductCategoriesCache)
            {
                category.Value.OrderIndexByBrandCode = new Dictionary<string, int?>();
                foreach (var brand in BrandsCache.Keys)
                {
                    category.Value.OrderIndexByBrandCode.Add(brand, null);
                }
            }
        }

        private void GetAllCatalogRules(string brandCode)
        {
            if (!CatalogRulesCache.ContainsKey(brandCode))
                CatalogRulesCache.Add(brandCode, new List<CatalogRuleInternal>());

            CatalogRulesCache[brandCode] = dal.Context.GetAllCatalogRules(brandCode).Select(p => new CatalogRuleInternal()
            {
                BrandCode = p.BrandCode,
                CatalogRuleID = p.CatalogRuleID,
                CatalogRuleTypeID = p.CatalogRuleTypeID,
                MinQuantity = p.MinQuantity,
                MaxQuantity = p.MaxQuantity,
                ProductAID = p.ProductAID,
                ProductBID = p.ProductBID,
                ProductCategoryBID = p.ProductCategoryBID,
                ProductCategoryAID = p.ProductCategoryAID,
                ApplicabilityVerifier = p.ApplicabilityVerifier,
                Locked = p.Locked
            }).ToList();
        }

        private void GetAllProductIndexesForBrand(string brandCode)
        {
            var orderindex = dal.Context.GetProductBrandOrderIndex(brandCode).ToList();
            foreach (var index in orderindex)
            {
                ProductsCache[index.ProductID].OrderIndexByBrandCode[brandCode] = index.Index;
            }
        }

        private void GetAllProductCategoryIndexesForBrand(string brandCode)
        {
            var orderindex = dal.Context.GetProductCategoryBrandOrderIndex(brandCode).ToList();
            foreach (var index in orderindex)
            {
                ProductCategoriesCache[index.ProductCategoryID].OrderIndexByBrandCode[brandCode] = index.Index;
            }
        }

        private void GetAllPriceListElements(string brandCode, string customerCode)
        {
            ObjectParameter CustomerPriceListID = new ObjectParameter("CustomerPriceListID", typeof(int?));
            var pricelistelementsTemp = dal.Context.GetAllPriceListElements(brandCode, customerCode, CustomerPriceListID).Select(element => new PriceListElementInternal
            {
                PriceListElementID = element.PriceListElementID,
                CreatedBy = element.CreatedBy,
                CreatedOnUtc = element.CreatedOnUtc,
                DurationPeriods = element.DurationPeriods,
                MaxDurationPeriods = element.MaxDurationPeriods,
                ModifiedBy = element.ModifiedBy,
                ModifierCallback = element.ModifierCallback,
                ModifyOnUtc = element.ModifyOnUtc,
                PeriodTypeID = element.PeriodTypeID,
                Price = element.Price,
                PriceListID = element.PriceListID,
                PricingTypeID = element.PricingTypeID,
                ProductID = element.ProductID,
                StatusID = element.StatusID,
                PriceListCode = element.PriceListCode,
                ValidityBeginUtc = element.ValidityBeginUtc,
                ValidityEndUtc = element.ValidityEndUtc
            }).ToList();

            if (customerCode != null && CustomerPriceListID.Value != null)
            {
                var priceListElementsGroupedByCount = pricelistelementsTemp
                    .GroupBy(p => new { p.ProductID, p.PricingTypeID })
                    .GroupBy(e => e.Count()).ToList();

                var priceListElementsForCustomer = priceListElementsGroupedByCount.Where(p => p.Key == 2)
                    .SelectMany(x => x.ToList())
                    .SelectMany(x => x.Where(r => r.PriceListID == (int)CustomerPriceListID.Value)).ToList();

                var priceListElementsForBrand = priceListElementsGroupedByCount.Where(p => p.Key == 1)
                    .SelectMany(x => x)
                    .SelectMany(x => x.Select(r => r)).ToList();

                pricelistelementsTemp = priceListElementsForCustomer.Concat(priceListElementsForBrand).ToList();
            }

            allPriceListElements = pricelistelementsTemp.ToDictionary(element => element.PriceListElementID);
        }

        private void GetAllPriceLists()
        {
            allPriceLists = GetPriceLists(null).PriceLists
                .GroupBy(p => p.BrandCode)
                .ToDictionary(p => p.Key.ToUpperInvariant(), p => p.ToList());
        }

        private void GetAllProvisioningParameters()
        {
            // HACK to avoid to deploy
            ProvisioningParametersCache = new List<ProvisioningParameterInternal>();
            /*deliverDal.Context.GetAllProvisioningParameters().Select(parameter => new ProvisioningParameterInternal
        {
            ProvisioningTypeID = parameter.PrevisioningTypeID,
            ParameterTypeID = parameter.ParameterTypeID,
            ParameterName = parameter.ParameterName,
            IsUserSpecified = parameter.IsUserSpecified,
            UnitOfMeasureID = parameter.UoMID,
            CopyEverywhere = parameter.CopyEverywhere
        }).ToList();*/
        }

        private void GetAllProductProvisioningTypes()
        {
            ProductProvisioningTypesCache = dal.Context.GetAllProductProvisioningTypes(null).Select(type => new ProductProvisioningTypeInternal
            {
                ProductID = type.ProductID,
                ProvisioningTypeID = type.PrevisioningTypeID
            }).ToList();
        }

        private void GetAllProductFeatures()
        {
            ProductFeaturesCache = dal.Context.GetAllProductFeatures().Select(feature => new ProductFeatureInternal
            {
                ProductFeatureID = feature.ProductFeatureID,
                ProductFeatureCode = feature.ProductFeatureCode != null ? feature.ProductFeatureCode.ToUpperInvariant() : null,
                ProductID = feature.ProductID,
                ProductVariantID = feature.ProductVariantID,
                Name = feature.ProductFeatureName,
                Value = feature.ProductFeatureValue,
                UnitAbbreviation = feature.UnitAbbreviation,
                UnitName = feature.UnitName
            }).ToDictionary(feature => feature.ProductFeatureID);
        }

        private void ResolveProductFeaturesForAllProductsAndVariants()
        {
            foreach (var feature in ProductFeaturesCache.Values)
            {
                if (feature.ProductID.HasValue)
                {
                    ProductsCache[feature.ProductID.Value].ProductFeatures.Add(feature);
                }
                if (feature.ProductVariantID.HasValue)
                {
                    ProductVariantsCache[feature.ProductVariantID.Value].ProductFeatures.Add(feature);
                }
            }
        }

        private void GetAllProductVariants()
        {
            ProductVariantsCache = dal.Context.GetAllProductVariants().Select(feature => new ProductVariantInternal
            {
                ProductVariantID = feature.ProductVariantID,
                ProductVariantCode = feature.ProductVariantCode != null ? feature.ProductVariantCode.ToUpperInvariant() : null,
                ProductID = feature.ProductID,
                Name = feature.Name,
                DisplayName = feature.DisplayName,
                ProductCategoryID = feature.ProductCategoryID
            }).ToDictionary(feature => feature.ProductVariantID);
        }

        public List<ProductVariantInternal> GetProductVariants()
        {
            return dal.Context.GetAllProductVariants().Select(feature => new ProductVariantInternal
            {
                ProductVariantID = feature.ProductVariantID,
                ProductVariantCode = feature.ProductVariantCode,
                ProductID = feature.ProductID,
                Name = feature.Name,
                DisplayName = feature.DisplayName,
                ProductCategoryID = feature.ProductCategoryID
            }).ToList();
        }

        private void ResolveProductVariantsForAllProducts()
        {
            foreach (var variant in ProductVariantsCache.Values)
            {
                ProductsCache[variant.ProductID].ProductVariants.Add(variant);
            }
        }

        private void GetSubcategoriesCodes(ProductCategoryInternal category, List<string> codes)
        {
            var childCategories = UserProductCategories.Values.Where(p => p.ParentCategoryID.HasValue && p.ParentCategoryID.Value == category.ProductCategoryID);

            foreach (var childCategory in childCategories)
            {
                codes.Add(childCategory.ProductCategoryCodeCI);
                GetSubcategoriesCodes(childCategory, codes);
            }
        }

        private void FillSubCategoriesDictionary()
        {
            UserSubCategories = new Dictionary<int, List<int>>();

            if (ProductCategoriesCache == null)
                GetAllProductCategories();

            foreach (var category in UserProductCategories.Values)
            {
                if (!UserSubCategories.ContainsKey(category.ProductCategoryID))
                {
                    var subcategories = new List<int>();
                    GetAllSubCategories(subcategories, category);

                    UserSubCategories.Add(category.ProductCategoryID, subcategories);
                }
            }
        }

        private void FillSupCategoriesDictionary()
        {
            UserSupCategories = new Dictionary<int, List<int>>();

            if (ProductCategoriesCache == null)
                GetAllProductCategories();

            foreach (var category in UserProductCategories.Values)
            {
                if (!UserSupCategories.ContainsKey(category.ProductCategoryID))
                {
                    var supcategories = new List<int>();
                    GetAllSupCategories(supcategories, category);

                    UserSupCategories.Add(category.ProductCategoryID, supcategories);
                }
            }
        }

        private void GetAllSubCategories(List<int> subCategories, ProductCategoryInternal productCategory)
        {
            var childCategories = UserProductCategories.Values.Where(p => p.ParentCategoryID.HasValue && p.ParentCategoryID.Value == productCategory.ProductCategoryID);

            foreach (var childCategory in childCategories)
            {
                subCategories.Add(childCategory.ProductCategoryID);
                GetAllSubCategories(subCategories, childCategory);
            }
        }

        private void GetAllSupCategories(List<int> supCategories, ProductCategoryInternal productCategory)
        {
            if (productCategory.ParentCategoryID.HasValue)
            {
                var parentCategory = UserProductCategories.Values.FirstOrDefault(p => p.ProductCategoryID == productCategory.ParentCategoryID.Value);
                if (parentCategory != null)
                {
                    supCategories.Add(parentCategory.ProductCategoryID);
                    GetAllSupCategories(supCategories, parentCategory);
                }
            }
        }

        private void ResolveUserCatalogRules(string companyCode)
        {
            UserResolvedCatalogRules = new List<CatalogRuleInternal>();

            foreach (var rule in UserCatalogRules)
            {
                if (rule.ProductAID.HasValue && !rule.ProductBID.HasValue && !rule.ProductCategoryAID.HasValue && !rule.ProductCategoryBID.HasValue)
                {
                    UserResolvedCatalogRules.Add(rule);
                }
                else if (!rule.ProductAID.HasValue && !rule.ProductBID.HasValue && rule.ProductCategoryAID.HasValue && !rule.ProductCategoryBID.HasValue)
                {
                    foreach (var product in UserProducts.Values.Where(product => product.ProductCategoryID == rule.ProductCategoryAID.Value))
                    {
                        UserResolvedCatalogRules.Add(new CatalogRuleInternal(rule)
                        {
                            ProductAID = product.ProductID
                        });
                    }
                }
                else if (rule.ProductAID.HasValue && rule.ProductBID.HasValue)
                {
                    UserResolvedCatalogRules.Add(rule);
                }
                else if (rule.ProductAID.HasValue && rule.ProductCategoryBID.HasValue)
                {
                    foreach (var product in GetProductsByCategoryIDWithSubcategories(rule.ProductCategoryBID.Value).Where(p => p.CompanyCode == companyCode))
                    {
                        UserResolvedCatalogRules.Add(new CatalogRuleInternal(rule)
                        {
                            ProductBID = product.ProductID
                        });
                    }
                }
                else if (rule.ProductBID.HasValue && rule.ProductCategoryAID.HasValue)
                {
                    foreach (var product in GetProductsByCategoryIDWithSubcategories(rule.ProductCategoryAID.Value).Where(p => p.CompanyCode == companyCode))
                    {
                        UserResolvedCatalogRules.Add(new CatalogRuleInternal(rule)
                        {
                            ProductAID = product.ProductID
                        });
                    }
                }
                else if (rule.ProductCategoryAID.HasValue && rule.ProductCategoryBID.HasValue)
                {
                    var categoryAProducts = GetProductsByCategoryIDWithSubcategories(rule.ProductCategoryAID.Value).Where(p => p.CompanyCode == companyCode);
                    var categoryBProducts = GetProductsByCategoryIDWithSubcategories(rule.ProductCategoryBID.Value).Where(p => p.CompanyCode == companyCode);

                    foreach (var productA in categoryAProducts)
                    {
                        foreach (var productB in categoryBProducts)
                        {
                            UserResolvedCatalogRules.Add(new CatalogRuleInternal(rule)
                            {
                                ProductAID = productA.ProductID,
                                ProductBID = productB.ProductID
                            });
                        }
                    }
                }
            }
            foreach (var rule in UserResolvedCatalogRules)
            {
                if (rule.ProductAID.HasValue)
                {
                    rule.ProductA = ProductsCache[rule.ProductAID.Value];
                }
                if (rule.ProductBID.HasValue)
                {
                    rule.ProductB = ProductsCache[rule.ProductBID.Value];
                }
                if (rule.ProductCategoryAID.HasValue)
                {
                    rule.ProductCategoryA = ProductCategoriesCache[rule.ProductCategoryAID.Value];
                }
                if (rule.ProductCategoryBID.HasValue)
                {
                    rule.ProductCategoryB = ProductCategoriesCache[rule.ProductCategoryBID.Value];
                }
            }
        }

        private List<ProductInternal> GetProductsByCategoryIDWithSubcategories(int categoryID)
        {
            var categories = UserSubCategories[categoryID];
            categories.Add(categoryID);

            return ProductsCache.Values.Where(product => categories.Contains(product.ProductCategoryID)).ToList();
        }

        private List<CatalogRuleInternal> GetCatalogRules(ProductInternal product, CatalogRuleType catalogRuleType)
        {
            return GetCatalogRules(product.ProductID, product.ProductCategoryID, catalogRuleType);
        }

        private List<CatalogRuleInternal> GetCatalogRules(int productID, int productCategoryID, CatalogRuleType catalogRuleType)
        {
            var catalogRuleTypeID = (int)catalogRuleType;
            var productSupCategories = UserSupCategories[productCategoryID];
            productSupCategories.Add(productCategoryID);
            var highPriorityRules = UserCatalogRules.Where(
                rule =>
                    rule.CatalogRuleTypeID == catalogRuleTypeID
                    && rule.ProductAID.HasValue && !rule.ProductCategoryAID.HasValue && !rule.ProductCategoryBID.HasValue
            ).Select(rule => rule.CatalogRuleID);

            var mediumPriorityRules = UserCatalogRules.Where(
                rule =>
                    rule.CatalogRuleTypeID == catalogRuleTypeID
                    && !highPriorityRules.Any(highRule => highRule == rule.CatalogRuleID)
                    && (
                        (rule.ProductAID.HasValue && !rule.ProductBID.HasValue && !rule.ProductCategoryAID.HasValue && rule.ProductCategoryBID.HasValue
                            && productSupCategories.Contains(rule.ProductCategoryBID.Value)
                        || (!rule.ProductAID.HasValue && rule.ProductBID.HasValue && rule.ProductBID.Value == productID && rule.ProductCategoryAID.HasValue && !rule.ProductCategoryBID.HasValue)
                    )
            )).Select(rule => rule.CatalogRuleID);

            var lowPriorityRules = UserCatalogRules.Where(
                rule =>
                    rule.CatalogRuleTypeID == catalogRuleTypeID
                    && !highPriorityRules.Any(highRule => highRule == rule.CatalogRuleID)
                    && !mediumPriorityRules.Any(mediumRule => mediumRule == rule.CatalogRuleID)
                    && (
                        !rule.ProductAID.HasValue && !rule.ProductBID.HasValue && rule.ProductCategoryAID.HasValue && rule.ProductCategoryBID.HasValue
                            && productSupCategories.Contains(rule.ProductCategoryBID.Value)
                    )
            ).Select(rule => rule.CatalogRuleID);

            var rulesMatched = UserResolvedCatalogRules.Where(rule => rule.ProductBID.HasValue && rule.ProductBID.Value == productID
                && (highPriorityRules.Contains(rule.CatalogRuleID)
                || mediumPriorityRules.Contains(rule.CatalogRuleID)
                || lowPriorityRules.Contains(rule.CatalogRuleID)));

            var rules = new List<CatalogRuleInternal>();
            foreach (var rule in rulesMatched)
            {
                rules.Add(new CatalogRuleInternal(rule)
                {
                    ProductA = new ProductInternal(rule.ProductA)
                    {
                        MinQuantity = rule.MinQuantity,
                        MaxQuantity = rule.MaxQuantity
                    }
                });
            }
            return rules;
        }

        private void ResolveReferences()
        {
            foreach (var product in ProductsCache.Values)
            {
                product.ProductCategory = ProductCategoriesCache[product.ProductCategoryID];
            }
        }

        private void GetChildCategories(ProductCategory category)
        {
            category.Children =
                UserProductCategories.Values.Where(
                    p => p.ParentCategoryID.HasValue && p.ParentCategoryID.Value == category.ProductCategoryID)
                    .Select(p => new ProductCategory()
                    {
                        Name = p.ProductCategoryName,
                        ProductCategoryCode = p.ProductCategoryCode,
                        ProductCategoryID = p.ProductCategoryID
                    }).ToList();

            foreach (var childCategory in category.Children)
            {
                GetChildCategories(childCategory);
            }
        }

        public string GetCustomerBrandCode(string customerCode)
        {
            return dal.Context.GetCustomerBrandCode(customerCode).Single().ToUpperInvariant();
        }

        public static void RefreshCatalogCache()
        {
            cacheLogger.Clear();
            globalCacheLogger = null;
        }

        #region mappingCache

        public void GetAllProductTechnorailMappings()
        {
            var productIDToArticleIDMappings = new Dictionary<int, int>();
            var articleIDToProductIDMappings = new Dictionary<int, int>();
            var productIDToArticleIDInDedicatedServerMappings = new Dictionary<int, int>();
            var articleIDToProductIDInDedicatedServerMappings = new Dictionary<int, int>();
            var productIDToArticleIDInManagedServerMappings = new Dictionary<int, int>();
            var articleIDToProductIDInManagedServerMappings = new Dictionary<int, int>();
            var productIDToArticleIDInWebMatrixMappings = new Dictionary<int, int>();
            var articleIDToProductIDInWebMatrixMappings = new Dictionary<int, int>();
            var productIDToArticleIDCorrelationMappings = new Dictionary<ProductTechnorailCorrelationMappingSelector, int>();
            var articleIDToProductIDCorrelationMappings = new Dictionary<ProductTechnorailCorrelationMappingSelector, List<ProductTechnorailMappingPair>>();
            var productIDToArticleIDBundleMappings = new Dictionary<ProductTechnorailCorrelationMappingSelector, int>();
            var articleIDToProductIDBundleMappings = new Dictionary<ProductTechnorailCorrelationMappingSelector, List<ProductTechnorailMappingPair>>();
            var productIDToElementTypeMappings = new Dictionary<int, OrderElementType>();

            var allProductTechnorailCorrelationMappings = dal.Context.GetAllProductTechnorailCorrelationMappings();
            foreach (var correlationMapping in allProductTechnorailCorrelationMappings)
            {
                ProductTechnorailCorrelationMappingType correlationMappingType;
                if (!Enum.TryParse(correlationMapping.MappingTypeID.ToString(), out correlationMappingType))
                {
                    throw new InvalidOperationException(String.Format("Invalid MappingTypeID provided: {0}.", correlationMapping.MappingTypeID));
                }

                var mappingKey = new ProductTechnorailCorrelationMappingSelector(correlationMapping.ServerTypeProductID, correlationMapping.ServiceClassProductID, correlationMapping.ProductID);
                switch (correlationMappingType)
                {
                    case ProductTechnorailCorrelationMappingType.Bundle:
                        productIDToArticleIDBundleMappings.Add(mappingKey, correlationMapping.TechnorailID);
                        break;

                    case ProductTechnorailCorrelationMappingType.Article:
                        productIDToArticleIDCorrelationMappings.Add(mappingKey, correlationMapping.TechnorailID);
                        break;
                }
            }

            var bundleLookup = productIDToArticleIDBundleMappings
                .ToLookup(bundleMapping => new ProductTechnorailCorrelationMappingSelector(bundleMapping.Key.ServerTypeProductID, null, bundleMapping.Key.ProductID),
                          bundleMapping => new ProductTechnorailMappingPair { ProductID = bundleMapping.Key.ServiceClassProductID.Value, ArticleID = bundleMapping.Value });

            articleIDToProductIDBundleMappings = bundleLookup
                .ToDictionary(correlationMapping => correlationMapping.Key, productTechnorailMapping => productTechnorailMapping.ToList());

            var bundleSingleMappings = new Dictionary<int, List<ProductTechnorailMappingPair>>();
            foreach (var entry in bundleLookup)
            {
                var serverTypeProductID = entry.Key.ServerTypeProductID.Value;
                List<ProductTechnorailMappingPair> mappingPairs;

                if (!bundleSingleMappings.TryGetValue(serverTypeProductID, out mappingPairs))
                {
                    mappingPairs = new List<ProductTechnorailMappingPair>();
                    bundleSingleMappings.Add(serverTypeProductID, mappingPairs);
                }

                mappingPairs.AddRange(entry.ToList());
            }

            foreach (var entry in bundleSingleMappings)
            {
                articleIDToProductIDBundleMappings.Add(new ProductTechnorailCorrelationMappingSelector(entry.Key, null, null), entry.Value);
            }

            articleIDToProductIDCorrelationMappings = productIDToArticleIDCorrelationMappings
                .ToLookup(bundleMapping => new ProductTechnorailCorrelationMappingSelector(bundleMapping.Key.ServerTypeProductID, bundleMapping.Key.ServiceClassProductID, null),
                          bundleMapping => new ProductTechnorailMappingPair { ProductID = bundleMapping.Key.ProductID.Value, ArticleID = bundleMapping.Value })
                .ToDictionary(correlationMapping => correlationMapping.Key, productTechnorailMapping => productTechnorailMapping.ToList());

            var allProductTechnorailSingleMappings = dal.Context.GetAllProductTechnorailSingleMappings();
            foreach (var singleMapping in allProductTechnorailSingleMappings)
            {
                ProductTechnorailSingleMappingType singleMappingType;
                if (!Enum.TryParse(singleMapping.MappingTypeID.ToString(), out singleMappingType))
                {
                    throw new InvalidOperationException(String.Format("Invalid MappingTypeID provided: {0}.", singleMapping.MappingTypeID));
                }

                switch (singleMappingType)
                {
                    case ProductTechnorailSingleMappingType.ProductToArticle:
                        productIDToArticleIDMappings.Add(singleMapping.ProductID, singleMapping.TechnorailID);

                        FillReverseSingleMapping(articleIDToProductIDMappings, singleMapping.TechnorailID, singleMapping.ProductID);
                        break;

                    case ProductTechnorailSingleMappingType.ProductToDedicatedServerOrderElementType:
                        productIDToElementTypeMappings.Add(singleMapping.ProductID, (OrderElementType)singleMapping.TechnorailID);
                        break;

                    case ProductTechnorailSingleMappingType.ServiceClassToArticleForDedicatedServer:
                        productIDToArticleIDInDedicatedServerMappings.Add(singleMapping.ProductID, singleMapping.TechnorailID);

                        FillReverseSingleMapping(articleIDToProductIDInDedicatedServerMappings, singleMapping.TechnorailID, singleMapping.ProductID);
                        break;

                    case ProductTechnorailSingleMappingType.ServiceClassToArticleForManagedServer:
                        productIDToArticleIDInManagedServerMappings.Add(singleMapping.ProductID, singleMapping.TechnorailID);

                        FillReverseSingleMapping(articleIDToProductIDInManagedServerMappings, singleMapping.TechnorailID, singleMapping.ProductID);
                        break;

                    case ProductTechnorailSingleMappingType.ServiceClassToArticleForWebMatrix:
                        productIDToArticleIDInWebMatrixMappings.Add(singleMapping.ProductID, singleMapping.TechnorailID);

                        FillReverseSingleMapping(articleIDToProductIDInWebMatrixMappings, singleMapping.TechnorailID, singleMapping.ProductID);
                        break;
                }
            }

            // done this way to make use of internal locks for concurrency control
            TechnorailProductIDToArticleIDMappingsCache = productIDToArticleIDMappings;
            TechnorailArticleIDToProductIDMappingsCache = articleIDToProductIDMappings;
            TechnorailProductIDToArticleIDInDedicatedServerMappingsCache = productIDToArticleIDInDedicatedServerMappings;
            TechnorailArticleIDToProductIDInDedicatedServerMappingsCache = articleIDToProductIDInDedicatedServerMappings;
            TechnorailProductIDToArticleIDInManagedServerMappingsCache = productIDToArticleIDInManagedServerMappings;
            TechnorailArticleIDToProductIDInManagedServerMappingsCache = articleIDToProductIDInManagedServerMappings;
            TechnorailProductIDToArticleIDInWebMatrixMappingsCache = productIDToArticleIDInWebMatrixMappings;
            TechnorailArticleIDToProductIDInWebMatrixMappingsCache = articleIDToProductIDInWebMatrixMappings;
            TechnorailProductIDToArticleIDCorrelationMappingsCache = productIDToArticleIDCorrelationMappings;
            TechnorailArticleIDToProductIDCorrelationMappingsCache = articleIDToProductIDCorrelationMappings;
            TechnorailProductIDToArticleIDBundleMappingsCache = productIDToArticleIDBundleMappings;
            TechnorailArticleIDToProductIDBundleMappingsCache = articleIDToProductIDBundleMappings;
            TechnorailProductIDToElementTypeMappingsCache = productIDToElementTypeMappings;
        }

        private void FillReverseSingleMapping(Dictionary<int, int> mappingCache, int technorailID, int productID)
        {
            if (!mappingCache.ContainsKey(technorailID))
            {
                mappingCache.Add(technorailID, productID);
            }
        }

        #endregion mappingCache

        public CacheManager InitializeCatalogData(string brandCode, string customerCode)
        {
            brandCode = brandCode.ToUpperInvariantSmart();
            customerCode = customerCode.ToUpperInvariantSmart();

            bool refreshBrandCache = false;
            bool refreshGlobalCache = false;
            bool isBrandContext = !String.IsNullOrWhiteSpace(brandCode);

            var confReadModelInterface = new CONF_ReadModelInterface(UserContext);
            var cacheManagerInfo = confReadModelInterface.GetCacheManager("GetCatalog", UserContext != null ? UserContext.CompanyCode : null, UserContext != null ? UserContext.ParentCompanyBrandCode : null).FirstOrDefault();

            if (cacheManagerInfo == null)
            {
                //If cache is empty -> Fill it
                if (globalCacheLogger == null || globalCacheLogger == DateTime.MinValue)
                {
                    refreshGlobalCache = true;
                    globalCacheLogger = DateTime.Now;
                }
                else
                {
                    refreshGlobalCache = false;
                }

                if (isBrandContext)
                {
                    if (!cacheLogger.ContainsKey(brandCode))
                    {
                        refreshBrandCache = true;
                        cacheLogger.Add(brandCode, DateTime.Now);
                    }
                    else
                    {
                        refreshBrandCache = false;
                    }
                }
            }
            else
            {
                //Update global cache?
                if (globalCacheLogger == null || globalCacheLogger == DateTime.MinValue || cacheManagerInfo.CacheDate > globalCacheLogger)
                {
                    refreshGlobalCache = true;
                    globalCacheLogger = cacheManagerInfo.CacheDate;
                }
                else
                {
                    refreshGlobalCache = false;
                }

                //Update brand cache?
                if (isBrandContext)
                {
                    if (!cacheLogger.ContainsKey(brandCode))
                    {
                        refreshBrandCache = true;
                        cacheLogger.Add(brandCode, cacheManagerInfo.CacheDate);
                    }
                    else if (cacheLogger[brandCode] == DateTime.MinValue || cacheManagerInfo.CacheDate > cacheLogger[brandCode])
                    {
                        refreshBrandCache = true;
                        cacheLogger[brandCode] = cacheManagerInfo.CacheDate;
                    }
                    else
                    {
                        refreshBrandCache = false;
                    }
                }
            }

            if (refreshGlobalCache)
            {
                GetAllBrandCodes();
            }

            var companyCode = String.Empty;
            if (isBrandContext)
            {
                BrandsCache.TryGetValue(brandCode, out companyCode);
                if (String.IsNullOrEmpty(companyCode))
                {
                    throw new InvalidOperationException(String.Format("Invalid BrandCode provided: {0}.", brandCode));
                }
            }

            if (refreshGlobalCache)
            {
                GetAllProducts();
                GetAllProductCategories();

                InitializeBrandInAllProducts();
                InitializeBrandInAllProductCategories();

                GetAllProductFeatures();
                GetAllProductVariants();
                ResolveProductFeaturesForAllProductsAndVariants();
                ResolveProductVariantsForAllProducts();

                ResolveReferences();
                GetAllProductProvisioningTypes();
                GetAllProvisioningParameters();

                GetAllProductTechnorailMappings();
                GetAllPriceLists();
                GetAllCustomPriceLists();
                GetAllMyDatacenterBaseConfigurations(true);
            }

            if (refreshBrandCache)
            {
                GetAllCatalogRules(brandCode);

                GetAllProductIndexesForBrand(brandCode);
                GetAllProductCategoryIndexesForBrand(brandCode);
            }

            if (isBrandContext)
            {
                UserProducts = ProductsCache.Values.Where(p => p.CompanyCodeCI == companyCode).OrderBy(c => c.ProductCategory.OrderIndexByBrandCode[brandCode].GetValueOrDefault(int.MaxValue)).ThenBy(p => p.OrderIndexByBrandCode[brandCode].GetValueOrDefault(int.MaxValue)).ToDictionary(p => p.ProductID);
                UserProductCategories = ProductCategoriesCache.Values.Where(p => p.CompanyCode == companyCode).OrderBy(c => c.OrderIndexByBrandCode[brandCode].GetValueOrDefault(int.MaxValue)).ToDictionary(p => p.ProductCategoryID);
                UserCatalogRules = CatalogRulesCache[brandCode];

                FillSubCategoriesDictionary();
                FillSupCategoriesDictionary();

                ResolveUserCatalogRules(companyCode);
                GetAllPriceListElements(brandCode, customerCode);
            }

            return cacheManagerInfo;
        }

        #endregion Helpers for GetCatalog

        #region Custom Pricelist
        /// <summary>
        /// Retrieves the last active or expired configuration still linked to a given user
        /// </summary>
        /// <param name="arubaLogin"></param>
        /// <param name="productCategoryCode"></param>
        /// <returns></returns>
        public CustomPriceListInfo GetCustomPriceListInfoByUser(string arubaLogin, string productCategoryCode)
        {
            InitializeCatalogData(null, null); //it allows to refresh catalog (after a release, or a catalog refresh by db (ArubaConfig.CAcheManager...))

            if (allCustomPriceLists == null || !allCustomPriceLists.Any())
            {
                GetAllCustomPriceLists();
            }

            var linkedUser = GetLastValidUserLinkToCustomPricelist(arubaLogin);

            if (linkedUser == null)
            {
                return null;
            }

            return allCustomPriceLists.Where(cp => cp.ProductCategoryCode == productCategoryCode && cp.ConfigurationId == linkedUser.ConfigurationId).FirstOrDefault();
        }

        public CustomPriceListInfo GetCustomPriceListByConfigurationCode(string customPriceListConfigurationCode)
        {
            InitializeCatalogData(null, null); //it allows to refresh catalog (after a release, or a catalog refresh by db (ArubaConfig.CAcheManager...))

            if (string.IsNullOrWhiteSpace(customPriceListConfigurationCode))
            {
                return null;
            }

            if (allCustomPriceLists == null || !allCustomPriceLists.Any())
            {
                GetAllCustomPriceLists();
            }

            return allCustomPriceLists.Where(p => p.ConfigurationCode.ToUpperInvariant() == customPriceListConfigurationCode.ToUpperInvariant()).FirstOrDefault();
        }

        public void GetAllCustomPriceLists() {

            #region query
            string sql = @"SELECT 
		                        pl.PriceListID, pl.PriceListCode, pl.Name, pc.ProductCategoryCode, pl.ValidityBeginUtc,  pl.CreatedOnUtc,  pl.CreatedBy,  pl.ModifyOnUtc,  pl.ModifiedBy, 
		                        cplc.CustomPriceListConfigurationId ConfigurationId,  cplc.Description ConfigurationDescription, cplc.Code ConfigurationCode,
                                cplc.ValidityBeginUtc ConfigurationValidityBeginUtc, cplc.ValidityEndUtc ConfigurationValidityEndUtc, 
		                        cplc.ValidityFirstPurchaseEndUtc ConfigurationValidityFirstPurchaseEndUtc, cplc.ValidityRenewEndUtc ConfigurationValidityRenewEndUtc, cplc.ValidityUpgradeEndUtc ConfigurationValidityUpgradeEndUtc, cplc.MaxExpireUtc ConfigurationMaxExpireUtc,
                                cplc.AllowedDurationPeriods ConfigurationAllowedDurationPeriods, cplc.DisableAutoRenew ConfigurationDisableAutoRenew
                            FROM COMM_CustomPriceListConfiguration cplc
                            JOIN COMM_PriceLists pl  ON pl.PriceListId = cplc.PriceListId
                            JOIN COMM_ProductCategories pc on pc.ProductCategoryID = pl.ProductCategoryID
                           ";
            #endregion query

            allCustomPriceLists = dal.Context.Database.SqlQuery<CustomPriceListInfo>(sql).ToList();
        }

        public CustomPriceListConfigurationUser GetLastValidUserLinkToCustomPricelist(string arubaLogin)
        {
            #region query
            string sql = @"SELECT TOP 1 cplcusr.CustomPriceListConfigurationId ConfigurationId, cplcusr.Login Login, cplcusr.ValidityBeginUtc ValidityBeginUtc, cplcusr.ValidityEndUtc ValidityEndUtc 
                             FROM COMM_CustomPriceListConfigurationsUsers cplcusr 
                            WHERE cplcusr.Login = @login
                              AND (cplcusr.ValidityEndUtc IS NULL OR cplcusr.ValidityEndUtc > DATEADD(day, DATEDIFF(day, 0, GETUTCDATE()) + 1, 0))
                            ORDER by cplcusr.ValidityBeginUtc DESC
                           ";
            #endregion query

            #region sql-parameters
            var sqlParameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@login",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = arubaLogin
                }
            };
            #endregion sql-parameters

            return dal.Context.Database.SqlQuery<CustomPriceListConfigurationUser>(sql, sqlParameters.ToArray()).FirstOrDefault();
        }
        #endregion Custom Pricelist

        public PriceListInfo GetPriceListValidInDate(string brandCode, string productCategoryCode, DateTime date)
        {
            if (allPriceLists == null || !allPriceLists.Any())
            {
                GetAllPriceLists();
            }

            if (allCustomPriceLists == null || !allCustomPriceLists.Any())
            {
                GetAllCustomPriceLists();
            }

            return allPriceLists[brandCode.ToUpperInvariant()]
                .Where(p => p.ValidityBeginUtc <= date.ToUniversalTime()
                         && p.ProductCategoryCode == productCategoryCode
                         && allCustomPriceLists.All(cp => cp.PriceListCode != p.PriceListCode))
                .OrderByDescending(p => p.ValidityBeginUtc)
                .FirstOrDefault();
        }


        public PriceListInfo GetPriceListByCode(string brandCode, string priceListCode)
        {
            if (allPriceLists == null || !allPriceLists.Any())
            {
                GetAllPriceLists();
            }

            return allPriceLists[brandCode.ToUpperInvariant()]
                .Where(p => p.PriceListCode.ToUpperInvariant() == priceListCode.ToUpperInvariant())
                .FirstOrDefault();
        }

        public Catalog GetCatalog(string customerCode, string brandCode, string categoryCode, bool isCustomer, List<string> productCodesFilter = null, string priceListCode = null)
        {
            if (customerCode == "" && brandCode == "")
                return new Catalog();

            if (brandCode == "")
            {
                brandCode = GetCustomerBrandCode(customerCode);
            }

            customerCode = customerCode.ToUpperInvariantSmart();
            brandCode = brandCode.ToUpperInvariantSmart();
            categoryCode = categoryCode.ToUpperInvariantSmart();

            var cacheManagerInfo = InitializeCatalogData(brandCode, isCustomer ? customerCode : null);

            var catalogResponse = new Catalog
            {
                CatalogProducts = new List<CatalogProduct>(),
                CacheManagerInfo = cacheManagerInfo
            };

            var custModelInterface = new CUST_ReadModelInterface(UserContext);
            CustomerInfo customerInfo = null;

            if (!string.IsNullOrEmpty(customerCode))
            {
                customerInfo = custModelInterface.GetCustomer(null, customerCode);
            }

            if (string.IsNullOrEmpty(priceListCode))
            {
                if (customerInfo != null && !string.IsNullOrEmpty(customerInfo.PriceListCode))
                {
                    catalogResponse.PriceList = GetPriceListByCode(brandCode, customerInfo.PriceListCode);
                }
                else
                {
                    catalogResponse.PriceList = GetPriceListValidInDate(brandCode, categoryCode, DateTime.Now);
                }
            }
            else
            {
                catalogResponse.PriceList = GetPriceListByCode(brandCode, priceListCode);
            }

            if (catalogResponse.PriceList == null)
            {
                string exceptionText = "";
                if (!string.IsNullOrEmpty(priceListCode))
                {
                    exceptionText = " with code " + priceListCode;
                }
                throw new WorkflowOperationException(MessageCodesSales.ERR_CATALOG_PRICELIST_NOTFOUND.AddPar(exceptionText));
            }

            var subcategoriesCodes = new List<string>();
            IEnumerable<ProductInternal> products = UserProducts.Values;
            int? categoryID = null;

            if (!String.IsNullOrEmpty(categoryCode))
            {
                var category = UserProductCategories.Values.FirstOrDefault(cat => cat.ProductCategoryCodeCI == categoryCode);
                if (category != null)
                {
                    categoryID = category.ProductCategoryID;

                    var subCategories = UserSubCategories[category.ProductCategoryID];
                    subCategories.Add(category.ProductCategoryID);
                    products = products.Where(product => subCategories.Contains(product.ProductCategoryID));

                    if (productCodesFilter != null)
                    {
                        var prodsWithAddons = GetProductCodesAddon(brandCode, productCodesFilter);
                        products = products.Where(product => prodsWithAddons.Contains(product.ProductCode));
                    }

                    var productCategory = new ProductCategory()
                    {
                        Name = category.ProductCategoryName,
                        ProductCategoryCode = category.ProductCategoryCode,
                        ProductCategoryID = category.ProductCategoryID
                    };

                    GetSubcategoriesCodes(category, subcategoriesCodes);
                    subcategoriesCodes.Add(categoryCode);

                    GetChildCategories(productCategory);
                    catalogResponse.Category = productCategory;
                }
            }

            catalogResponse.Products = new List<BaseCatalogProduct>();
            foreach (var product in products)
            {
                var newCatalogProduct = GetCatalogProduct(product, catalogResponse.PriceList.PriceListCode);

                if (newCatalogProduct.ProductPricings.Any())
                {
                    catalogResponse.Products.Add(new BaseCatalogProduct()
                    {
                        CategoryCode = product.ProductCategory.ProductCategoryCode,
                        ProductCode = product.ProductCode,
                        ProductDisplayName = product.DisplayName,
                        ProductName = product.ProductName,
                        ProductPricings = newCatalogProduct.ProductPricings,
                        ProvisioningTypes = newCatalogProduct.ProvisioningTypes,
                        ProductFeatures = product.ProductFeatures.Cast<ProductFeature>().ToList(),
                        ProductVariants = product.ProductVariants.Cast<ProductVariant>().ToList(),
                        VatRate = new VatRate() { Rate = product.VatRate, VatRateID = product.VatRateID }
                    });
                }

                //GetAddons(newCatalogProduct, product);
                //catalogResponse.CatalogProducts.Add(newCatalogProduct);
            }

            var productCodes = catalogResponse.Products.Select(p => p.ProductCode.ToUpperInvariantSmart()).ToList();
            var rulesWithCodes = UserCatalogRules.Where(p => p.BrandCodeCI == brandCode).Select(p => new CatalogRuleInfo()
            {
                CategoryACode = p.ProductCategoryAID.HasValue ? ProductCategoriesCache.Values.First(cat => cat.ProductCategoryID == p.ProductCategoryAID).ProductCategoryCode : null,
                CategoryBCode = p.ProductCategoryBID.HasValue ? ProductCategoriesCache.Values.First(cat => cat.ProductCategoryID == p.ProductCategoryBID).ProductCategoryCode : null,
                ProductACode = p.ProductAID.HasValue ? ProductsCache.Values.First(prod => prod.ProductID == p.ProductAID).ProductCode : null,
                ProductBCode = p.ProductBID.HasValue ? ProductsCache.Values.First(prod => prod.ProductID == p.ProductBID).ProductCode : null,
                RuleTypeID = p.CatalogRuleTypeID,
                Maxquantity = p.MaxQuantity,
                MinQuantity = p.MinQuantity,
                ApplicabilityVerifier = p.ApplicabilityVerifier,
                Locked = p.Locked
            }).ToList();

            catalogResponse.CatalogRules = rulesWithCodes.Where(p =>
                productCodes.Contains(p.ProductBCode.ToUpperInvariantSmart())
                || productCodes.Contains(p.ProductACode.ToUpperInvariantSmart())
                || subcategoriesCodes.Contains(p.CategoryBCode.ToUpperInvariantSmart())
                || subcategoriesCodes.Contains(p.CategoryACode.ToUpperInvariantSmart())).ToList();

            catalogResponse.PriceModifierRules = dal.Context.GetPriceModifierRulesByBrandCode(brandCode).Select(rule => new PriceModifierRule
            {
                PriceModifierRuleID = rule.PriceModifierRuleID,
                BrandCode = rule.BrandCode,
                CustomerCode = rule.CustomerCode,
                PriceListCode = rule.PriceListCode,
                CategoryCode = rule.CategoryCode,
                ProductCode = rule.ProductCode,
                ParentCategoryCode = rule.ParentCategoryCode,
                ParentProductCode = rule.ParentProductCode,
                PricingTypeID = rule.PricingTypeID,
                ProvisioningParameterName = rule.ProvisioningParameterName,
                ProvisioningParameterValueExpression = rule.ProvisioningParameterValueExpression,
                Price = rule.Price,
                DiscountRate = rule.DiscountRate,
                CustomModifier = rule.CustomModifier,
                FromQuantity = rule.FromQuantity
            }).ToList();

            catalogResponse.BaseConfigurations = GetBaseConfigurations(brandCode, categoryID)
                .Where(c => productCodes.Contains(c.MainProductCode))
                .ToList();

            catalogResponse.ActiveDiscounts = GetAllActiveDiscounts(brandCode, catalogResponse.PriceList.PriceListCode);

            return catalogResponse;
        }

        private List<string> GetProductCodesAddon(string brandCode, List<string> rootProductCodes)
        {
            var lstProductCodesAddons = new List<string>();

            foreach (var rootProductCode in rootProductCodes)
            {
                //Get productID from code
                var prod = UserProducts.Values.FirstOrDefault(p => p.ProductCode == rootProductCode);

                if (prod != null)
                {
                    int productID = prod.ProductID;

                    //Get all relues in deep that involve this product
                    var catalogRulesAddon = GetCatalogRulesOfProduct(productID);

                    //Add all product codes found in products rules
                    lstProductCodesAddons.AddRange(catalogRulesAddon.Where(p => p.ProductA != null).Select(p => p.ProductA.ProductCode));
                    lstProductCodesAddons.AddRange(catalogRulesAddon.Where(p => p.ProductB != null).Select(p => p.ProductB.ProductCode));

                    //Add all product codes found in Categories rules
                    foreach (var catRule in catalogRulesAddon.Where(p => p.ProductCategoryAID != null))
                    {
                        foreach (var category in UserSubCategories[catRule.ProductCategoryAID.Value])
                        {
                            lstProductCodesAddons.AddRange(UserProducts.Values.Where(p => p.ProductCategoryID == category).Select(p => p.ProductCode));
                        }
                    }
                    foreach (var catRule in catalogRulesAddon.Where(p => p.ProductCategoryBID != null))
                    {
                        foreach (var category in UserSubCategories[catRule.ProductCategoryBID.Value])
                        {
                            lstProductCodesAddons.AddRange(UserProducts.Values.Where(p => p.ProductCategoryID == category).Select(p => p.ProductCode));
                        }
                    }
                }
            }

            //Make distinct of codes
            lstProductCodesAddons = lstProductCodesAddons.Distinct().ToList();

            return lstProductCodesAddons;
        }

        private List<CatalogRuleInternal> GetCatalogRulesOfProduct(int productID, List<int> productIDsJustExaminated = null)
        {
            var lstCatalogRules = new List<CatalogRuleInternal>();

            //Anti circular reference
            if (productIDsJustExaminated != null && productIDsJustExaminated.Contains(productID))
            {
                return lstCatalogRules;
            }
            else
            {
                if (productIDsJustExaminated == null)
                {
                    productIDsJustExaminated = new List<int>();
                }
                productIDsJustExaminated.Add(productID);
            }

            //Find category of product
            int categoryID = UserProducts.Values.FirstOrDefault(p => p.ProductID == productID).ProductCategoryID;

            //Find all rules that involve the product or category in deep
            foreach (var catRule in UserCatalogRules.Where(r => (r.ProductBID == productID || (r.ProductCategoryBID.HasValue && UserSubCategories[categoryID].Contains(r.ProductCategoryBID.Value)))))
            {
                if (catRule.ProductAID != null)
                {
                    lstCatalogRules.Add(catRule);
                    //Recursively find products tree
                    lstCatalogRules.AddRange(GetCatalogRulesOfProduct(catRule.ProductAID.Value, productIDsJustExaminated));
                }
                else if (catRule.ProductCategoryAID != null)
                {
                    lstCatalogRules.Add(catRule);
                    //Recursively find products tree of all products
                    foreach (var productInCategory in UserProducts.Values.Where(p => UserSubCategories[catRule.ProductCategoryAID.Value].Contains(p.ProductCategoryID)))
                    {
                        lstCatalogRules.AddRange(GetCatalogRulesOfProduct(productInCategory.ProductID, productIDsJustExaminated));
                    }
                }
            }

            foreach (var catRule in UserCatalogRules.Where(r => (r.ProductAID == productID || (r.ProductCategoryAID.HasValue && UserSubCategories[categoryID].Contains(r.ProductCategoryAID.Value)))))
            {
                lstCatalogRules.Add(catRule);
            }

            return lstCatalogRules;
        }

        #endregion GetCatalog methods

        //private List<Aruba.Business.ReadModel.CompanyPaymentType> GetAvailablePaymentTypes(int companyId, int productFamilyId, int? productId)
        //{
        //    return dal.Context.GetAvailablePaymentTypes(companyId, productFamilyId, productId).Select(p => new Aruba.Business.ReadModel.CompanyPaymentType()
        //    {
        //        CompanyID = p.CompanyID,
        //        ProductFamilyID = p.ProductFamilyID,
        //        ProductID = p.ProductID,
        //        PaymentTypeID = p.PaymentTypeID,
        //        Description = p.Description,

        //        PaymentTypeCode = "TODO caricare",
        //        IsSynchronous = true,
        //        IsPublic = true,
        //        RequiresRedirect = true
        //    }).ToList();
        //}

        /// <summary>
        /// Get Company Payment Types
        /// </summary>
        /// <param name="companyCode">companyCode</param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        public List<CompanyPaymentType> GetCompanyPaymentType(string companyCode, bool? isEnabled, string paymentTypeCode = null, string paymentTypeSubCode = null, bool? isPublic = null)
        {
            return dal.Context.GetCompanyPaymentTypes(companyCode, paymentTypeCode, paymentTypeSubCode, isEnabled, isPublic).Select(p => new CompanyPaymentType()
            {
                PaymentTypeID = p.PaymentTypeID,
                PaymentTypeCode = p.PaymentTypeCode,
                PaymentTypeSubCode = p.PaymentTypeSubCode,
                Description = p.Description,
                CompanyCode = p.CompanyCode,
                RequiresRedirect = p.RequiresRedirect,
                IsSynchronous = p.IsSynchronous,
                IsPublic = p.IsPublic,
                IsTokenizable = p.IsTokenized,
                PaymentCoordinates = p.PaymentCoordinates,
                RelativeIndex = p.RelativeIndex,
            }).ToList();
        }

        /// <summary>
        /// Get Company Payment Types
        /// </summary>
        /// <param name="companyCode">companyCode</param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        public int GetCompanyPaymentTypeID(string companyCode, bool? isEnabled, string paymentTypeCode, string paymentTypeSubCode)
        {
            return dal.Context.GetCompanyPaymentTypeID(companyCode, paymentTypeCode, paymentTypeSubCode, isEnabled).Single().Value;
        }

        public OrderInfoResult GetOrders(string companyCode = null, string brandCode = null, string customerCode = null, int? orderStatusID = null,
            string orderCode = null, string username = null, string currencyCode = null, string firstName = null, string lastName = null,
            string businessName = null, string fiscalCode = null, string vatNumber = null, DateTime? orderDateUtcBegin = null,
            DateTime? orderDateUtcEnd = null, DateTime? paymentDateTimeUtcBegin = null, DateTime? paymentDateUtcEnd = null,
            DateTime? processedDateUtcBegin = null, DateTime? processedDateUtcEnd = null, int? currentPage = null, int? pageSize = null,
            int? orderPaymentStatusID = null, bool? includeResidualAmount = null, string sortBy = null, string sortMode = null)
        {
            var result = new OrderInfoResult();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var orders = dal.Context.GetOrders(companyCode, brandCode, customerCode, orderStatusID, username, currencyCode, firstName, lastName, businessName, fiscalCode, vatNumber,
                                    orderDateUtcBegin, orderDateUtcEnd, paymentDateTimeUtcBegin, processedDateUtcEnd, processedDateUtcBegin, processedDateUtcEnd, orderCode, currentPage, pageSize,
                                    totRec, orderPaymentStatusID, includeResidualAmount, sortBy, sortMode);
            if (orders != null)
            {
                result.OrderInfoList = orders.Select(x => new OrderInfo
                {
                    BillingStatus = (OrderBillingStatus)x.BillingStatusID,
                    BrandCode = x.BrandCode,
                    CompanyCode = x.CompanyCode,
                    CustomerCode = x.CustomerCode,
                    InsertedOnUtc = x.CreatedOnUtc,
                    //OrderID = x.OrderID,
                    OrderCode = x.OrderCode,
                    ProcessedOnUtc = x.ProcessedOnUct,
                    PaidOnUtc = x.PaidOnUtc,
                    Status = (OrderStatus)x.StatusID,
                    TotalPriceBeforeVat = x.TotalPriceBeforeVat,
                    TotalPriceWithVat = x.TotalPriceWithVat,
                    PaymentPrice = x.PaymentPrice,
                    Username = x.UserName,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    BusinessName = x.BusinessName,
                    MainCategoryCode = x.MainCategoryCode,
                    Description = x.Description,
                    BrandName = x.BrandName,
                    ContractsCount = x.ContractsCount.Value,
                    CurrencyCode = x.CurrencyCode,
                    OrderPaymentStatusID = x.OrderPaymentStatusID,
                    ResidualAmount = x.ResidualAmount
                }).ToList();
            }

            result.TotRec = (int)totRec.Value;
            result.CurrentPage = currentPage;

            return result;
        }

        public OrderGroupResult GetOrdersAruba(int? id, string serviceTypes, string login, string orderID, int? statusID, string sortBy, string sortMode, int? currentPage, int? pageSize, int? ownerID = null)
        {
            OrderGroupResult result = null;
            List<ServiceTypes> types = new List<ServiceTypes>();

            if (!string.IsNullOrWhiteSpace(serviceTypes)) { 
                types = serviceTypes
                .Split(',')
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList()
                .ConvertAll(item =>
                    {
                        return (ServiceTypes)Enum.Parse(typeof(ServiceTypes), item);
                    });
            }

            if (UserContext.Provider == AuthProviders.AuthProvider_Cloud && types.Contains(ServiceTypes.Cloud))
            {
                types.Clear();
                types.Add(ServiceTypes.Cloud);
            }

            if (types.Count == 1 && types.Contains(ServiceTypes.CommercialContract))
            {
                result = GetCommercialContractOrders(id, login, sortBy, sortMode, currentPage, pageSize);
            }
            else
            {
                OrderCacheManager orderCacheService = new OrderCacheManager(UserContext, types, id, login, orderID, statusID, sortBy, sortMode, currentPage, pageSize, null);
                OrderInfoResultInternal orders = orderCacheService.GetOrders().GetAwaiter().GetResult();

                result = new OrderGroupResult
                {
                    OrderInfoResult = new OrderInfoResult
                    {
                        CurrentPage = currentPage,
                        TotRec = orders.TotRec,
                        OrderInfoList = GetAdditionalOrdersInfo(orders, types, login)
                    }
                };
            }

            return result;
        }

        private OrderGroupResult GetCommercialContractOrders(int? commercialContractId, string login, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var orders = technorailDal.ArubaTechnorailContext.USP_Customer_CommercialContracts_GetMultiOrders(commercialContractId, login, sortBy, sortMode, currentPage, pageSize, totRec).ToList();

            OrderGroupResult orderGroup = new OrderGroupResult
            {
                MultiOrderInfoResult = new MultiOrderInfoResult
                {
                    CurrentPage = currentPage,
                    TotRec = 0,
                    MultiOrderInfoList = null
                },
                OrderInfoResult = new OrderInfoResult
                {
                    CurrentPage = 0,
                    TotRec = 0,
                    OrderInfoList = null
                }
            };

            if (orders == null || orders.Count == 0)
                return orderGroup;

            orderGroup.MultiOrderInfoResult.TotRec = (int)totRec.Value;
            orderGroup.MultiOrderInfoResult.MultiOrderInfoList = orders.GroupBy(order => order.MultiOrdersID, (key, ordersGroup) => new
            {
                MultiOrder = ordersGroup.First(),
                ServiceStatus = CalculateMultiOrderServiceStatus(ordersGroup),
                MultiOrderStatus = CalculateMultiOrderStatus(ordersGroup.AsEnumerable()),
                TotalCostWithVat = CalculateMultiOrderTotalCost(ordersGroup)
            }).Select(multiOrder => new MultiOrderInfo
            {
                MultiOrderID = multiOrder.MultiOrder.MultiOrdersID,
                IsAnticipated = multiOrder.MultiOrder.IsAnticipated,
                OrderDate = multiOrder.MultiOrder.MultiOrderDate,
                ServiceStatus = multiOrder.ServiceStatus,
                Status = multiOrder.MultiOrderStatus,
                Version = multiOrder.MultiOrder.VersionID,
                TotalPrice = multiOrder.TotalCostWithVat,
                CurrencyCode = "EUR"
            })
            .ToList();

            orderGroup.OrderInfoResult = new OrderInfoResult
            {
                CurrentPage = 0,
                TotRec = orders.Count,
                OrderInfoList = orders.GroupBy(order => order.OrderID, (key, ordersGroup) => new
                {
                    Order = ordersGroup.First(),
                    OrderStatus = CalculateOrderStatus(ordersGroup),
                    OrderServiceStatus = CalculateMultiOrderServiceStatus(ordersGroup),
                    Articles = ordersGroup.Select(o => new OrderArticle
                    {
                        ArticleId = o.ArticleID,
                        Description = o.ArticleDescription,
                        ServiceStatus = o.ServiceStatus ? MultiOrderServiceStatus.Active : MultiOrderServiceStatus.Inactive,
                        Status = (OrderStatus)o.OrderStatus,
                    }).ToList()
                }).Select(order => new OrderInfo
                {
                    CustomerCode = "ARUBA",
                    InsertedOnUtc = order.Order.MultiOrderDate,
                    MultiOrderID = order.Order.MultiOrdersID,
                    OrderCode = order.Order.OrderID.ToString(),
                    Status = (OrderStatus)order.OrderStatus,
                    TotalPriceWithVat = order.Order.TotalCostWithVat.Value,
                    ServiceStatus = order.OrderServiceStatus,
                    CurrencyCode = "EUR",
                    Description = order.Order.Description,
                    OrderPaymentStatusID = order.Order.PaymentID.HasValue ? (int)DTOEnums.OrderPaymentStatus.Paid : (int)DTOEnums.OrderPaymentStatus.NotPaid,
                    MainCategoryCode = order.Order.MainCategoryCode,
                    ServiceType = order.Order.ServiceType,
                    Articles = order.Articles
                }).ToList()
            };
            return orderGroup;
        }

        private List<OrderInfo> GetAdditionalOrdersInfo(OrderInfoResultInternal orderInfo, List<ServiceTypes> serviceTypes, string login)
        {
            var orderInfoList = new List<OrderInfo>();
            List<Office365LicenseInfo> licenseList = null;


            if (serviceTypes == null || serviceTypes.Contains(ServiceTypes.MSOffice))
            {
                var loginId = GetIDLoginByLogin(login);
                var totRec = new ObjectParameter("TotRec", typeof(int));
                licenseList = deliverDal.Context.GetOffice365ServiceByIdUser(loginId, null, null, null, null, null, totRec)
                    .Select(x => new Office365LicenseInfo()
                    {
                        LicenseId = x.LicenseId,
                        PrimaryDomainName = x.PrimaryDomainName
                    })
                    .ToList();
            }
            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);
            foreach (var order in orderInfo.OrderInfoList)
            {
                OrderStatus status;
                if (!Enum.TryParse(order.Status.ToString(), out status))
                {
                    throw new InvalidOperationException(String.Format("Invalid OrderStatus provided: {0}, for OrderID {1}.", order.Status,
                        order.IDOrdine));
                }

                ProductTechnorailMapping hardwareElement = GetHardwareElementMapping(readModelInterface, order);

                Office365LicenseInfo office365info = null;
                if (order.ServiceType == (int)ServiceTypes.MSOffice && licenseList != null)
                {
                    office365info = licenseList.Where(item => item.LicenseId == order.ServiceId).SingleOrDefault();
                }

                orderInfoList.Add(new OrderInfo
                {
                    CustomerCode = "ARUBA",
                    InsertedOnUtc = order.DataOrdine,
                    OrderCode = (!string.IsNullOrWhiteSpace(order.MultiOrderId) ? order.MultiOrderId : order.IDOrdine.ToString()),
                    Status = status,
                    TotalPriceBeforeVat = IsPaidWithVoucher(order) ? decimal.Zero : order.TotalCosto.Value,
                    TotalPriceWithVat = IsPaidWithVoucher(order) ? decimal.Zero : order.TotalCostWithVat.Value,
                    CurrencyCode = "EUR",
                    Description = GetOrderDescription(order, hardwareElement, office365info),
                    Profile = order.Profile,
                    OrderPaymentStatusID = order.IDPagamento.HasValue ? (int)DTOEnums.OrderPaymentStatus.Paid : (int)DTOEnums.OrderPaymentStatus.NotPaid,
                    MainCategoryCode = order.MainCategoryCode,
                    ServiceType = order.ServiceType,
                    IsPartOfMultiOrder = order.IsPartOfMultiOrder,
                    CloudPaidWithVoucher = order.CloudPaidWithVoucher ?? false,
                    VoucherAmount = IsPaidWithVoucher(order) ? order.TotalCosto.Value : decimal.Zero,
                    DiscountAmount = order.DiscountAmount.Value,
                    ServiceId = order.ServiceId,
                    IsAutoRenewEnabled = office365info != null ? office365info.IsAutoRenewActive : false,
                    IsAutoRecharged = order.IsAutoRecharged,
                    IsPaymentDisabled = order.IsPaymentDisabled,
                    AssociatedServiceStatus = order.AssociatedServiceStatus,
                    IsFirstOrder=order.IsFirstOrder,
                });
            }

            return orderInfoList;
        }

        private static decimal? CalculateMultiOrderTotalCost(IEnumerable<Technorail.DAL.USP_Customer_CommercialContracts_GetMultiOrders_Result> ordersGroup)
        {
            return ordersGroup.GroupBy(order => order.OrderID, (orderKey, duplicatedOrders) => new
            {
                TotalCostWithVat = duplicatedOrders.First().TotalCostWithVat
            }).Sum(order => order.TotalCostWithVat);
        }

        private static MultiOrderServiceStatus CalculateMultiOrderServiceStatus(IEnumerable<Technorail.DAL.USP_Customer_CommercialContracts_GetMultiOrders_Result> ordersGroup)
        {
            return ordersGroup.All(o => o.ServiceStatus) ? MultiOrderServiceStatus.Active : MultiOrderServiceStatus.Inactive;
        }

        private MultiOrderStatus CalculateMultiOrderStatus(IEnumerable<USP_Customer_CommercialContracts_GetMultiOrders_Result> orders)
        {
            MultiOrderStatus multiOrderStatus;

            if (orders.All(order => order.OrderStatus == (int)OrderStatus.Cancelled))
                multiOrderStatus = MultiOrderStatus.Cancelled;
            else if (orders.Any(order => order.OrderStatus == (int)OrderStatus.Inserted))
                multiOrderStatus = MultiOrderStatus.Unpaid;
            else if (orders.Any(order => order.OrderStatus == (int)OrderStatus.Postponed))
                multiOrderStatus = MultiOrderStatus.Postponed;
            else
                multiOrderStatus = MultiOrderStatus.Paid;

            return multiOrderStatus;
        }

        private OrderStatus CalculateOrderStatus(IEnumerable<USP_Customer_CommercialContracts_GetMultiOrders_Result> orders)
        {
            OrderStatus orderStatus;

            if (orders.All(order => order.OrderStatus == (int)OrderStatus.Cancelled))
                orderStatus = OrderStatus.Cancelled;
            else if (orders.Any(order => order.OrderStatus == (int)OrderStatus.Inserted))
                orderStatus = OrderStatus.Inserted;
            else if (orders.Any(order => order.OrderStatus == (int)OrderStatus.Postponed))
                orderStatus = OrderStatus.Postponed;
            else
                orderStatus = OrderStatus.Processed;

            return orderStatus;
        }

        private OrderInfoResultInternal GetServerOrders(int? serverID, string login, int? orderID, string office365Ids, string serviceTypes, int? statusID, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            technorailDal.ArubaTechnorailContext.Database.CommandTimeout = 60;
            var orders = technorailDal.ArubaTechnorailContext.USP_GetOrders(serverID, login, orderID, office365Ids, serviceTypes, statusID, sortBy, sortMode, currentPage, pageSize, totRec).ToList();

            return new OrderInfoResultInternal
            {
                CurrentPage = currentPage,
                TotRec = (int)totRec.Value,
                OrderInfoList = orders.Select(order => new OrderInfoInternal
                {
                    ArticleIDs = order.ArticleIDs,
                    DataOrdine = order.DataOrdine,
                    IDAnagrafica = order.IDAnagrafica,
                    IDOrdine = order.IDOrdine,
                    IDPagamento = order.IDPagamento,
                    ServiceType = order.ServiceType,
                    Status = order.Status,
                    TotalCosto = order.TotalCosto,
                    TotalCostWithVat = order.TotalCostWithVat,
                    MainCategoryCode = order.MainCategoryCode,
                    ServiceId = order.IDService,
                    ServerGroupID = order.IDServerGroup,
                    IsPartOfMultiOrder = order.IsPartOfMultiOrder.Value,
                    OrderDescription = order.OrderDescription,
                    CloudPaidWithVoucher = order.CloudPaidWithVoucher,
                    DiscountAmount = order.TotalDiscounts ?? decimal.Zero
                }).ToList()
            };
        }

        private OrderInfoResult GetOrders(OrderInfoResultInternal orderInfo, int? ownerID = null, List<Office365LicenseInfo> licenseList = null)
        {
            var result = new OrderInfoResult
            {
                CurrentPage = orderInfo.CurrentPage,
                TotRec = orderInfo.TotRec,
                OrderInfoList = new List<OrderInfo>()
            };

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);
            foreach (var order in orderInfo.OrderInfoList)
            {
                OrderStatus status;
                if (!Enum.TryParse(order.Status.ToString(), out status))
                {
                    throw new InvalidOperationException(String.Format("Invalid OrderStatus provided: {0}, for OrderID {1}.", order.Status,
                        order.IDOrdine));
                }

                ProductTechnorailMapping hardwareElement = GetHardwareElementMapping(readModelInterface, order);

                Office365LicenseInfo office365info = null;
                if (order.ServiceType == (int)ServiceTypes.MSOffice && licenseList != null)
                {
                    office365info = licenseList.Where(item => item.LicenseId == order.ServiceId).SingleOrDefault();
                }

                result.OrderInfoList.Add(new OrderInfo
                {
                    CustomerCode = "ARUBA",
                    InsertedOnUtc = order.DataOrdine,
                    OrderCode = order.IDOrdine.ToString(),
                    Status = status,
                    TotalPriceBeforeVat = IsPaidWithVoucher(order) ? decimal.Zero : order.TotalCosto.Value,
                    TotalPriceWithVat = IsPaidWithVoucher(order) ? decimal.Zero : order.TotalCostWithVat.Value,
                    CurrencyCode = "EUR",
                    Description = GetOrderDescription(order, hardwareElement, office365info),
                    OrderPaymentStatusID = order.IDPagamento.HasValue ? (int)DTOEnums.OrderPaymentStatus.Paid : (int)DTOEnums.OrderPaymentStatus.NotPaid,
                    MainCategoryCode = order.MainCategoryCode,
                    ServiceType = order.ServiceType,
                    IsPartOfMultiOrder = order.IsPartOfMultiOrder,
                    CloudPaidWithVoucher = order.CloudPaidWithVoucher ?? false,
                    VoucherAmount = IsPaidWithVoucher(order) ? order.TotalCosto.Value : decimal.Zero,
                    DiscountAmount = order.DiscountAmount.Value,
                    ServiceId = order.ServiceId,
                    IsAutoRenewEnabled = office365info != null ? office365info.IsAutoRenewActive : false
                });
            }

            return result;
        }

        private static bool IsPaidWithVoucher(OrderInfoInternal order)
        {
            return order.CloudPaidWithVoucher.HasValue && order.CloudPaidWithVoucher.Value;
        }

        private static ProductTechnorailMapping GetHardwareElementMapping(COMM_ReadModelInterface readModelInterface, OrderInfoInternal order)
        {
            ProductTechnorailMapping hardwareElement = null;
            if (order.ServiceType == (int)ServiceTypes.DedicatedServer)
            {
                hardwareElement = readModelInterface.MapTechnorailArticlesToCatalogProducts(
                    order.ArticleIDs.Split(',').Select(articleID => Int32.Parse(articleID)).ToList()).Mappings.Values
                    .FirstOrDefault(item => item.ElementType == OrderElementType.Class);
            }

            return hardwareElement;
        }

        private static string GetOrderDescription(OrderInfoInternal order, ProductTechnorailMapping hardwareElement, Office365LicenseInfo office365Info)
        {
            var description = "";
            if (order.ServiceType != null)
            {
                var orderServiceType = (ServiceTypes)order.ServiceType;
                switch (orderServiceType)
                {
                    case ServiceTypes.DedicatedServer:
                        if (hardwareElement != null)
                            description = hardwareElement.Product.ProductName;
                        break;

                    case ServiceTypes.Housing:
                        description = string.Format("Housing {0}", order.ServiceId);
                        break;

                    case ServiceTypes.ServerGroup:
                        description = string.Format("Server group {0}", order.ServerGroupID);
                        break;

                    case ServiceTypes.MSOffice:
                        description = office365Info != null ? office365Info.PrimaryDomainName : string.Format("Microsoft 365 {0}", order.ServerID);
                        break;

                    case ServiceTypes.Cloud:
                        if (order.ArticleIDs.Split(',').Contains("5192")) // article ID - Cloud service on credit (Servizi Cloud a consuntivo)
                        {
                            description = "Credit";
                        }
                        else {
                            description = "Recharge";
                        }
                        break;

                    case ServiceTypes.Sms:
                        description = order.OrderDescription;
                        break;

                    case ServiceTypes.ADSL:
                        description = "ADSL";
                        break;

                    case ServiceTypes.Fiber:
                        description = order.OrderDescription;
                        break;

                    case ServiceTypes.MyDataCenterCloudBackup:
                        description = string.Format("Modulo CloudBackup {0}", order.OrderDescription);
                        break;

                    case ServiceTypes.MyDataCenterFirewall:
                        description = string.Format("Modulo Firewall {0}", order.OrderDescription);
                        break;

                    case ServiceTypes.MyDataCenterSwitch:
                        description = string.Format("Modulo Switch {0}", order.OrderDescription);
                        break;

                    case ServiceTypes.MyDatacenterBoxStorage:
                        description = string.Format("Modulo BoxStorage {0}", order.OrderDescription);
                        break;

                    case ServiceTypes.MyDatacenterModule:
                        description = "SERVIZI DATACENTER";
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return description;
        }

        private static string GetOrderDescriptionForMultiOrder(USP_Customer_CommercialContracts_GetMultiOrders_Result order)
        {
            var description = "";
            if (order.ServiceType != null)
            {
                var orderServiceType = (ServiceTypes)order.ServiceType;
                switch (orderServiceType)
                {
                    case ServiceTypes.DedicatedServer:
                    case ServiceTypes.Cloud:
                        description = order.ArticleDescription;
                        break;

                    case ServiceTypes.Discount:
                        description = "Sconto";
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return description;
        }

        public Order GetOrderDetail(string orderCode)
        {
            var result = new Order { OrderElements = new List<OrderElement>() };
            var totRec = new ObjectParameter("totRec", typeof(int));
            var orders = dal.Context.GetOrders(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null,
                null, orderCode, null, null, totRec, null, null, null, null).ToList();
            if (orders.Count > 0)
            {
                var order = orders.First();

                result.BillingStatus = (OrderBillingStatus)order.BillingStatusID;
                result.BrandCode = order.BrandCode;
                result.CompanyCode = order.CompanyCode;
                result.CustomerCode = order.CustomerCode;
                result.InsertedOnUtc = order.CreatedOnUtc;
                result.OrderCode = order.OrderCode;
                result.PaidOnUtc = order.PaidOnUtc;
                result.ProcessedOnUtc = order.ProcessedOnUct;
                result.Status = (OrderStatus)order.StatusID;
                result.TotalPriceBeforeVat = order.TotalPriceBeforeVat;
                result.TotalPriceWithVat = order.TotalPriceWithVat;
                result.Username = order.UserName;
                result.FirstName = order.FirstName;
                result.LastName = order.LastName;
                result.BusinessName = order.BusinessName;
                result.MainCategoryCode = order.MainCategoryCode;
                result.Description = order.Description;
                result.ContractsIds = dal.Context.GetContractsOfOrder(order.OrderCode).Select(c => c.Value).ToList();
                result.CurrencyCode = order.CurrencyCode;
                result.ContractsCount = order.ContractsCount.Value;
                result.BrandName = order.BrandName;
                result.OrderPaymentStatusID = order.OrderPaymentStatusID;
                result.ResidualAmount = order.ResidualAmount;
                result.CompanyPaymentConditionCode = order.CompanyPaymentConditionCode;

                var orderElements = dal.Context.GetOrderElementsByOrderID(orderCode).ToList();

                result.OrderElements = orderElements.Select(el => new OrderElement()
                {
                    ContractElementID = el.ContractElementID,
                    ContractID = el.ContractID,
                    ElementNumber = el.ElementNumber,
                    ParentElementNumber = el.ParentElementNumber,
                    Periods = el.Periods,
                    ProductCode = el.ProductCode,
                    ProductName = el.ProductName,
                    Quantity = el.Quantity,
                    Description = el.Description,
                    ProvisioningParamaters = dal.Context.GetOrderElementsProvisioningPar(order.OrderCode, el.ElementNumber)
                        .Select(par => new OrderElementProvisioningParInfo()
                        {
                            ParameterName = par.ParameterName,
                            ParameterValue = par.ParameterValue,
                            ProvisioningTypeID = par.ProvisioningTypeID
                        }).ToList(),
                    ProductVariantCode = el.ProductVariantCode
                })
                .GroupBy(x => x.ElementNumber)
                .Select(x => x.First()).ToList(); ;

                result.OrderElements
                    .ForEach(el => el.Prices = orderElements.Where(p => p.ElementNumber == el.ElementNumber)
                        .Select(price => new OrderElementPrice()
                        {
                            PricingTypeID = price.PricingTypeID,
                            PriceBeforeVat = price.PriceBeforeVat,
                            PriceWithVat = price.PriceWithVat,
                            VatRate = price.VatRate
                        }).ToList());

                /*

                if (orderElements != null)
                {
                    result.OrderElements = orderElements.Select(x => new OrderElement
                    {
                        ContractElementID = x.ContractElementID,
                        ContractID = x.ContractID,
                        ElementNumber = x.ElementNumber,
                        ParentElementNumber = x.ParentElementNumber,
                        //PeriodType = (PeriodType)x.PeriodTypeID,
                        Periods = x.Periods,
                        ProductCode = x.ProductCode,
                        ProductName = x.ProductName,
                        Quantity = x.Quantity,
                        PricingTypeID = x.PricingTypeID,
                        //TotalPriceBeforeVat = x.TotalPriceBeforeVat,
                        //TotalPriceWithVat = x.TotalPriceWithVat,
                        //VatRate = x.VatRate,
                        Description = x.Description,
                        ProvisioningParamaters = dal.Context.GetOrderElementsProvisioningPar(order.OrderCode, x.ElementNumber)
                            .Select(par => new OrderElementProvisioningParInfo()
                            {
                                ParameterName = par.ParameterName,
                                ParameterValue = par.ParameterValue,
                                ProvisioningTypeID = par.ProvisioningTypeID
                            }).ToList(),
                        ProductVariantCode = x.ProductVariantCode
                    }).ToList();
                }
                 */
            }

            return result;
        }

        public List<SslReportProductType> GetDomainsProductType()
        {
            var result = new List<SslReportProductType>();
            var domainsProductType = technorailDal.ArubaTechnorailContext.USP_SSLGetDomainsProductType();

            return domainsProductType
                .Select(x => new SslReportProductType()
                {
                    IdArticolo = x.IdArticolo,
                    DescrizioneArt = x.DescrizioneArt
                }).ToList();
        }

        public Office365LicenseResult GetOfficeLicenses(string login, string office365Ids)
        {
            var licenses = technorailDal.ArubaTechnorailContext.USP_Office365_GetLicenses(login, office365Ids).ToList();

            var result = new Office365LicenseResult
            {
                Items = licenses.Select(license => new Office365LicenseInfo
                {
                    LicenseId = license.LicenseId,
                    IsAutoRenewActive = license.IsAutoRenewActive.Value,
                    AutomaticRenewDeviceId = license.AutomaticRenewDeviceId,
                    UnpaidOrder = !license.OrderId.HasValue ? null : new OrderInfo
                    {
                        CustomerCode = "ARUBA",
                        InsertedOnUtc = license.OrderDate,
                        OrderCode = license.OrderId.ToString(),
                        Status = (OrderStatus)license.OrderStatus,
                        TotalPriceBeforeVat = license.TotalCost.Value,
                        TotalPriceWithVat = license.TotalCostWithVat.Value,
                        CurrencyCode = "EUR"
                    }
                }).ToList()
            };
            return result;
        }

        public Office365LicenseDetailsInfo GetOfficeLicenseDetails(int licenseId)
        {
            return technorailDal.ArubaTechnorailContext.USP_Office365_GetLicenseDetails(licenseId).Select(item => new Office365LicenseDetailsInfo
            {
                LicenseId = licenseId,
                ProductFullDescription = item.ProductFullDescription,
                ProductDescription = item.ProductDescription,
                LicenseCount = item.LicenseCount ?? 0,
                Cost = item.Cost,
                Duration = item.Duration ?? 0,
                FutureCost = item.FutureCost,
                UnitCost = item.UnitCost,
                IsAutoRenewActive = item.IsAutoRenewActive.Value,
                AutomaticRenewDeviceId = item.AutomaticRenewDeviceId.HasValue ? item.AutomaticRenewDeviceId.Value : (int?)null
            }).FirstOrDefault();
        }

        public GetPriceListsResult GetPriceLists(string companyCode, string brandCode = null, string name = null, int? currencyID = null, string customerCode = null, string customerUsername = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var result = new GetPriceListsResult();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            result.PriceLists = dal.Context.GetPriceLists(companyCode, brandCode, name, currencyID, customerCode, customerUsername, currentPage, pageSize, sortBy, sortMode, totRec).Select(p => new PriceListInfo()
            {
                PriceListCode = p.PriceListCode,
                CompanyCode = p.CompanyCode,
                BrandCode = p.BrandCode,
                BrandName = p.BrandName,
                Name = p.Name,
                CurrencyCode = p.CurrencyCode,
                CurrencyEnglishName = p.CurrencyEnglishName,
                CreatedBy = p.CreatedBy,
                CreatedOnUtc = p.CreatedOnUtc,
                ModifiedBy = p.ModifiedBy,
                ModifyOnUtc = p.ModifyOnUtc,
                ValidityBeginUtc = p.ValidityBeginUtcPriceList,
                ProductCategoryCode = p.ProductCategoryCode
            }).ToList();

            result.TotRec = (int)totRec.Value;
            result.CurrentPage = currentPage;
            return result;
        }

        public List<Discount> GetAllActiveDiscounts(string brandCode, string pricelistCode)
        {
            return dal.Context.GetActiveDiscounts(brandCode, pricelistCode)
                .Select(d => new Discount()
                {
                    DiscountCode = d.DiscountCode,
                    PriceListCode = d.PriceListCode,
                    BrandCode = d.BrandCode,
                    ProductCode = d.ProductCode,
                    CategoryCode = d.ProductCategoryCode,
                    PricingTypeID = d.PricingTypeID,
                    ProvisioningParameterName = d.ProvisioningParameterName,
                    ProvisioningParameterValueExpression = d.ProvisioningParameterValueExpression,
                    Context = d.Context,
                    DiscountPrice = d.Discount,
                    DiscountRate = d.DiscountRate,
                    FromQuantity = d.FromQuantity,
                    ToQuantity = d.ToQuantity,
                    FromDuration = d.FromDuration,
                    ToDuration = d.ToDuration,
                    BehaviourType = (DiscountBehaviourType)d.BehaviourType,
                    ProductCodeDiscount = d.ProductCodeDiscount,
                    ApplyDuration = d.ApplyDuration,
                    ApplyQuantity = d.ApplyQuantity,
                    OrderIndex = d.OrderIndex,
                    ValidityBeginUtc = d.ValidityBeginUtc,
                    ValidityEndUtc = d.ValidityEndUtc,
                    AddDuration = d.AddDuration,
                    ApplyToOrder = d.ApplyToOrder,
                    RecurringApplicabilityDuration = d.RecurringApplicabilityDuration
                }).ToList();
        }

        public List<Discount> GetAllPriceListDiscounts(string brandCode, string priceListCode)
        {
            return dal.Context.GetAllPriceListDiscounts(brandCode, priceListCode).Select(discount => new Discount()
            {
                DiscountCode = discount.DiscountCode,
                PriceListCode = discount.PriceListCode,
                BrandCode = discount.BrandCode,
                ProductCode = discount.ProductCode,
                CategoryCode = discount.ProductCategoryCode,
                PricingTypeID = discount.PricingTypeID,
                ProvisioningParameterName = discount.ProvisioningParameterName,
                ProvisioningParameterValueExpression = discount.ProvisioningParameterValueExpression,
                Context = discount.Context,
                DiscountPrice = discount.Discount,
                DiscountRate = discount.DiscountRate,
                FromQuantity = discount.FromQuantity,
                ToQuantity = discount.ToQuantity,
                FromDuration = discount.FromDuration,
                ToDuration = discount.ToDuration,
                BehaviourType = (DiscountBehaviourType)discount.BehaviourType,
                ProductCodeDiscount = discount.ProductCodeDiscount,
                ApplyDuration = discount.ApplyDuration,
                ApplyQuantity = discount.ApplyQuantity,
                OrderIndex = discount.OrderIndex,
                ValidityBeginUtc = discount.ValidityBeginUtc,
                ValidityEndUtc = discount.ValidityEndUtc,
                AddDuration = discount.AddDuration,
                ApplyToOrder = discount.ApplyToOrder,
                RecurringApplicabilityDuration = discount.RecurringApplicabilityDuration
            }).ToList();
        }

        public List<Aruba.Business.ReadModel.COMM.PeriodType> GetPeriodTypes()
        {
            return dal.Context.GetPeriodTypes().Select(x => new Aruba.Business.ReadModel.COMM.PeriodType()
            {
                PeriodTypeID = x.PeriodTypeID,
                Description = x.Description
            }).ToList();
        }

        public List<Aruba.Business.ReadModel.COMM.PricingType> GetPricingTypes()
        {
            return dal.Context.GetPricingTypes().Select(x => new Aruba.Business.ReadModel.COMM.PricingType()
            {
                PricingTypeID = x.PricingTypeID,
                Description = x.Description
            }).ToList();
        }

        public PriceList GetPriceList(string priceListCode, string brandCode, string customerUsername = null, string productTextFilter = null, bool includePriceListElements = false,
            int? priceListElementsCurrentPage = null, int? priceListElementsPageSize = null, string priceListElementsSortBy = null, string priceListElementsSortMode = null)
        {
            PriceList priceList = null;
            var getpriceList_result = dal.Context.GetPriceList(priceListCode, brandCode).SingleOrDefault();

            if (getpriceList_result != null)
            {
                priceList = new PriceList()
                {
                    PriceListCode = getpriceList_result.PriceListCode,
                    CompanyCode = getpriceList_result.CompanyCode,
                    BrandCode = getpriceList_result.BrandCode,
                    BrandName = getpriceList_result.BrandName,
                    Name = getpriceList_result.Name,
                    CurrencyCode = getpriceList_result.CurrencyCode,
                    CurrencyEnglishName = getpriceList_result.CurrencyEnglishName,
                    CreatedOnUtc = getpriceList_result.CreatedOnUtc,
                    CreatedBy = getpriceList_result.CreatedBy,
                    ModifyOnUtc = getpriceList_result.ModifyOnUtc,
                    ModifiedBy = getpriceList_result.ModifiedBy,
                };

                if (includePriceListElements)
                {
                    priceList.GetPriceListElementsResult = this.GetPriceListElements(getpriceList_result.PriceListID, null, productTextFilter,
                        priceListElementsCurrentPage, priceListElementsPageSize, brandCode, customerUsername, priceListElementsSortBy, priceListElementsSortMode);
                }
            }

            return priceList;
        }

        #region CONVENTIONS

        /// <summary>
        /// Getting conventions data
        /// </summary>
        /// <param name="ConventionCode">(empty or value) If given return the data of the convention code</param>
        /// <param name="ValidInDate">(null or value) If given return the convention active in the given date</param>
        /// <returns>Detail of the conventions filtered by parameters. If no parameters specified return all the conventions defined in table</returns>
        public List<ConventionData> GetConventionData(string ConventionCode, DateTime? ValidInDate)
        {
            var outputReturnParameter = new System.Data.Entity.Core.Objects.ObjectParameter("returnValue", typeof(int));
            var outputDescParameter = new System.Data.Entity.Core.Objects.ObjectParameter("errorDesc", typeof(string));

            List<ConventionData> result = dal.Context.GetConventionData(ConventionCode, ValidInDate, outputDescParameter, outputReturnParameter)
                .Select(c => new ConventionData
                {
                    ConventionID = c.ConventionID,
                    ConventionCode = c.ConventionCode,
                    Description = c.Description,
                    ActivatedOnUtc = c.ActivatedOnUtc,
                    ExpiresOnUtc = c.ExpiresOnUtc,
                    PriceListID = c.PriceListID,
                    PriceListCode = c.PriceListCode,
                    ProductCategoryID = c.ProductCategoryID,
                    ProductCategoryCode = c.ProductCategoryCode,
                    ConventionTypeID = c.ConventionTypeID,
                    ConventionTypeDescription = c.ConventionTypeDescription,
                    ConventionPayerTypeID = c.ConventionPayerTypeID
                }).ToList();


            if (outputReturnParameter.Value == null || outputReturnParameter.Value.ToInt() != 1)
            { throw new Exception(outputDescParameter.Value.ToString()); }


            return result;
        }


        public List<ServiceConventionProduct> GetServiceConventionProducts(string serviceCode, string conventionCode, DateTime? ValidInDate)
        {
            var outputReturnParameter = new System.Data.Entity.Core.Objects.ObjectParameter("returnValue", typeof(int));
            var outputDescParameter = new System.Data.Entity.Core.Objects.ObjectParameter("errorDesc", typeof(string));

            List<ServiceConventionProduct> result = dal.Context.GetServiceConventionProducts(serviceCode, conventionCode, ValidInDate, outputDescParameter, outputReturnParameter)
                .Select(c => new ServiceConventionProduct
                {
                    ProductID = c.ProductID,
                    ProductCode = c.ProductCode,
                    ProductCategoryID = c.ProductCategoryID,
                    ConventionActivatedOnUtc = c.ActivatedOnUtc,
                    ConventionExpiresOnUtc = c.ExpiresOnUtc,
                }).ToList();


            if (outputReturnParameter.Value == null || outputReturnParameter.Value.ToInt() != 1)
            { throw new Exception(outputDescParameter.Value.ToString()); }


            return result;
        }




        /// <summary>
        /// Get the convention price for the product passed as parameter.
        /// </summary>
        /// <param name="ProductID">ID of the product to search for. If null ProductCode must be specified.</param>
        /// <param name="ProductCode">Code of the product to search for. If null ProductID must be specified. </param>
        /// <param name="ConventionCode">Code of the convention</param>
        /// <param name="ConventionValidityDate">(Optional) Validity date of the convention. If passed it consider validity date in conventions table</param>
        /// <returns>Prices of the product passed as parameter for the specified convention</returns>
        public List<ConventionProductPrice> GetConventionProductPrice(int? ProductID, string ProductCode, string ConventionCode, DateTime? ConventionValidityDate)
        {
            var outputReturnParameter = new System.Data.Entity.Core.Objects.ObjectParameter("returnValue", typeof(int));
            var outputDescParameter = new System.Data.Entity.Core.Objects.ObjectParameter("errorDesc", typeof(string));

            List<ConventionProductPrice> result = dal.Context.GetConventionProductPrice(ProductID, ProductCode, ConventionCode, ConventionValidityDate, outputDescParameter, outputReturnParameter)
                .Select(cpp => new ConventionProductPrice
                {
                    ConventionCode = cpp.ConventionCode,
                    ConventionID = cpp.ConventionID,
                    PriceListElementID = cpp.PriceListElementID,
                    Price = cpp.Price,
                    MaxDurationPeriods = cpp.MaxDurationPeriods,
                    DurationPeriods = cpp.DurationPeriods,
                    PeriodTypeID = cpp.PeriodTypeID,
                    PricingTypeID = cpp.PricingTypeID,
                    ProductID = cpp.ProductID,
                    ProductCode = cpp.ProductCode,
                    StatusID = cpp.StatusID,
                    PriceListID = cpp.PriceListID,
                    ModifierCallback = cpp.ModifierCallback,
                    ValidityBeginUtc = cpp.ValidityBeginUtc,
                    ValidityEndUtc = cpp.ValidityEndUtc
                }).OrderByDescending(x => x.PriceListElementID).ToList();

            if (outputReturnParameter.Value == null || outputReturnParameter.Value.ToInt() != 1)
            { throw new Exception(outputDescParameter.Value.ToString()); }

            return result;
        }

        /// <summary>
        /// Get PriceListElements for the convention code specified
        /// </summary>
        /// <param name="ConventionCode">(Required) ConventionCode of the convention required</param>
        /// <param name="ConventionValidityDate">(Optional) Validity date of the convention. If passed check validity date in conventions table.</param>
        /// <returns>List of price for the convention specified</returns>
        public List<ConventionProductPriceList> GetConventionPriceList(string ConventionCode, DateTime? ConventionValidityDate)
        {
            var outputReturnParameter = new System.Data.Entity.Core.Objects.ObjectParameter("returnValue", typeof(int));
            var outputDescParameter = new System.Data.Entity.Core.Objects.ObjectParameter("errorDesc", typeof(string));

            List<ConventionProductPriceList> result = dal.Context.GetConventionPriceList(ConventionCode, ConventionValidityDate, outputDescParameter, outputReturnParameter)
                .Select(cpl => new ConventionProductPriceList
                {
                    ConventionCode = cpl.ConventionCode,
                    ConventionID = cpl.ConventionID,
                    PriceListElementID = cpl.PriceListElementID,
                    Price = cpl.Price,
                    MaxDurationPeriods = cpl.MaxDurationPeriods,
                    DurationPeriods = cpl.DurationPeriods,
                    PeriodTypeID = cpl.PeriodTypeID,
                    PricingTypeID = cpl.PricingTypeID,
                    ProductID = cpl.ProductID,
                    ProductCode = cpl.ProductCode,
                    StatusID = cpl.StatusID,
                    PriceListID = cpl.PriceListID,
                    ModifierCallback = cpl.ModifierCallback,
                    ValidityBeginUtc = cpl.ValidityBeginUtc,
                    ValidityEndUtc = cpl.ValidityEndUtc,
                }).ToList();

            if (outputReturnParameter.Value == null || outputReturnParameter.Value.ToInt() != 1)
            { throw new Exception(outputDescParameter.Value.ToString()); }

            return result;
        }

        public List<ConventionCompanyInvoiceData> GetConventionCompanyInvoiceData(int conventionCompanyInvoiceDataID)
        {
            List<ConventionCompanyInvoiceData> response = new List<ConventionCompanyInvoiceData>();
            List<Managment.DAL.Contexts.GetConventionCompanyInvoiceData_Result> result =
                dal.Context.GetConventionCompanyInvoiceData(conventionCompanyInvoiceDataID).ToList();
            result.ForEach(e =>
            {
                response.Add(new ConventionCompanyInvoiceData()
                {
                    ConventionCompanyInvoiceDataID = e.ConventionCompanyInvoiceDataID,
                    BusinessName = e.BusinessName,
                    Address = e.Address,
                    PostalCode = e.PostalCode,
                    City = e.City,
                    Province = e.Province,
                    State = e.State,
                    Phone = e.Phone,
                    Fax = e.Fax,
                    Email = e.Email,
                    EmailPec = e.EmailPec,
                    FiscalCode = e.FiscalCode,
                    VATNumber = e.VATNumber,
                    SDICode = e.SDICode,
                    FiscalTypeID = e.FiscalTypeID,
                    ConventionCompanyID = e.ConventionCompanyID
                });
            });
            return response;
        }

        public List<ConventionPayerTypesResult> GetConventionPayerTypes(int conventionPayerTypeID)
        {
            List<ConventionPayerTypesResult> response = null;

            List<Managment.DAL.Contexts.GetConventionPayerTypes_Result> result = dal.Context.GetConventionPayerTypes(conventionPayerTypeID).ToList();

            if (result != null)
            {
                response = new List<ConventionPayerTypesResult>();
                result.ForEach(e =>
                {
                    response.Add(new ConventionPayerTypesResult(e.ConventionPayerTypeID, e.Name));
                });

            }
            return response;
        }


        public List<ConventionCompany> GetConventionCompanies(int? conventionID, int? conventionPayerTypeID)
        {
            List<ConventionCompany> response = new List<ConventionCompany>();
            List<Managment.DAL.Contexts.GetConventionCompanies_Result> result =
                dal.Context.GetConventionCompanies(conventionID, conventionPayerTypeID).ToList();
            result.ForEach(g =>
            {
                response.Add(new ConventionCompany()
                {
                    ConventionID = g.ConventionID,
                    ConventionCompanyID = g.ConventionCompanyID,
                    ConventionPayerTypeID = g.ConventionPayerTypeID,
                    CustomerTypeID = g.CustomerTypeID,
                    BusinessName = g.BusinessName,
                    Address = g.Address,
                    PostalCode = g.PostalCode,
                    City = g.City,
                    Province = g.Province,
                    State = g.State,
                    Phone = g.Phone,
                    Fax = g.Fax,
                    Email = g.Email,
                    EmailPec = g.EmailPec,
                    FiscalCode = g.FiscalCode,
                    VATNumber = g.VATNumber,
                });
            });
            return response;
        }

        #endregion CONVENTIONS
        public ProductPricing GetProductPricing(int priceListElementID)
        {
            var productPricing = default(ProductPricing);
            var priceListElement = GetPriceListElements(null, priceListElementID).PriceListElements.SingleOrDefault();
            if (priceListElement != null)
            {
                productPricing = priceListElement.ProductPricings.Single();
            }
            return productPricing;
        }

        public GetPriceListElementsResult GetPriceListElements(int priceListID, string productTextFilter = null,
            int? currentPage = null, int? pageSize = null)
        {
            return GetPriceListElements(priceListID, null, productTextFilter, currentPage, pageSize);
        }

        private GetPriceListElementsResult GetPriceListElements(int? priceListID, int? priceListElementID = null, string productTextFilter = null,
            int? currentPage = null, int? pageSize = null, string brandCode = null, string customerUsername = null, string sortBy = null, string sortMode = null, DateTime? validityBeginRange = null, DateTime? validityEndRange = null)
        {
            var getPriceListElementsResult = new GetPriceListElementsResult();

            var totRec = new ObjectParameter("TotRec", typeof(int));

            getPriceListElementsResult.PriceListElements =
                dal.Context.GetPriceListElements(priceListID, priceListElementID, productTextFilter, brandCode, customerUsername, currentPage, pageSize, sortBy, sortMode, validityBeginRange, validityEndRange, totRec)
                    .GroupBy(p => new { p.ProductCode, p.ProductName, p.ProductCategoryCode, p.ProductCategoryName })
                    .Select(ple => new PriceListElement
                    {
                        ProductCode = ple.Key.ProductCode,
                        ProductName = ple.Key.ProductName,
                        ProductCategoryCode = ple.Key.ProductCategoryCode,
                        ProductCategoryName = ple.Key.ProductCategoryName,
                        ProductPricings = ple.Select(pp => new ProductPricing
                        {
                            PriceListElementID = pp.PriceListElementID.Value,
                            MaxDurationPeriods = pp.MaxDurationPeriods,
                            DurationPeriods = pp.DurationPeriods.Value,
                            PeriodTypeID = pp.PeriodTypeID.Value,
                            PricingTypeID = pp.PricingTypeID.Value,
                            StatusID = pp.StatusID.Value,
                            Price = pp.Price.Value,
                            ValidityBeginUtc = pp.ValidityBeginUtc,
                            ValidityEndUtc = pp.ValidityEndUtc,
                        }).ToList(),
                    }).ToList();

            getPriceListElementsResult.TotRec = (int)totRec.Value;
            getPriceListElementsResult.CurrentPage = currentPage;
            return getPriceListElementsResult;
        }

        public List<Currency> GetCurrencies()
        {
            return dal.Context.GetCurrencies().Select(c => new Currency
            {
                CurrencyID = c.CurrencyID,
                CurrencyCode = c.CurrencyCode,
                EnglishName = c.EnglishName,
            }).ToList();
        }

        //////public GetContractsResult GetContracts(string customerCode = null, string categoryCode = null, int? contractID = null, string companyCode = null, string brandCode = null, int? statusID = null, string description = null, string firstname = null, string lastname = null, string businessname = null, string username = null, string fiscalcode = null, string vatnumber = null, string countryCode = null, string orderCode = null, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null, bool countOnly = false, string contractCode = null)
        //////{
        //////    var result = new GetContractsResult();
        //////    var totRec = new ObjectParameter("TotRec", typeof(int));

        //////    result.Contracts = dal.Context.GetContracts(customerCode, categoryCode, contractID, companyCode, brandCode, statusID, description, firstname, lastname, businessname, username, fiscalcode, vatnumber, countryCode, orderCode, sortBy, sortMode, currentPage, pageSize, countOnly, contractCode, totRec).Select(contract => new ContractInfo
        //////    {
        //////        //ContractID = contract.ContractID,
        //////        ContractCode = contract.ContractCode,
        //////        CustomerCode = contract.CustomerCode,
        //////        FirstName = contract.FirstName,
        //////        LastName = contract.LastName,
        //////        BusinessName = contract.BusinessName,
        //////        Username = contract.UserName,
        //////        CompanyCode = contract.CompanyCode,
        //////        BrandCode = contract.BrandCode,
        //////        BrandName = contract.BrandName,
        //////        Description = contract.Description,
        //////        CategoryCodes = new List<string>() { contract.ProductCategoryCode },
        //////        ContractStatusID = contract.StatusID,
        //////        ActivatedOnUtc = contract.ActivatedOnUtc,
        //////        ExpiresOnUtc = contract.ExpiresOnUtc,
        //////        DeactivatedOnUtc = contract.DeactivatedOnUtc
        //////    }).ToList();

        //////    result.TotRec = (int)totRec.Value;
        //////    result.CurrentPage = currentPage;
        //////    return result;

        //////}

        public GetServiceContractsAdminResult GetServiceContractsAdmin(
            string companyCode = null, string brandCode = null, string contractCode = null,
            string username = null, int? contractStatusID = null, bool? isProcessing = null,
            string firstName = null, string lastName = null, string businessName = null,
            string fiscalCode = null, string vatNumber = null, string countryCode = null,
            string onlyWithElementsWithStatusID = null,
            DateTime? activationDateUtcBegin = null, DateTime? activationDateUtcEnd = null,
            DateTime? renewalDateUtcBegin = null, DateTime? renewalDateUtcEnd = null,
            DateTime? expiresOnUtcBegin = null, DateTime? expiresOnUtcEnd = null,
            DateTime? deactivatedOnUtcBegin = null, DateTime? deactivatedOnUtcEnd = null,
            string sortBy = null, string sortMode = null,
            int? currentPage = null, int? pageSize = null, bool? countOnly = null)
        {
            var result = new GetServiceContractsAdminResult();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            result.ServiceContracts =
                dal.Context.GetServiceContractsAdmin(companyCode, brandCode, contractCode, username, contractStatusID, isProcessing,
                                                     firstName, lastName, businessName, fiscalCode, vatNumber, countryCode,
                                                     onlyWithElementsWithStatusID, activationDateUtcBegin, activationDateUtcEnd,
                                                     renewalDateUtcBegin, renewalDateUtcEnd,
                                                     expiresOnUtcBegin, expiresOnUtcEnd,
                                                     deactivatedOnUtcBegin, deactivatedOnUtcEnd,
                                                     sortBy, sortMode, currentPage, pageSize, countOnly, totRec)
                    .Select(c => new ServiceContractAdmin()
                    {
                        ActivatedOnUtc = c.ActivatedOnUtc,
                        BrandCode = c.BrandCode,
                        BrandName = c.BrandName,
                        BusinessName = c.BusinessName,
                        CompanyCode = c.CompanyCode,
                        CompanyName = c.CompanyName,
                        ContractCode = c.ContractCode,
                        ContractStatusID = c.ContractStatusID,
                        CustomerCode = c.CustomerCode,
                        Description = c.Description,
                        ExpiresOnUtc = c.ExpiresOnUtc,
                        FirstName = c.FirstName,
                        IsProcessing = c.IsProcessing,
                        LastName = c.LastName,
                        MainCategoryCode = c.MainCategoryCode,
                        Username = c.Username
                    }).ToList();

            result.TotRec = (int)totRec.Value;
            result.CurrentPage = currentPage;
            return result;
        }

        public ServiceContractDetailAdmin GetServiceContractDetailsAdmin(string contractCode, bool? includeCancelledContractElements = null)
        {
            var result = new ServiceContractDetailAdmin();

            //Get Master
            result = GetServiceContractsAdmin(contractCode: contractCode).ServiceContracts
                .Select(c => new ServiceContractDetailAdmin()
                {
                    ActivatedOnUtc = c.ActivatedOnUtc,
                    BrandCode = c.BrandCode,
                    BrandName = c.BrandName,
                    BusinessName = c.BusinessName,
                    CompanyCode = c.CompanyCode,
                    CompanyName = c.CompanyName,
                    ContractCode = c.ContractCode,
                    ContractStatusID = c.ContractStatusID,
                    CustomerCode = c.CustomerCode,
                    Description = c.Description,
                    ExpiresOnUtc = c.ExpiresOnUtc,
                    FirstName = c.FirstName,
                    IsProcessing = c.IsProcessing,
                    LastName = c.LastName,
                    MainCategoryCode = c.MainCategoryCode,
                    Username = c.Username
                }).FirstOrDefault();

            if (result != null)
            {
                //Get Details
                result.ContractElements = dal.Context.GetServiceContractDetailsAdmin(contractCode, includeCancelledContractElements).Select(c => new ServiceContractElementAdmin()
                {
                    ContractElementID = c.ContractElementID,
                    ActivatedOnUtc = c.ActivatedOnUtc,
                    ContractElementStatusID = c.StatusID,
                    Description = c.Description,
                    ExpiresOnUtc = c.ExpiresOnUtc,
                    //IsManuallyProvisioned = c.IsManuallyProvisioned,
                    IsProcessing = c.IsProcessing,
                    IsRoot = c.IsRoot,
                    //Periods = c.Periods,
                    //PeriodTypeID = c.PeriodTypeID,
                    ProductCode = c.ProductCode,
                    Quantity = c.Quantity
                }).ToList();

                //Get Notes
                result.Notes = dal.Context.GetServiceContractNotes(contractCode).Select(n => new ServiceContractNote()
                {
                    ContractElementID = n.ContractElementID,
                    InsertedOnUtc = n.InsertedOnUtc,
                    Text = n.Text,
                    Username = n.Username
                }).ToList();

                result.Orders = GetContractOrders(contractCode);
            }

            return result;
        }

        public string GetBillingProductCode(string productCode, string companyCode, int pricingTypeID)
        {
            return dal.Context.GetBillingProductCode(productCode, companyCode, pricingTypeID).Single();
        }

        public ContractInfo GetContract(string contractCode)
        {
            var contract = dal.Context.GetContract(contractCode).SingleOrDefault();
            if (contract == null)
            {
                return null;
            }

            return new ContractInfo
            {
                //ContractID = contract.ContractID,
                ContractCode = contract.ContractCode,
                CustomerCode = contract.CustomerCode,
                FirstName = contract.FirstName,
                LastName = contract.LastName,
                BusinessName = contract.BusinessName,
                Username = contract.UserName,
                CompanyCode = contract.CompanyCode,
                BrandCode = contract.BrandCode,
                BrandName = contract.BrandName,
                Description = contract.Description,
                CategoryCodes = new List<string>() { contract.MainCategoryCode },
                ContractStatusID = contract.StatusID,
                ActivatedOnUtc = contract.ActivatedOnUtc,
                ExpiresOnUtc = contract.ExpiresOnUtc,
                DeactivatedOnUtc = contract.DeactivatedOnUtc
            };
        }

        public List<OrderInfo> GetContractOrders(string contractCode)
        {
            return dal.Context.GetContractOrders(contractCode).Select(order => new OrderInfo
            {
                OrderCode = order.OrderCode,
                //OrderID = order.OrderID,
                CustomerCode = order.CustomerCode,
                Username = order.UserName,
                FirstName = order.FirstName,
                LastName = order.LastName,
                BusinessName = order.BusinessName,
                CompanyCode = order.CompanyCode,
                BrandCode = order.BrandCode,
                BrandName = order.BrandName,
                Status = (OrderStatus)order.StatusID,
                BillingStatus = (OrderBillingStatus)order.BillingStatusID,
                TotalPriceBeforeVat = order.TotalPriceBeforeVat,
                TotalPriceWithVat = order.TotalPriceWithVat,
                PaymentPrice = order.PaymentPrice,
                InsertedOnUtc = order.CreatedOnUtc,
                ProcessedOnUtc = order.ProcessedOnUct,
                PaidOnUtc = order.PaidOnUtc,
                MainCategoryCode = order.MainCategoryCode,
                Description = order.Description,
                CurrencyCode = order.CurrencyCode
            }).ToList();
        }

        //public List<ContractElement> GetContractElements(string contractCode)
        //{
        //    var elements = new List<ContractElement>();

        //    foreach (var element in dal.Context.GetContractElements(contractCode))
        //    {
        //        var serviceIDsByProvisioningType = new Dictionary<int, List<int>>();
        //        var servicesForElement = new List<ServiceInfo>();
        //        if (!String.IsNullOrWhiteSpace(element.ServiceIDs))
        //        {
        //            foreach (var service in deliverDal.Context.GetServices(element.ServiceIDs))
        //            {
        //                if (!serviceIDsByProvisioningType.ContainsKey(service.ProvisioningTypeID))
        //                {
        //                    serviceIDsByProvisioningType[service.ProvisioningTypeID] = new List<int>();
        //                }
        //                serviceIDsByProvisioningType[service.ProvisioningTypeID].Add(service.ServiceID);
        //            }

        //            foreach (var provisioningGroup in serviceIDsByProvisioningType)
        //            {
        //                servicesForElement.AddRange(GetSpecializedServices(provisioningGroup.Key, provisioningGroup.Value));
        //            }
        //        }
        //        elements.Add(new ContractElement
        //        {
        //            IsRoot = element.IsRoot.Value,
        //            Description = element.Description,
        //            ContractElementStatusID = element.StatusID,
        //            ActivatedOnUtc = element.ActivatedOnUtc,
        //            ExpiresOnUtc = element.ExpiresOnUtc,
        //            DeactivatedOnUtc = element.DeactivatedOnUtc,
        //            Services = servicesForElement,
        //            ProductCode = element.ProductCode,
        //            ProductName = element.Name,
        //            Quantity = element.Quantity
        //        });
        //    }

        //    return elements;
        //}

        //private List<ServiceInfo> GetSpecializedServices(int provisioningTypeID, List<int> serviceIDs)
        //{
        //    var searchIDs = String.Join(",", serviceIDs);
        //    var provisioningType = (ProvisioningGateway.ProvisioningType)provisioningTypeID;
        //    switch (provisioningType)
        //    {
        //        case ProvisioningGateway.ProvisioningType.DomainDNS:
        //            return deliverDal.Context.GetDnsServices(searchIDs).Select(service => new DnsServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                ZoneName = service.ZoneName,
        //                AliasHost = service.AliasHost
        //            }).Cast<ServiceInfo>().ToList();
        //        case ProvisioningGateway.ProvisioningType.PECDomainCertification:
        //            return deliverDal.Context.GetDomainCertificationServices(searchIDs).Select(service => new DomainCertificationServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                DomainCertificationTypeID = service.DomainCertificationTypeID,
        //                DomainName = service.DomainName,
        //                DomainTld = service.DomainTld
        //            }).Cast<ServiceInfo>().ToList();
        //        case ProvisioningGateway.ProvisioningType.PECExternalDomainCertification:
        //            return deliverDal.Context.GetExternalDomainCertificationServices(searchIDs).Select(service => new DomainCertificationServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                DomainCertificationTypeID = service.DomainCertificationTypeID,
        //                DomainName = service.DomainName,
        //                DomainTld = service.DomainTld
        //            }).Cast<ServiceInfo>().ToList();
        //        case ProvisioningGateway.ProvisioningType.Domain:
        //            return deliverDal.Context.GetDomainServices(searchIDs).Select(service => new DomainServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                DomainName = service.DomainName,
        //                DomainTld = service.DomainTld,
        //                IsParked = service.IsParked,
        //                AuthoritativeDNS1 = service.AuthoritativeDNS1,
        //                AuthoritativeDNS2 = service.AuthoritativeDNS2,
        //                AuthoritativeDNS3 = service.AuthoritativeDNS3,
        //                AuthoritativeDNS4 = service.AuthoritativeDNS4
        //            }).Cast<ServiceInfo>().ToList();
        //        case ProvisioningGateway.ProvisioningType.WebHosting:
        //            return deliverDal.Context.GetHostingServices(searchIDs).Select(service => new HostingServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                HasPlesk = service.HasPlesk,
        //                HasFtp = service.HasFtp
        //            }).Cast<ServiceInfo>().ToList();
        //        case ProvisioningGateway.ProvisioningType.Mailbox:
        //            return deliverDal.Context.GetMailboxServices(searchIDs).Select(service => new MailboxServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                MailboxName = service.MailboxName
        //            }).Cast<ServiceInfo>().ToList();
        //        case ProvisioningGateway.ProvisioningType.PECMailbox:
        //            return deliverDal.Context.GetPECMailboxServices(searchIDs).Select(service => new PECMailboxServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                PECMailboxName = service.PECMailboxName
        //            }).Cast<ServiceInfo>().ToList();
        //        case ProvisioningGateway.ProvisioningType.DomainRedirect:
        //            return deliverDal.Context.GetRedirectServices(searchIDs).Select(service => new RedirectServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                RedirectUrl = service.RedirectUrl
        //            }).Cast<ServiceInfo>().ToList();
        //        case ProvisioningGateway.ProvisioningType.SQLServer:
        //            return deliverDal.Context.GetSqlServerDBServices(searchIDs).Select(service => new SqlServerDBServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                Hostname = service.Hostname,
        //                Username = service.Username
        //            }).Cast<ServiceInfo>().ToList();
        //        case ProvisioningGateway.ProvisioningType.MySQL:
        //            return deliverDal.Context.GetMySqlDBServices(searchIDs).Select(service => new MySqlDBServiceInfo
        //            {
        //                ProvisioningTypeID = provisioningTypeID,
        //                Hostname = service.Hostname,
        //                Username = service.Username
        //            }).Cast<ServiceInfo>().ToList();
        //        default:
        //            throw new InvalidOperationException(String.Format("No specialized service table found in ArubaDelivery for ProvisioningType of \"{0}\".", provisioningType.ToString()));
        //    }
        //}

        public List<ContractElementDetail> GetContractElementsDetail(int contractID)
        {
            return dal.Context.GetContractElementsDetail(contractID).Select(x => new ContractElementDetail
            {
                ActivatedOnUtc = x.ActivatedOnUtc,
                ContractElementID = x.ContractElementID,
                ContractID = x.ContractID,
                ExpiresOnUtc = x.ExpiresOnUtc,
                DeactivatedOnUtc = x.DeactivatedOnUtc,
                ParentContractElementID = x.ParentContractElementID,
                ProvisioningParamaters = dal.Context.GetProductProvisioningTypesByProductID(x.ProductID)
                            .Select(y => y.PrevisioningTypeID).ToList(),
                ProductID = x.ProductID,
                Quantity = x.Quantity,
                StatusID = x.StatusID,
                Description = x.Description,
                ProductVariantCode = x.ProductVariantCode,
            }).ToList();
        }

        public List<OrderElementCorrelation> GetOrderElementsCorrelationByOrderID(string orderCode)
        {
            return dal.Context.GetOrderElementsNumberByOrderID(orderCode).Select(oe => new OrderElementCorrelation
            {
                ElementNumber = oe.ElementNumber,
                ParentElementNumber = oe.ParentElementNumber,
            }).ToList();
        }

        public List<ContractElementProvisioningParameter> GetContractElementProvisioningParametersByContractID(List<int> contractIDs)
        {
            return dal.Context.GetOrderElementProvisioningParametersByContractID(String.Join(",", contractIDs)).Select(x => new ContractElementProvisioningParameter
            {
                ContractElementID = x.ContractElementID.GetValueOrDefault(0),
                ContractID = x.ContractID,
                ProductID = x.ProductID,
                ParameterName = x.ParameterName,
                ParameterValue = x.ParameterValue,
                ProvisioningTypeID = x.ProvisioningTypeID,
                Quantity = x.Quantity,
                ActivatedOnUtc = x.ActivatedOnUtc,
                ExpiresOnUtc = x.ExpiresOnUtc,
                DeactivatedOnUtc = x.DeactivatedOnUtc,
                CustomerID = x.CustomerID,
                CompanyID = x.CompanyID
            }).ToList();
        }

        public List<InternalProvisioningParameter> GetProductInternalProvisioningParametersByContractID(List<int> contractIDs)
        {
            return dal.Context.GetProductInternalProvisioningParametersByContractID(String.Join(",", contractIDs)).Select(x => new InternalProvisioningParameter
            {
                ProductID = x.ProductID,
                ParameterName = x.ParameterName,
                ParameterValue = x.ParameterValue,
                ProvisioningTypeID = x.ProvisioningTypeID,
            }).ToList();
        }

        public List<ProductPricing> GetPriceListElementsBy_PriceListCode_ProductCode_PricingType(string priceListCode, string productCode, int pricingTypeID)
        {
            var result = dal.Context.GetPriceListElementsBy_PriceListCode_ProductCode_PricingType(priceListCode, productCode, pricingTypeID)
                .Select(xx =>
                    new ProductPricing
                    {
                        DurationPeriods = xx.DurationPeriods,
                        MaxDurationPeriods = xx.MaxDurationPeriods,
                        PeriodTypeID = xx.PeriodTypeID,
                        Price = xx.Price,
                        PriceListElementID = xx.PriceListElementID,
                        PricingTypeID = xx.PricingTypeID,
                        StatusID = xx.StatusID
                    }
                ).ToList();

            return result;
        }

        public List<PriceList> GetPriceListBy_BrandID_Name(string brandCode, string name)
        {
            var getpriceList_result = dal.Context.GetPriceListBy_BrandCode_Name(brandCode, name).ToList();

            var listPriceList = getpriceList_result.Select(x => new PriceList
            {
                BrandCode = x.BrandCode,
                BrandName = x.BrandName,
                CompanyCode = x.CompanyCode,
                CurrencyCode = x.CurrencyCode,
                CurrencyEnglishName = x.CurrencyEnglishName,
                Name = x.Name,
                PriceListCode = x.PriceListCode,
            }).ToList();

            return listPriceList;
        }

        public List<string> GetUnPaidOrders(int brandID, int maxNoOfDays)
        {
            List<string> result = dal.Context.GetUnPaidOrders(brandID, maxNoOfDays).ToList();

            return result;
        }

        public List<OrderPaymentRemind> GetOrderPaymentReminds(string brandCode, int dayPeriod)
        {
            return dal.Context.GetPaymentOrderReminds(brandCode, dayPeriod).Select(p => new OrderPaymentRemind()
            {
                CreatedOnUtc = p.CreatedOnUtc.GetValueOrDefault(),
                Description = p.Description,
                OrderID = p.OrderID,
                ProductCategoryCode = p.ProductCategoryCode,
                TotalPriceWithVat = p.TotalPriceWithVat,
                CustomerEmail = p.Email,
                CustomerCode = p.CustomerCode
            }).ToList();
        }

        public List<ExpiringContract> GetExpiringContracts(int brandID, int maxMonthsBeforeExpiration)
        {
            var expiryMonthDate = DateTime.UtcNow.AddMonths(maxMonthsBeforeExpiration);
            var expirySearchDate = new DateTime(expiryMonthDate.Year, expiryMonthDate.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(1);
            return dal.Context.GetExpiringContracts(brandID, expirySearchDate).Select(contract => new ExpiringContract
            {
                ContractID = contract.ContractID,
                CustomerCode = contract.CustomerCode,
                Description = contract.Description,
                ExpiresOnUtc = contract.ExpiresOnUtc,
                Email = contract.Email,
                UserName = contract.Username
            }).ToList();
        }

        public GetPriceModifierRulesResult GetPriceModifierRules(string priceListCode, string brandCode, string productOrProvisioningParameterTextFilter = null,
            int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var getPriceModifierRulesResult = new GetPriceModifierRulesResult();

            var totRec = new ObjectParameter("TotRec", typeof(int));

            getPriceModifierRulesResult.PriceModifierRules =
                dal.Context.GetPriceModifierRules(priceListCode, brandCode, productOrProvisioningParameterTextFilter, currentPage, pageSize, sortBy, sortMode, totRec)
                    .Select(pmr => new PriceModifierRuleInfo
                    {
                        PriceModifierRuleID = pmr.PriceModifierRuleID,
                        ProductCode = pmr.ProductCode,
                        ProductName = pmr.ProductName,
                        ParentProductCode = pmr.ParentProductCode,
                        ParentProductName = pmr.ParentProductName,
                        CategoryCode = pmr.CategoryCode,
                        CategoryName = pmr.CategoryName,
                        ParentCategoryCode = pmr.ParentCategoryCode,
                        ParentCategoryName = pmr.ParentCategoryName,
                        ProvisioningParameterName = pmr.ProvisioningParameterName,
                        ProvisioningParameterValueExpression = pmr.ProvisioningParameterValueExpression,
                        //DiscountRate = pmr.DiscountRate,
                        Price = pmr.Price.Value,
                        PricingTypeID = pmr.PricingTypeID.Value,
                        PricingType = pmr.PricingTypesDescription,
                        CustomModifier = pmr.CustomModifier
                    }).ToList();

            getPriceModifierRulesResult.TotRec = (int)totRec.Value;
            getPriceModifierRulesResult.CurrentPage = currentPage;
            return getPriceModifierRulesResult;
        }

        public bool IsCompanyAndBrandMatching(string companyCode, string brandCode)
        {
            ObjectParameter isMatching = new ObjectParameter("IsMatching", typeof(bool));
            dal.Context.GetCompanyAndBrandMatching(companyCode, brandCode, isMatching);
            return (bool)isMatching.Value;
        }

        public List<ProductCategory> GetProductCategories(string companyCode = null)
        {
            List<ProductCategory> productcategoryList = new List<ProductCategory>();
            productcategoryList = dal.Context.GetProductCategories(companyCode).Select(x => new ProductCategory
            {
                Name = x.Name,
                ProductCategoryCode = x.ProductCategoryCode,
                ProductCategoryID = x.ProductCategoryID,
            }).ToList();

            return productcategoryList;
        }

        public List<BaseConfiguration> GetBaseConfigurations(string brandCode, int? categoryID = null)
        {
            var configurations = dal.Context.GetBaseConfigurations(brandCode, categoryID)
                .ToDictionary(configuration => configuration.BaseConfigurationID, configuration => new BaseConfiguration
                {
                    MainProductCode = configuration.MainProductCode,
                    CategoryCode = configuration.ProductCategoryCode,
                    Name = configuration.Name,
                    DisplayName = configuration.DisplayName,
                    Products = new List<BaseConfigurationProduct>()
                });

            foreach (var configurationProduct in dal.Context.GetBaseConfigurationProducts(brandCode, categoryID))
            {
                configurations[configurationProduct.BaseConfigurationID].Products.Add(new BaseConfigurationProduct
                {
                    ProductCode = configurationProduct.ProductCode,
                    Quantity = configurationProduct.Quantity
                });
            }

            return configurations.Values.ToList();
        }

        public List<MyDatacenterBaseConfiguration> GetAllMyDatacenterBaseConfigurations(bool forceUpdateCache = false)
        {

            if (_myDatacenterBaseConfigurations == null || forceUpdateCache)
            {
                lock (lockGetMyDatacenterBaseConfiguration)
                {
                    if (_myDatacenterBaseConfigurations == null || forceUpdateCache)
                    {
                        _myDatacenterBaseConfigurations = dal.Context.GetAllMyDatacenterBaseConfigurations()
                        .Select(c => new MyDatacenterBaseConfiguration()
                        {
                            ServerAddonName = c.ServerAddonName,
                            ServerAddonProductCategoryCode = c.ServerAddonProductCategoryCode,
                            ServerAddonProductCode = c.ServerAddonProductCode,
                            ServerAddonProductId = c.ServerAddonProductId,
                            ServerAddonQuantity = 0,
                            ServerHardwareProductCode = c.ServerHardwareProductCode,
                            ServerHardwareProductId = c.ServerHardwareProductId,
                            StartDate = c.StartDate ?? DateTime.MinValue,
                            TechnorailArticleId = c.TechnorailArticleId,
                            ServerCategoryCode = c.ServerCategoryCode
                        }).ToList();
                    }
                }
            }

            return _myDatacenterBaseConfigurations;
        }

        public ProductBase GetProductByTechnorailArticleId(int articleId)
        {
            var res = dal.Context.GetProductByTechnorailArticleId(articleId).FirstOrDefault();
            if (res == null)
                return null;

            return new ProductBase
            {
                ProductCategoryCode = res.ProductCategoryCode,
                ProductCode = res.ProductCode,
                ProductName = res.Name,
                ProductCategoryName = res.ProductCategoryCode,
                ProductID = res.ProductId
            };
        }

        public Dictionary<string, int> GetProductTechnorailMappingArticleIDs(List<string> productCodes)
        {
            return dal.Context.GetProductTechnorailMappingArticleIDs(String.Join(",", productCodes))
                .ToDictionary(k => k.ProductCode, v => v.TechnorailID);
        }

        public Dictionary<int, int> GetProductTechnorailMappingProductIDs(List<string> articleIDs)
        {
            return dal.Context.GetProductTechnorailMappingProductIDs(String.Join(",", articleIDs)).ToDictionary(k => k.ProductID, v => v.TechnorailID);
        }

        public List<GetProductTechnorailMappingProductsByArticleIdsResult> GetProductTechnorailMappingProductsByArticleIds(List<string> articleIDs)
        {
            return dal.Context.GetProductTechnorailMappingProductIDs(String.Join(",", articleIDs))
                .Select(r => new GetProductTechnorailMappingProductsByArticleIdsResult()
                {
                    ProductCategoryCode = r.ProductCategoryCode,
                    ProductCode = r.ProductCode,
                    ProductId = r.ProductID,
                    TechnorailId = r.TechnorailID
                }).ToList();
        }

        public int GetProductTechnorailMappingBundleID(string serviceClassCode, string serverTypeCode, string bandwidthCode)
        {
            return dal.Context.GetProductTechnorailMappingBundleID(serverTypeCode, serviceClassCode, bandwidthCode).FirstOrDefault().Value;
        }

        public Dictionary<string, OrderElementType> GetProductTechnorailMappingElementTypes(List<string> productCodes)
        {
            return dal.Context.GetProductTechnorailMappingElementTypes(String.Join(",", productCodes))
                .ToDictionary(k => k.ProductCode, v => (OrderElementType)v.TechnorailID);
        }

        public List<ProductFamilyCategory> GetProductFamilyCategories(string categoryCode = null, bool isSecondary = false)
        {
            return dal.Context.GetProductFamilyCategories(this.CompanyID, categoryCode, isSecondary).Select(pfc => new ProductFamilyCategory
            {
                ProductFamilyCategoryID = pfc.ProductFamilyCategoryID,
                ProductCategoryID = pfc.ProductCategoryID,
                ProductFamilyID = pfc.ProductFamilyID,
                IsSecondary = pfc.IsSecondary,
            }).ToList();
        }

        public int Get_ProductFamilyID_By_CategoryCode(string categoryCode)
        {
            var productFamilyCategories_List = this.GetProductFamilyCategories(categoryCode);
            var categories = this.dal.Context.GetCategoriesTree(categoryCode).OrderBy(c => c.Level);
            foreach (var category in categories)
            {
                var productFamily = productFamilyCategories_List
                    .Where(pfc => pfc.ProductCategoryID == category.ProductCategoryID)
                    .SingleOrDefault();

                if (productFamily != null)
                {
                    return productFamily.ProductFamilyID;
                }
            }

            throw new ArgumentException("ProductFamilyID not exists for categoryCode [" + categoryCode + "]");
        }

        public decimal GetRemainingPaymentForOrder(string orderCode)
        {
            ObjectParameter remainingPayment = new ObjectParameter("RemainingPayment", typeof(decimal));
            dal.Context.GetRemainingPaymentForOrder(orderCode, remainingPayment);
            return (decimal)remainingPayment.Value;
        }

        public void SplitDedicatedServerOrderArticlesByAdditionalCost(Dictionary<int, string> articleMappings, DTO.DedicatedServerOrder order, List<ServerDetailsInfoElement> oldServerOrder)
        {
            int[] NonSplitedArticleIds = { 2351, 2106 };

            var articles = order.ListOfProducts[0].Articles;
            var newArticles = new List<DTO.ArticleInfo>();

            foreach (var article in articles.ListOfArticles)
            {
                Aruba.Common.Extensions.DTO.AdditionalCostInfo additionalCost = null;

                if(!articleMappings.Any(x => x.Key == article.ProductID))
                {
                    continue;
                }

                var productCode = articleMappings[article.ProductID];

                order.AdditionalCost.TryGetValue(productCode.ToUpperInvariant(), out additionalCost);

                if (additionalCost != null && (additionalCost.NumberofUnits > 0))
                {
                    var articleWithAdditionalCost = new DTO.ArticleInfo
                    {
                        Attributes = new List<DTO.AttributeInfo>(article.Attributes),
                        Description = article.Description,
                        ParentRowID = article.ParentRowID,
                        Prices = new List<DTO.PriceInfo>(article.Prices),
                        ProductID = article.ProductID,
                        ProductCode = article.ProductCode,
                        RowOrderID = article.RowOrderID,
                        Quantity = additionalCost.NumberofUnits,
                        TotalQuantity = article.Quantity,
                        Duration = article.Duration,
                        IsRenew = additionalCost.IsRenew,
                        FuturePrice = article.FuturePrice
                    };

                    if (additionalCost.SkipActivationPrice)
                    {
                        var activationPrice = articleWithAdditionalCost.Prices.FirstOrDefault(p => p.Type == (int)DTO.PaymentTypes.OneTime);
                        if (activationPrice != null)
                            activationPrice.Value = decimal.Zero;
                    }

                    articleWithAdditionalCost.Prices.Add(new DTO.PriceInfo
                    {
                        Type = (int)DTO.PaymentTypes.OneTimeRenewAdditionalCost,
                        Value = additionalCost.AdditionalUnitCost * order.AdditionalCostDuration
                    });

                    newArticles.Add(articleWithAdditionalCost);

                    if (NonSplitedArticleIds.All(x => x != article.ProductID) && article.Quantity > additionalCost.NumberofUnits)
                    {
                        // these are articles present in the old order so they are renewed (IsRenew = true)
                        article.Quantity -= additionalCost.NumberofUnits;
                        article.IsRenew = true;
                        newArticles.Add(article);
                    }
                }
                else
                {
                    if (oldServerOrder.Any(x => x.ProductCode != null && x.ProductCode.ToUpperInvariant() == productCode.ToUpperInvariant()))
                    {
                        var activationPrice = article.Prices.FirstOrDefault(p => p.Type == (int)DTO.PaymentTypes.OneTime);
                        if (activationPrice != null)
                            activationPrice.Value = decimal.Zero;

                        article.IsRenew = true;
                    }

                    article.TotalQuantity = article.Quantity;

                    newArticles.Add(article);
                }


            }

            articles.ListOfArticles = newArticles;
        }

        public void SplitDedicatedServerOrderArticlesByAdditionalCostAsIs(Dictionary<int, string> articleMappings, DTO.DedicatedServerOrder order, List<ServerDetailsInfoElement> oldServerOrder)
        {
            var renewDedicatedServerExpirationDayDelay = Convert.ToInt32(ConfigurationManager.AppSettings["ArubaDedicatedServerExpirationDelay"] ?? "1");
            int[] NonSplitedArticleIds = { 2351, 2106 };

            var articles = order.ListOfProducts[0].Articles;
            var newArticles = new List<DTO.ArticleInfo>();

            foreach (var article in articles.ListOfArticles)
            {
                Aruba.Common.Extensions.DTO.AdditionalCostInfo additionalCost = null;

                //Mapped Articles will be evaluated. Unmapped are added as is
                if (articleMappings.Any(x => x.Key == article.ProductID))
                {
                    var productCode = articleMappings[article.ProductID];

                    order.AdditionalCost.TryGetValue(productCode.ToUpperInvariant(), out additionalCost);

                    if (additionalCost != null && (additionalCost.NumberofUnits > 0))
                    {
                        var articleWithAdditionalCost = new DTO.ArticleInfo
                        {
                            Attributes = new List<DTO.AttributeInfo>(article.Attributes),
                            Description = article.Description,
                            ParentRowID = article.ParentRowID,
                            Prices = new List<DTO.PriceInfo>(article.Prices),
                            ProductID = article.ProductID,
                            ProductCode = article.ProductCode,
                            RowOrderID = article.RowOrderID,
                            Quantity = additionalCost.NumberofUnits,
                            TotalQuantity = article.Quantity,
                            Duration = article.Duration,
                            IsRenew = additionalCost.IsRenew,
                            FuturePrice = article.FuturePrice
                        };

                        if (additionalCost.SkipActivationPrice)
                        {
                            var activationPrice = articleWithAdditionalCost.Prices.FirstOrDefault(p => p.Type == (int)DTO.PaymentTypes.OneTime);
                            if (activationPrice != null)
                                activationPrice.Value = decimal.Zero;
                        }

                        articleWithAdditionalCost.Prices.Add(new DTO.PriceInfo
                        {
                            Type = (int)DTO.PaymentTypes.OneTimeRenewAdditionalCost,
                            Value = additionalCost.AdditionalUnitCost * order.AdditionalCostDuration
                        });

                        newArticles.Add(articleWithAdditionalCost);

                        if (NonSplitedArticleIds.All(x => x != article.ProductID) && article.Quantity > additionalCost.NumberofUnits)
                        {
                            // these are articles present in the old order so they are renewed (IsRenew = true)
                            article.Quantity -= additionalCost.NumberofUnits;
                            article.IsRenew = true;
                            newArticles.Add(article);
                        }
                    }
                    else
                    {
                        if (oldServerOrder.Any(x => x.ProductCode != null && x.ProductCode.ToUpperInvariant() == productCode.ToUpperInvariant()))
                        {
                            var activationPrice = article.Prices.FirstOrDefault(p => p.Type == (int)DTO.PaymentTypes.OneTime);
                            if (activationPrice != null)
                                activationPrice.Value = decimal.Zero;

                            article.IsRenew = true;
                        }

                        article.TotalQuantity = article.Quantity;

                        newArticles.Add(article);
                    }

                }
                else
                {
                    //Adding the article as is:
                    var currentArticle = oldServerOrder.Where(x => x.RealArticleId == article.ProductID).FirstOrDefault(); //ProductID is the ArticleID!!!
                    DTO.ArticleInfo articleToBeInserted = article;

                    if (currentArticle != null && !currentArticle.IsUpgrade && !currentArticle.FuturePrice.HasValue && currentArticle.ServerExpiration.HasValue)
                    {
                        try
                        {
                            //---- Conguaglio per articoli fuori catalogo ----//
                            var oldUnitPrice = currentArticle.Price ?? 0 / currentArticle.Duration;

                            if (oldUnitPrice < currentArticle.UnitPrice)
                            {
                                decimal conguaglio = currentArticle.UnitPrice ?? 0 - oldUnitPrice;
                                int mesiConguaglio = new Aruba.Common.Extensions.DedicatedServerRenewOrderModifiers.DedicatedServerRenewOrderModifier().GetMissingMonthsToExpirationDate(currentArticle.ServerExpiration.Value, DateTime.UtcNow, renewDedicatedServerExpirationDayDelay);

                                var articleWithAdditionalCost = new DTO.ArticleInfo
                                {
                                    Attributes = new List<DTO.AttributeInfo>(article.Attributes),
                                    Description = article.Description,
                                    ParentRowID = article.ParentRowID,
                                    Prices = new List<DTO.PriceInfo>(article.Prices),
                                    ProductID = article.ProductID,
                                    ProductCode = article.ProductCode,
                                    RowOrderID = article.RowOrderID,
                                    Quantity = article.Quantity,
                                    TotalQuantity = article.Quantity,
                                    Duration = article.Duration,
                                    IsRenew = false,
                                    FuturePrice = article.FuturePrice
                                };

                                articleWithAdditionalCost.Prices.Add(new DTO.PriceInfo
                                {
                                    Type = (int)DTO.PaymentTypes.OneTimeRenewAdditionalCost,
                                    Value = conguaglio * mesiConguaglio
                                }); ;

                                articleToBeInserted = articleWithAdditionalCost;
                }
            }
                        catch { /* CONGUAGLIO NON CALCOLATO*/ }

                    }

                    newArticles.Add(articleToBeInserted);
                }
            }

            articles.ListOfArticles = newArticles;
        }

        public static void InitializeProductTechnorailMappings(UserContext userContext)
        {
            var readModelInterface = new COMM_ReadModelInterface(userContext);
            readModelInterface.InitializeCatalogData(null, null);
        }

        public DTO.OrderToDedicatedServerOrderMappingResult MapOrderToDedicatedServerOrder(DTO.OrderInternal newOrder, List<ServerDetailsInfoElement> dedicatedServerItems = null)
        {
            InitializeProductTechnorailMappings(UserContext);

            const int DEDICATED_SERVER_ORDER_ARTICLEID = 35;
            const int HOUSING_ORDER_ARTICLEID = 374;

            var isRenewal = dedicatedServerItems != null;
            var anagraficaID = newOrder.CustomerCode.ToIntNull();

            var orderElements = newOrder.OrderElements;
            var orderProductCodes = String.Join(",", orderElements.Select(element => element.ProductCode));
            var elementTypeMappings = dal.Context.GetProductTechnorailMappingElementTypes(orderProductCodes).ToDictionary(mapping => mapping.ProductCode.ToUpperInvariantSmart(), mapping => (OrderElementType)mapping.TechnorailID);

            Func<DTO.OrderElementInternal, Predicate<OrderElementType>, bool> elementTypeMappingFinder = (element, predicate) =>
            {
                var elementType = OrderElementType.Undefined;
                elementTypeMappings.TryGetValue(element.ProductCode.ToUpperInvariantSmart(), out elementType);
                return predicate(elementType);
            };

            DTO.OrderElementInternal serverTypeElement = null;
            try
            {
                serverTypeElement = orderElements.Single(element => elementTypeMappingFinder(element,
                    elementType => elementType == OrderElementType.Server || elementType == OrderElementType.Managed || elementType == OrderElementType.WebMatrix));
            }
            catch (InvalidOperationException)
            {
                throw new InvalidOperationException("Order needs to contain exactly one ServerType element.");
            }

            DTO.OrderElementInternal serviceClassElement = null;
            try
            {
                serviceClassElement = orderElements.Single(element => elementTypeMappingFinder(element,
                    elementType => elementType == OrderElementType.Class || elementType == OrderElementType.Housing));
            }
            catch (InvalidOperationException)
            {
                throw new InvalidOperationException("Order needs to contain exactly one ServiceClass element.");
            }

            DTO.OrderElementInternal bandwidthElement = null;
            try
            {
                bandwidthElement = orderElements.Single(element => elementTypeMappingFinder(element,
                    elementType => elementType == OrderElementType.Banda || elementType == OrderElementType.DefaultBanda));
            }
            catch (InvalidOperationException)
            {
                throw new InvalidOperationException("Order needs to contain exactly one Bandwidth element.");
            }

            var serverType = OrderElementType.Undefined;
            if (!elementTypeMappings.TryGetValue(serverTypeElement.ProductCode.ToUpperInvariantSmart(), out serverType))
            {
                throw new InvalidOperationException(String.Format("No suitable element type mapping found for ProductCode: {0}.", serverTypeElement.ProductCode));
            }
            var serviceClassType = OrderElementType.Undefined;
            if (!elementTypeMappings.TryGetValue(serviceClassElement.ProductCode.ToUpperInvariantSmart(), out serviceClassType))
            {
                throw new InvalidOperationException(String.Format("No suitable element type mapping found for ProductCode: {0}.", serviceClassElement.ProductCode));
            }

            var articleMappings = dal.Context.GetProductTechnorailMappingArticleIDs(orderProductCodes).ToDictionary(mapping => mapping.ProductCode.ToUpperInvariantSmart(), mapping => mapping.TechnorailID);
            var specializedArticleMappings = new Dictionary<string, int>();
            switch (serverType)
            {
                case OrderElementType.Server:
                case OrderElementType.Housing:
                    specializedArticleMappings = dal.Context.GetProductTechnorailMappingArticleIDsInDedicatedServer(orderProductCodes).ToDictionary(mapping => mapping.ProductCode.ToUpperInvariantSmart(), mapping => mapping.TechnorailID);
                    break;

                case OrderElementType.Managed:
                    specializedArticleMappings = dal.Context.GetProductTechnorailMappingArticleIDsInManagedServer(orderProductCodes).ToDictionary(mapping => mapping.ProductCode.ToUpperInvariantSmart(), mapping => mapping.TechnorailID);
                    break;

                case OrderElementType.WebMatrix:
                    specializedArticleMappings = dal.Context.GetProductTechnorailMappingArticleIDsInWebMatrix(orderProductCodes).ToDictionary(mapping => mapping.ProductCode.ToUpperInvariantSmart(), mapping => mapping.TechnorailID);
                    break;
            }
            foreach (var mapping in specializedArticleMappings)
            {
                articleMappings[mapping.Key] = mapping.Value;
            }
            var correlationArticleMappings = dal.Context.GetProductTechnorailMappingArticleIDsInCorrelation(serverTypeElement.ProductCode, serviceClassElement.ProductCode, orderProductCodes).ToList();
            foreach (var mapping in correlationArticleMappings)
            {
                articleMappings[mapping.ProductCode.ToUpperInvariantSmart()] = mapping.TechnorailID;
            }

            int? bundleArticleID = dal.Context.GetProductTechnorailMappingBundleID(serverTypeElement.ProductCode, serviceClassElement.ProductCode, bandwidthElement.ProductCode).SingleOrDefault();
            int? bundlePacchettoID = null;
            var bundleArticleIDs = new List<int>();

            if (serviceClassType == OrderElementType.Class)
            {
                if (!bundleArticleID.HasValue)
                {
                    throw new InvalidOperationException(String.Format("No suitable bundle mapping ID found for ServerType: {0}, ServiceClass: {1}, Bandwidth: {2}.",
                        serverTypeElement.ProductCode, serviceClassElement.ProductCode, bandwidthElement.ProductCode));
                }

                bundlePacchettoID = technorailDal.ArubaTechnorailContext.USP_Articoli_GetBundleID(bundleArticleID).SingleOrDefault();
                if (!bundlePacchettoID.HasValue)
                {
                    throw new InvalidOperationException(String.Format("No suitable pacchetto mapping found for BundleID/IDArticolo: {0}.", bundleArticleID));
                }

                bundleArticleIDs = technorailDal.ArubaTechnorailContext.USP_ArticoliPacchetti_GetBundleArticleIDs(bundlePacchettoID).Select(id => id.Value).ToList();
            }

            var orderArticleIDs = String.Join(",", articleMappings.Values);
            var articleDescriptions = technorailDal.ArubaTechnorailContext.USP_Articoli_GetDescrizione(orderArticleIDs).ToDictionary(description => description.IDArticolo, description => description.DescrizioneArt);
            var accessoryPriceSets = technorailDal.ArubaTechnorailContext.USP_Articoli_GetPrices(orderArticleIDs, bundleArticleID, isRenewal).ToDictionary(set => set.IDArticolo);
            var fallbackPriceSets = technorailDal.ArubaTechnorailContext.USP_Articoli_GetFallbackPrices(orderArticleIDs, bundleArticleID, isRenewal).ToDictionary(set => set.IDArticolo);
            var futurePrices = isRenewal
                ? dedicatedServerItems.GroupBy(item => item.RealArticleId).ToDictionary(grouping => grouping.Key, grouping => grouping.First().FuturePrice)
                : null;

            var articles = new List<DTO.ArticleInfo>();
            foreach (var orderElement in orderElements)
            {
                var articleType = OrderElementType.Undefined;
                elementTypeMappings.TryGetValue(orderElement.ProductCode.ToUpperInvariantSmart(), out articleType);

                if (articleType == OrderElementType.Server)
                {
                    continue;
                }

                var articleID = 0;
                if (!articleMappings.TryGetValue(orderElement.ProductCode.ToUpperInvariantSmart(), out articleID))
                {
                    throw new InvalidOperationException(String.Format("No suitable article mapping found for ProductCode: {0}.", orderElement.ProductCode));
                }

                var articleDescription = String.Empty;
                if (!articleDescriptions.TryGetValue(articleID, out articleDescription))
                {
                    throw new InvalidOperationException(String.Format("No description found for ArticleID: {0}.", articleID));
                }

                var articleIsBundleElement = bundleArticleIDs.Contains(articleID);
                var articleIsAccessory = accessoryPriceSets.ContainsKey(articleID);
                var articleIsManagedOrWebMatrix = articleType == OrderElementType.Managed || articleType == OrderElementType.WebMatrix;
                var articleIsCustomBandwidth = (articleType == OrderElementType.Banda || articleType == OrderElementType.DefaultBanda) && !articleIsBundleElement;

                decimal? articlePrice = null;
                decimal? articleActivationPrice = null;
                decimal? articleFuturePrice = null;

                if (isRenewal)
                {
                    futurePrices.TryGetValue(articleID, out articleFuturePrice);
                }

                var articlePrices = articleIsAccessory
                    ? accessoryPriceSets[articleID]
                    : null;

                var articleFallbackPrices = fallbackPriceSets.ContainsKey(articleID)
                    ? fallbackPriceSets[articleID]
                    : null;

                if (articlePrices != null)
                {
                    articlePrice = articlePrices.VariazioneMensileNoleggio.HasValue
                        ? articlePrices.VariazioneMensileNoleggio
                        : articlePrices.PrezzoNoleggio;
                }
                if (!articlePrice.HasValue && articleFallbackPrices != null)
                {
                    if (serviceClassType == OrderElementType.Housing)
                    {
                        articlePrice = articleFallbackPrices.PrezzoVendita;
                    }
                    else if (articleIsCustomBandwidth)
                    {
                        articlePrice = articleFallbackPrices.VariazioneMensileNoleggio.HasValue ? articleFallbackPrices.VariazioneMensileNoleggio.Value : articleFallbackPrices.PrezzoNoleggio;
                    }
                    else
                    {
                        articlePrice = articleFallbackPrices.VariazioneMensileNoleggio.HasValue ? articleFallbackPrices.VariazioneMensileNoleggio : articleFallbackPrices.PrezzoNoleggio;
                    }

                }
                if (!articlePrice.HasValue)
                {
                    throw new InvalidOperationException(String.Format("Cannot determine price for ArticleID: {0}.", articleID));
                }

                if (articleFallbackPrices != null)
                {
                    if (articleIsAccessory || articleIsCustomBandwidth)
                    {
                        articleActivationPrice = articleFallbackPrices.VariazioneAttivazioneNoleggio;
                    }
                    else if (articleType == OrderElementType.Plesk || articleType == OrderElementType.SSL)
                    {
                        articleActivationPrice = articleFallbackPrices.PrezzoAttivazioneNoleggio;
                    }
                    else if (articleID == 899)
                    {
                        //for this Product 899(linux activation) treat normal monthly price as activation price and do not include monthly price.
                        articleActivationPrice = articleFallbackPrices.PrezzoNoleggio;
                        articlePrice = decimal.Zero;
                    }
                }

                var price = new DTO.PriceInfo
                {
                    Type = 0, // monthly
                    Value = articlePrice.Value
                };

                int? quantity = DedicatedServerHelpers.GetFixedQuantityByProductCode(orderElement.ProductCode);

                if (quantity.HasValue && articleFuturePrice.HasValue)
                {
                    articleFuturePrice = articleFuturePrice.Value / quantity.Value;
                }

                var prices = new List<DTO.PriceInfo> { price };

                if (articleActivationPrice.HasValue && articleActivationPrice > 0)
                {
                    prices.Add(new DTO.PriceInfo
                    {
                        Type = 1, // one time
                        Value = articleActivationPrice.Value
                    });
                }

                var elementTypeAttributeValues = new List<string>();
                switch (articleType)
                {
                    case OrderElementType.Banda:
                        elementTypeAttributeValues.Add("BANDA");
                        break;

                    case OrderElementType.DefaultBanda:
                        elementTypeAttributeValues.Add("BANDA");
                        elementTypeAttributeValues.Add("SIBandaDefault");
                        break;

                    case OrderElementType.Managed:
                        elementTypeAttributeValues.Add("MANAGED");
                        break;

                    case OrderElementType.Server:
                        elementTypeAttributeValues.Add("SERVER");
                        break;

                    case OrderElementType.WebMatrix:
                        elementTypeAttributeValues.Add("WEBMATRIX");
                        break;

                    case OrderElementType.OperatingSystem:
                        elementTypeAttributeValues.Add("OS");
                        break;

                    case OrderElementType.Housing:
                        elementTypeAttributeValues.Add("HOUSING");
                        break;

                    case OrderElementType.SSL:
                        elementTypeAttributeValues.Add("SSL");
                        break;

                    default:
                        break;
                }

                if (articleIsAccessory)
                {
                    elementTypeAttributeValues.Add("ACCESSORI");
                }
                if (articleIsBundleElement)
                {
                    elementTypeAttributeValues.Add("PACKAGE_ARTICLE");
                }

                var attributes = new List<DTO.AttributeInfo>();
                foreach (var elementTypeAttributeValue in elementTypeAttributeValues)
                {
                    attributes.Add(new DTO.AttributeInfo
                    {
                        Key = "ElementType",
                        Value = elementTypeAttributeValue
                    });
                }

                articles.Add(new DTO.ArticleInfo
                {
                    ParentRowID = 1, // for grouping - we have only one group
                    ProductID = articleID,
                    Quantity = !quantity.HasValue ? orderElement.Quantity : quantity.Value,
                    Description = articleDescription,
                    Prices = prices,
                    Attributes = attributes,
                    Duration = serviceClassElement.Periods,
                    FuturePrice = articleFuturePrice,
                    ProductCode = orderElement.ProductCode
                });
            }

            var vatRate = new DTO.AttributeInfo
            {
                Key = "AliquotaIVA",
                Value = ConfigurationManager.AppSettings["order.vatrate"]
            };
            var bundlePackageID = new DTO.AttributeInfo
            {
                Key = "Bundle_PackageID",
                Value = bundlePacchettoID.HasValue ? bundlePacchettoID.ToString() : null
            };
            var orderProductID = new DTO.AttributeInfo
            {
                Key = "Order_ProductID",
                Value = (serviceClassType == OrderElementType.Housing ? HOUSING_ORDER_ARTICLEID : DEDICATED_SERVER_ORDER_ARTICLEID).ToString()
            };
            var group = new DTO.ProductInfo
            {
                ParentProductID = bundleArticleID ?? 0,
                Attributes = new List<DTO.AttributeInfo> { bundlePackageID, orderProductID },
                Articles = new DTO.ArticlesInfo
                {
                    ListOfArticles = articles
                }
            };

            var oldOrder = new DTO.DedicatedServerOrder
            {
                CustomerID = anagraficaID.Value,
                PaymentID = null,
                Duration = serviceClassElement.Periods,
                IsRenewal = isRenewal,
                OrderAttributes = new List<DTO.AttributeInfo> { vatRate },
                ListOfProducts = new List<DTO.ProductInfo> { group }
            };

            return new DTO.OrderToDedicatedServerOrderMappingResult
            {
                DedicatedServerOrder = oldOrder,
                ArticleIDToProductCodeMappings = articleMappings.ToDictionary(mapping => mapping.Value, mapping => mapping.Key)
            };
        }

        public DTO.OrderToDedicatedServerOrderMappingResult MapOrderToDedicatedServerOrderRenewAsIs(int iDAnagrafica, int periods, List<ServerDetailsInfoElement> dedicatedServerItems, int serviceTypeID)
        {
            const int DEDICATED_SERVER_ORDER_ARTICLEID = 35;
            const int HOUSING_ORDER_ARTICLEID = 374;

            var vatRate = new DTO.AttributeInfo
            {
                Key = "AliquotaIVA",
                Value = ConfigurationManager.AppSettings["order.vatrate"]
            };
            var bundlePackageID = new DTO.AttributeInfo
            {
                Key = "Bundle_PackageID",
                Value = null
            };

            bool isDedicatedServer = serviceTypeID == 1; //dedicatedServerItems.Any(s => s.ArticleId == DEDICATED_SERVER_ORDER_ARTICLEID);

            //first item contains the server item
            var orderArticleIdObj = dedicatedServerItems.FirstOrDefault();
            string orderArticleId = string.Empty;
            if (orderArticleId != null && (orderArticleIdObj.ArticleId == 35 || orderArticleIdObj.ArticleId == 375 || orderArticleIdObj.ArticleId == 374))
            {
                orderArticleId = orderArticleIdObj.ArticleId.ToString();
            }
            else
            {
                orderArticleId = (isDedicatedServer ? DEDICATED_SERVER_ORDER_ARTICLEID : HOUSING_ORDER_ARTICLEID).ToString();
            }

            var orderProductID = new DTO.AttributeInfo
            {
                Key = "Order_ProductID",
                Value = orderArticleId
            };

            var orderProductCodes = String.Join(",", dedicatedServerItems.Select(element => element.ProductCode));

            var articleMappings = dal.Context.GetProductTechnorailMappingArticleIDs(orderProductCodes).ToDictionary(mapping => mapping.ProductCode.ToUpperInvariantSmart(), mapping => mapping.TechnorailID);
            //TODO 20 ciro: MapOrderToDedicatedServerOrderRenewAsIs - struttura dati inutilizzata --> specializedArticleMappings 
            var specializedArticleMappings = new Dictionary<string, int>();

            //TODO 20 ciro: MapOrderToDedicatedServerOrderRenewAsIs - probabile errore oppure rimozione di codice non completa --> foreach su un dizionario subito dopo la sua dichiarazione e quindi senza alcun elemento al suo interno...
            foreach (var mapping in specializedArticleMappings)
            {
                articleMappings[mapping.Key] = mapping.Value;
            }

            var articles = new List<DTO.ArticleInfo>();

            foreach (var item in dedicatedServerItems.Where(i => i.RealArticleId > 0))
            {
                var price = new DTO.PriceInfo
                {
                    Type = 0, // monthly
                    //Value = item.UnitPrice.Value
                    Value = item.UnitPrice ?? 0
                };

                var attributes = new List<DTO.AttributeInfo>();
                if (!string.IsNullOrWhiteSpace(item.ArticleType))
                {
                    attributes.Add(new DTO.AttributeInfo
                    {
                        Key = "ElementType",
                        Value = item.ArticleType
                    });
                }

                //Fix for multiproduct
                int? quantity = DedicatedServerHelpers.GetFixedQuantityByProductCode(item.ProductCode);
                var futurePrice = item.FuturePrice;

                if (quantity.HasValue)
                {
                    price = new DTO.PriceInfo
                    {
                        Type = 0, // monthly
                        //Value = item.UnitPrice.Value / quantity.Value
                        Value = (item.UnitPrice ?? 0) / quantity.Value
                    };

                    if (futurePrice.HasValue)
                    {
                        futurePrice = futurePrice / quantity.Value;
                    }

                }

                var prices = new List<DTO.PriceInfo> { price };

                articles.Add(new DTO.ArticleInfo
                {
                    ParentRowID = 1, // for grouping - we have only one group
                    ProductID = item.RealArticleId.Value,
                    Quantity = quantity ?? item.Quantity,
                    Description = item.DescriptionArt,
                    Prices = prices,
                    Attributes = attributes,
                    Duration = periods,
                    IsRenew = true,
                    FuturePrice = futurePrice,
                    ProductCode = item.ProductCode
                });
            }

            var group = new DTO.ProductInfo
            {
                ParentProductID = 0,

                Attributes = new List<DTO.AttributeInfo> { bundlePackageID, orderProductID },
                Articles = new DTO.ArticlesInfo
                {
                    ListOfArticles = articles
                }
            };

            var oldOrder = new DTO.DedicatedServerOrder
            {
                CustomerID = iDAnagrafica,
                PaymentID = null,
                Duration = periods,
                IsRenewal = true,
                OrderAttributes = new List<DTO.AttributeInfo> { vatRate },
                ListOfProducts = new List<DTO.ProductInfo> { group }
            };

            return new DTO.OrderToDedicatedServerOrderMappingResult
            {
                DedicatedServerOrder = oldOrder,
                ArticleIDToProductCodeMappings = articleMappings.ToDictionary(mapping => mapping.Value, mapping => mapping.Key)
            };
        }

        public Aruba.Business.DTO.OrderInternal MapServerDetailToOrderRenew(string rootProductCode, List<ServerDetailsInfoElement> serverDetails)
        {
            var order = new Aruba.Business.DTO.OrderInternal();
            order.OrderElements = new List<Business.DTO.OrderElementInternal>();
            order.IsRenewal = true;
            order.BrandCode = "Aruba";
            order.CompanyCode = "Aruba";

            //Found and value root product
            var rootProduct = serverDetails.FirstOrDefault(sd => sd.ProductCode == rootProductCode);
            order.OrderElements.Add(new Business.DTO.OrderElementInternal()
            {
                ProductCode = rootProduct.ProductCode,
                Quantity = rootProduct.Quantity,
                Periods = rootProduct.Duration,
                ElementNumber = 1
            });

            //Value addons products
            int elementNumber = 2;
            foreach (var detail in serverDetails)
            {
                if (detail.ProductCode != rootProductCode)
                {
                    order.OrderElements.Add(new Business.DTO.OrderElementInternal()
                    {
                        ProductCode = detail.ProductCode,
                        Quantity = detail.Quantity,
                        Periods = detail.Duration,
                        ParentElementNumber = 1,
                        ElementNumber = elementNumber
                    });
                    elementNumber++;
                }
            }
            return order;
        }

        public ProductTechnorailMappingResult MapTechnorailArticlesToCatalogProducts(List<int> serverArticleIDs)
        {
            var articleIDs = serverArticleIDs.Distinct().ToList();
            var mappings = new Dictionary<int, ProductTechnorailMapping>();
            var annotations = ProductTechnorailMappingAnnotation.Base;

            Func<int, int, ProductTechnorailMapping> getProductMappingDetails = (articleID, productID) =>
            {
                ProductInternal product;
                if (!ProductsCache.TryGetValue(productID, out product))
                {
                    throw new InvalidOperationException(String.Format("Product with ID {0} is not present in the products cache.", productID));
                }
                var elementType = OrderElementType.Undefined;
                TechnorailProductIDToElementTypeMappingsCache.TryGetValue(productID, out elementType);

                return new ProductTechnorailMapping
                {
                    ArticleID = articleID,
                    Product = product,
                    ElementType = elementType
                };
            };

            foreach (var articleID in articleIDs)
            {
                int productID;
                if (TechnorailArticleIDToProductIDMappingsCache.TryGetValue(articleID, out productID))
                {
                    mappings[articleID] = getProductMappingDetails(articleID, productID);
                }
            }
            if (mappings.Keys.Count == 0)
            {
                annotations |= ProductTechnorailMappingAnnotation.NoMappingsForInputSet;
                return new ProductTechnorailMappingResult
                {
                    Mappings = mappings,
                    MissingMappings = articleIDs,
                    Annotations = annotations
                };
            }

            ProductTechnorailMapping dedicatedServerArticleMapping = null;
            try
            {
                dedicatedServerArticleMapping = mappings.Values.SingleOrDefault(mapping => mapping.ElementType == OrderElementType.Server);
            }
            catch (InvalidOperationException)
            {
                annotations |= ProductTechnorailMappingAnnotation.MoreThanOneDedicatedServerArticle;
            }
            if (dedicatedServerArticleMapping == null)
            {
                annotations |= ProductTechnorailMappingAnnotation.NoDedicatedServerArticle;
            }

            ProductTechnorailMapping managedOrWebMatrixArticleMapping = null;
            try
            {
                managedOrWebMatrixArticleMapping = mappings.Values.SingleOrDefault(mapping => mapping.ElementType == OrderElementType.Managed || mapping.ElementType == OrderElementType.WebMatrix);
            }
            catch (InvalidOperationException)
            {
                annotations |= ProductTechnorailMappingAnnotation.MoreThanOneManagedOrWebMatrixArticle;
            }

            ProductTechnorailMapping bandwidthArticleMapping = null;
            try
            {
                bandwidthArticleMapping = mappings.Values.SingleOrDefault(mapping => mapping.ElementType == OrderElementType.Banda || mapping.ElementType == OrderElementType.DefaultBanda);
            }
            catch (InvalidOperationException)
            {
                annotations |= ProductTechnorailMappingAnnotation.MoreThanOneBandwidthArticle;
            }
            if (bandwidthArticleMapping == null)
            {
                annotations |= ProductTechnorailMappingAnnotation.NoBandwidthArticle;
            }

            var serverTypeArticleMapping = managedOrWebMatrixArticleMapping != null
                ? managedOrWebMatrixArticleMapping
                : dedicatedServerArticleMapping;

            if (serverTypeArticleMapping != null)
            {
                Dictionary<int, int> additionalArticleMappingsSource = null;
                switch (serverTypeArticleMapping.ElementType)
                {
                    case OrderElementType.Server:
                        additionalArticleMappingsSource = TechnorailArticleIDToProductIDInDedicatedServerMappingsCache;
                        break;

                    case OrderElementType.Managed:
                        additionalArticleMappingsSource = TechnorailArticleIDToProductIDInManagedServerMappingsCache;
                        break;

                    case OrderElementType.WebMatrix:
                        additionalArticleMappingsSource = TechnorailArticleIDToProductIDInWebMatrixMappingsCache;
                        break;
                }
                if (additionalArticleMappingsSource != null)
                {
                    foreach (var articleID in articleIDs)
                    {
                        int productID;
                        if (additionalArticleMappingsSource.TryGetValue(articleID, out productID))
                        {
                            mappings[articleID] = getProductMappingDetails(articleID, productID);
                        }
                    }
                }
            }

            if (serverTypeArticleMapping != null)
            {
                List<ProductTechnorailMappingPair> bundleMappings;
                if (TechnorailArticleIDToProductIDBundleMappingsCache.TryGetValue(new ProductTechnorailCorrelationMappingSelector(serverTypeArticleMapping.Product.ProductID, null, null), out bundleMappings))
                {
                    foreach (var mapping in bundleMappings)
                    {
                        if (articleIDs.Contains(mapping.ArticleID))
                        {
                            mappings[mapping.ArticleID] = getProductMappingDetails(mapping.ArticleID, mapping.ProductID);
                        }
                    }
                }
                if (bandwidthArticleMapping != null)
                {
                    if (TechnorailArticleIDToProductIDBundleMappingsCache.TryGetValue(new ProductTechnorailCorrelationMappingSelector(serverTypeArticleMapping.Product.ProductID, null, bandwidthArticleMapping.Product.ProductID), out bundleMappings))
                    {
                        foreach (var mapping in bundleMappings)
                        {
                            if (articleIDs.Contains(mapping.ArticleID))
                            {
                                mappings[mapping.ArticleID] = getProductMappingDetails(mapping.ArticleID, mapping.ProductID);
                            }
                        }
                    }
                }
            }

            ProductTechnorailMapping hardwareArticleMapping = null;
            try
            {
                hardwareArticleMapping = mappings.Values.SingleOrDefault(mapping => mapping.ElementType == OrderElementType.Class);
            }
            catch (InvalidOperationException)
            {
                annotations |= ProductTechnorailMappingAnnotation.MoreThanOneHardwareArticle;
            }
            if (hardwareArticleMapping == null)
            {
                annotations |= ProductTechnorailMappingAnnotation.NoHardwareArticle;
            }

            if (serverTypeArticleMapping != null && hardwareArticleMapping != null)
            {
                List<ProductTechnorailMappingPair> correlationMappings;
                if (TechnorailArticleIDToProductIDCorrelationMappingsCache.TryGetValue(new ProductTechnorailCorrelationMappingSelector(serverTypeArticleMapping.Product.ProductID, hardwareArticleMapping.Product.ProductID, null), out correlationMappings))
                {
                    foreach (var mapping in correlationMappings)
                    {
                        if (articleIDs.Contains(mapping.ArticleID))
                        {
                            mappings[mapping.ArticleID] = getProductMappingDetails(mapping.ArticleID, mapping.ProductID);
                        }
                    }
                }
            }

            return new ProductTechnorailMappingResult
            {
                Mappings = mappings,
                MissingMappings = articleIDs.Except(mappings.Keys.ToList()).ToList(),
                Annotations = annotations
            };
        }

        public ProductTechnorailMappingResult MapCatalogProductsToTechnorailArticles(List<string> catalogProductCodes)
        {
            var productsCodes = catalogProductCodes.Select(code => code.ToUpperInvariant()).ToList();
            var products = ProductsCache.Values.Where(product => productsCodes.Contains(product.ProductCodeCI)).ToList();

            return MapCatalogProductsToTechnorailArticles(products);
        }

        public ProductTechnorailMappingResult MapCatalogProductsToTechnorailArticles(List<int> catalogProductIDs)
        {
            var products = new List<ProductInternal>();

            return new ProductTechnorailMappingResult();
        }

        private ProductTechnorailMappingResult MapCatalogProductsToTechnorailArticles(List<ProductInternal> catalogProducts)
        {
            return new ProductTechnorailMappingResult();
        }

        public PaymentInfoResult GetPayments(string customerCode, string orderCode, string transactionID, string paymentStatusIDs, string paymentTypeCode, string paymentTypeSubCode,
                                             DateTime? paymentStatusUtcBegin, DateTime? paymentDateUtcEnd,
                                            int? paymentID, string companyCode, string currencyCode,
                                            decimal? amount, decimal? amountFrom, decimal? amountTo,
                                            int? currentPage, int? pageSize)
        {
            var result = new PaymentInfoResult();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var payments = dal.Context.GetPayments(customerCode, orderCode, transactionID, paymentStatusIDs, paymentTypeCode, paymentTypeSubCode, paymentStatusUtcBegin, paymentDateUtcEnd,
                                                   paymentID, companyCode, currencyCode, amount, amountFrom, amountTo,
                                                    currentPage, pageSize, totRec).ToList();
            if (payments != null)
            {
                result.PaymentInfoList = payments.Select(x => new PaymentInfo
                {
                    PaymentID = x.PaymentID,
                    CustomerCode = x.CustomerCode,
                    PaymentTypeCode = x.PaymentTypeCode,
                    PaymentTypeSubCode = x.PaymentTypeSubCode,
                    CompanyCode = x.CompanyCode,
                    AuthorizationCode = x.AuthorizationCode,
                    BankTransactionCode = x.BankTransactionCode,
                    VCC = x.VCC,
                    PostOffice = x.PostOffice,
                    PostalSlipRef = x.PostalSlipRef,
                    PostalSlipCheck = x.PostalSlipCheck,
                    TransactionID = x.TransactionID,
                    Amount = x.Amount,
                    CreditDate = x.CreditDate,
                    PaymentDate = x.PaymentDate,
                    CurrencyCode = x.CurrencyCode,
                    PaymentOrders = dal.Context.GetPaymentOrders(x.PaymentID, orderCode).Select(y => new PaymentOrderInfo
                    {
                        OrderCode = y.OrderCode,
                        Amount = y.Amount,
                        PassiveRebate = y.PassiveRebate,
                        ActiveRebate = y.PassiveRebate
                    }).ToList()
                }).ToList();
            }

            result.TotRec = (int)totRec.Value;
            result.CurrentPage = currentPage;
            return result;
        }

        public int GetBrandIdFromCode(string brandCode)
        {
            return dal.Context.GetBrandIdByCode(brandCode).FirstOrDefault().GetValueOrDefault();
        }

        public string GetBrandCodeFromId(int brandId)
        {
            return dal.Context.GetBrandCodeById(brandId).FirstOrDefault();
        }

        public Payment GetPaymentDetail(int paymentID)
        {
            var result = new Payment { PaymentOrderDetails = new List<PaymentOrderDetails>() };
            var totRec = new ObjectParameter("totRec", typeof(int));
            var payment = dal.Context.GetPayment(paymentID).FirstOrDefault();

            if (payment != null)
            {
                result.PaymentID = payment.PaymentID;
                result.CompanyCode = payment.CompanyCode;
                result.PaymentTypeCode = payment.PaymentTypeCode;
                result.PaymentTypeSubCode = payment.PaymentTypeSubCode;
                result.Amount = payment.Amount;
                result.CurrencyCode = payment.CurrencyCode;
                result.PaymentStatus = payment.PaymentStatus;
                result.PaymentType = payment.PaymentTypeCode;
                result.BankTransactionCode = payment.BankTransactionCode;
                result.TransactionID = payment.TransactionID;
                result.AuthorizationCode = payment.AuthorizationCode;
                result.PostOffice = payment.PostOffice;
                result.PostalSlipRef = payment.PostalSlipRef;
                result.PostalSlipCheck = payment.PostalSlipCheck;
                result.VCC = payment.VCC;
                result.PaymentDate = payment.PaymentDate;
                result.CreditDate = payment.CreditDate;
                result.PaymentStatusID = payment.PaymentStatusID;

                result.PaymentOrderDetails = dal.Context.GetPaymentOrderDetails(paymentID).Select(x => new PaymentOrderDetails
                {
                    OrderCode = x.OrderCode,
                    OrderPaymentStatus = x.Stato,
                    ServiceType = x.TipoServizio,
                    ServiceDetail = x.DettaglioServizio,
                    Amount = x.Amount,
                    OrderDate = x.OrderDate,
                    Username = x.UserName,
                    PaymentAmount = x.PaymentAmount,
                    ActiveRebate = x.ActiveRebate,
                    PassiveRebate = x.PassiveRebate,
                    OrderPaymentStatusID = x.OrderPaymentStatusID
                }).ToList();
            }

            return result;
        }

        public SignalledPayment GetSignalledPayment(string orderCode, string shopCode, string authorizationCode)
        {
            return dal.Context.GetSignalledPayments(orderCode, shopCode, authorizationCode).Select(x => new SignalledPayment()
            {
                SignalledPaymentID = x.SignalledPaymentID,
                CompanyID = x.CompanyID,
                CompanyPaymentTypeID = x.CompanyPaymentTypeID,
                SignalledPaymentStatusID = x.SignalledPaymentStatusID,
                OrderID = x.OrderID,
                Description = x.Description,
                CurrencyID = x.CurrencyID,
                Amount = x.Amount,
                ShopCode = x.ShopCode,
                AuthorizationCode = x.AuthorizationCode,
                PayerName = x.PayerName,
                PayerEmail = x.PayerEmail,
                PaymentDate = x.PaymentDate,
                CreatedOnUtc = x.CreatedOnUtc,
                CreatedBy = x.CreatedBy,
                ModifiedOnUct = x.ModifiedOnUct,
                ModifiedBy = x.ModifiedBy,
            }).SingleOrDefault();
        }

        public List<Brand> GetBrandsByCompanyCode(string companyCode)
        {
            var results = dal.Context.GetBrands(companyCode).Select(brand => new Brand()
            {
                BrandCode = brand.BrandCode,
                BrandName = brand.BrandName,
                CompanyCode = brand.CompanyCode,
                PriceListCode = brand.PriceListCode
            }).ToList();

            return results;
        }

        public Brand GetBrandDetails(string brandCode)
        {
            var result = dal.Context.GetBrandDetails(brandCode).Select(brand => new Brand()
            {
                BrandCode = brand.BrandCode,
                BrandName = brand.BrandName,
                CompanyCode = brand.CompanyCode,
                PriceListCode = brand.PriceListCode
            }).FirstOrDefault();

            return result;
        }

        public List<CompanyPaymentCondition> GetCompanyPaymentCondition(string companyCode, string companyPaymentConditionCode = null, bool? isDefault = null)
        {
            return dal.Context.GetCompanyPaymentConditions(companyCode, companyPaymentConditionCode, isDefault).Select(p => new CompanyPaymentCondition()
            {
                CompanyPaymentConditionID = p.CompanyPaymentConditionID,
                CompanyCode = p.CompanyCode,
                CompanyPaymentConditionCode = p.CompanyPaymentConditionCode,
                Description = p.Description,
                IsDefault = p.IsDefault,
                IsDelayedPayment = p.IsDelayedPayment,
                RelativeIndex = p.RelativeIndex,
            }).ToList();
        }

        public int CheckPaymentFileValidity(DTO.PaymentFile paymentFile)
        {
            var result = new ObjectParameter("Result", typeof(int));

            dal.Context.CheckPaymentFileValidity(paymentFile.PaymentFileTypeID,
                                                        paymentFile.Size,
                                                        paymentFile.Filename,
                                                        paymentFile.CompanyCode,
                                                        result);
            int r = (int)result.Value;

            return r;
        }

        public List<PaymentFileType> GetPaymentFileTypes(int? PaymentFileTypeID = null)
        {
            return dal.Context.GetPaymentFileTypes(PaymentFileTypeID).Select(x => new Aruba.Business.ReadModel.PaymentFileType()
            {
                PaymentFileTypeID = x.PaymentFileTypeID,
                Description = x.Description,
                Extension = x.Extension,
                MaxSize = x.MaxSize,
                ImportPaymentProviderType = x.ImportPaymentProviderType
            }).ToList();
        }

        public PaymentFileInfoResult GetPaymentFiles(int? paymentFileStatusID = null,
                                                           int? paymentFileTypeID = null,
                                                           DateTime? uploadedSinceUtc = null,
                                                           int? currentPage = null,
                                                           int? pageSize = null,
                                                           int? paymentFileID = null)
        {
            var result = new PaymentFileInfoResult();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            result.PaymentFileInfoList = dal.Context.GetPaymentFiles(paymentFileStatusID, paymentFileTypeID, uploadedSinceUtc, currentPage, pageSize, paymentFileID, totRec).Select(x => new Aruba.Business.ReadModel.PaymentFileInfo()
            {
                PaymentFileID = x.PaymentFileID,
                CompanyCode = x.CompanyCode,
                PaymentFileTypeID = x.PaymentFileTypeID,
                Filename = x.Filename,
                Size = x.Size,
                PaymentFileStatusID = x.PaymentFileStatusID,
                TotalAmount = x.TotalAmount,
                UploadedOnUtc = x.UploadedOnUtc,
                //TODO ProcessedOnUtc = x.u
            }).ToList();

            result.TotRec = (int)totRec.Value;
            result.CurrentPage = currentPage;
            return result;
        }

        public ServiceContractElementAdmin GetServiceContractElement(int contractElementID)
        {
            return dal.Context.GetServiceContractElement(contractElementID)
                .Select(c => new ServiceContractElementAdmin()
                {
                    ActivatedOnUtc = c.ActivatedOnUtc,
                    ContractElementStatusID = c.StatusID,
                    Description = c.Description,
                    ExpiresOnUtc = c.ExpiresOnUtc,
                    IsManuallyProvisioned = c.IsManuallyProvisioned,
                    IsProcessing = c.IsProcessing,
                    //IsRoot =
                    //Periods =
                    //PeriodTypeID =
                    //ProductCode =
                    Quantity = c.Quantity
                }).FirstOrDefault();
        }

        public List<String> GetProcessingOrdersForContract(string contractCode)
        {
            return dal.Context.GetProcessingOrdersForContract(contractCode).ToList();
        }

        public bool IsManagedServer(List<int> serverArticleIds)
        {
            var mappings = MapTechnorailArticlesToCatalogProducts(serverArticleIds);
            if (mappings.Mappings.Any(m => m.Value.ElementType == OrderElementType.Managed))
                return true;
            else
                return false;
        }

        public bool IsWebMatrixServer(List<int> serverArticleIds)
        {
            var mappings = MapTechnorailArticlesToCatalogProducts(serverArticleIds);
            if (mappings.Mappings.Any(m => m.Value.ElementType == OrderElementType.WebMatrix))
                return true;
            else
                return false;
        }

        public int? GetTechnorailArticleIdByCommSysProductCode(string productCode)
        {
            var prodMap = dal.Context.GetProductTechnorailMappingArticleIDs(productCode).FirstOrDefault();
            if (prodMap != null)
            {
                return prodMap.TechnorailID;
            }
            return null;
        }

        public int? GetTechnorailActivationArticleIdByCommSysProductCode(string productCode)
        {
            var prodMap = dal.Context.GetProductActivationTechnorailMappingArticleIDs(productCode).FirstOrDefault();
            if (prodMap != null)
            {
                return prodMap.TechnorailID;
            }
            return null;
        }

        public int? GetTechnorailPrincipalArticleIdByProductCategory(string productCategoryCode)
        {
            var prodMap = dal.Context.GetTechnorailPrincipalArticleIdByProductCategory(UserContext.CompanyCode, productCategoryCode).FirstOrDefault();
            if (prodMap != null && prodMap.HasValue)
            {
                return prodMap.Value;
            }
            return null;
        }

        public OrderInfo GetUnpaidOrderForLicense(string login, int licenseId)
        {
            OrderInfo unpaidOrder = null;
            var license = GetOfficeLicenses(login, licenseId.ToString());
            if (license.Items != null && license.Items.Any())
            {
                unpaidOrder = license.Items.First().UnpaidOrder;
            }

            return unpaidOrder;
        }

        public List<InitialServerConfigurationInfo> GetInitialServerConfiguration(int technorailServerArticleID)
        {
            return GetInitialServerConfigurations(new List<int> { technorailServerArticleID })[technorailServerArticleID]; // there will always be one record present so there's no need to check it explicitly
        }

        public Dictionary<int, List<InitialServerConfigurationInfo>> GetInitialServerConfigurations(List<int> technorailServerArticleIDs)
        {
            InitializeProductTechnorailMappings(UserContext);

            var mainResult = new Dictionary<int, List<InitialServerConfigurationInfo>>();

            var articleBundleMappings = new Dictionary<int, List<int>>();
            var productBundleMappings = new Dictionary<int, List<int>>();

            var inputArticleIDs = string.Join(",", technorailServerArticleIDs);
            var bundleArticleIDs = new List<int>();

            var oldArchInitialConfigurations = technorailDal.ArubaTechnorailContext.USP_ArticoliPacchetti_GetArticlesByMainArticleIDs(inputArticleIDs)
                .ToLookup(config => config.MainArticleID);
            var articoloPacchettoMappings = technorailDal.ArubaTechnorailContext.USP_ArticoliPacchetti_GetArticoloPacchettoByMainArticleIDs(inputArticleIDs)
                .ToDictionary(mapping => mapping.IDArticoloBundle);
            var allArticles = technorailDal.ArubaTechnorailContext.USP_Articoli_GetByCategorySubAndDesc(null, null, null, null)
                .ToDictionary(article => article.ArticleId);

            var excludedArticleIds = technorailDal.ArubaTechnorailContext.USP_CommercialContracts_GetExcludedArticleIds().ToList();

            foreach (var technorailServerArticleID in technorailServerArticleIDs)
            {
                var currentBundleArticleIDs = articleBundleMappings[technorailServerArticleID] = new List<int>();

                if (articoloPacchettoMappings.ContainsKey(technorailServerArticleID))
                {
                    var bundle = articoloPacchettoMappings[technorailServerArticleID];

                    if (bundle.IDArticoloPacchetto1.HasValue)
                    {
                        currentBundleArticleIDs.Add(bundle.IDArticoloPacchetto1.Value);
                    }

                    if (bundle.IDArticoloPacchetto2.HasValue)
                    {
                        currentBundleArticleIDs.Add(bundle.IDArticoloPacchetto2.Value);
                    }

                    if (bundle.IDArticoloPacchetto3.HasValue)
                    {
                        currentBundleArticleIDs.Add(bundle.IDArticoloPacchetto3.Value);
                    }
                }

                if (currentBundleArticleIDs.Count == 0)
                {
                    currentBundleArticleIDs.Add(technorailServerArticleID);
                }

                bundleArticleIDs.AddRange(currentBundleArticleIDs);
            }

            var newArchInitialConfigurations = dal.Context.GetBaseConfigurationProductsByMainArticleIDs("ARUBA", string.Join(",", bundleArticleIDs))
                .ToLookup(config => config.MainProductID);

            foreach (var configProductEntry in newArchInitialConfigurations)
            {
                var currentProductID = configProductEntry.Key;
                var currentProductArticleIDs = productBundleMappings[currentProductID] = new List<int>();

                if (TechnorailProductIDToArticleIDMappingsCache.ContainsKey(currentProductID))
                {
                    currentProductArticleIDs.Add(TechnorailProductIDToArticleIDMappingsCache[currentProductID]);
                }
                if (TechnorailProductIDToArticleIDInDedicatedServerMappingsCache.ContainsKey(currentProductID))
                {
                    currentProductArticleIDs.Add(TechnorailProductIDToArticleIDInDedicatedServerMappingsCache[currentProductID]);
                }
                if (TechnorailProductIDToArticleIDInManagedServerMappingsCache.ContainsKey(currentProductID))
                {
                    currentProductArticleIDs.Add(TechnorailProductIDToArticleIDInManagedServerMappingsCache[currentProductID]);
                }
            }

            foreach (var technorailServerArticleID in technorailServerArticleIDs)
            {
                var result = mainResult[technorailServerArticleID] = new List<InitialServerConfigurationInfo>();

                foreach (var configArticle in oldArchInitialConfigurations[technorailServerArticleID])
                {
                    result.Add(new InitialServerConfigurationInfo
                    {
                        ProductCode = null,
                        ArticleID = configArticle.IDArticolo,
                        Description = configArticle.DescrizioneArt,
                        Quantity = configArticle.Quantita,
                        IsBaseConfig = false,
                        IsBundle = true,
                        OriginalPrice = configArticle.OriginalPrice ?? 0,
                        DefaultPriceActivation = configArticle.PriceActivation,
                        DefaultPriceRecurring = configArticle.Price,
                        DefaultPriceCost = configArticle.OriginalPrice,
                        ArticleAccountingOneTime = configArticle.ArticleAccountingOneTime.Value,
                        ArticleAccountingRecurrent = configArticle.ArticleAccountingRecurrent.Value,
                        CategoryId = configArticle.IDCategoria,
                        SubCategoryId = configArticle.IDSottoCategoria
                    });
                }

                var currentBundleProductIDs = productBundleMappings.Where(map => map.Value.Intersect(articleBundleMappings[technorailServerArticleID]).Any())
                    .Select(map => map.Key).ToList();

                var newArchArticles = new List<InitialServerConfigurationInfo>();

                foreach (var productID in currentBundleProductIDs)
                {
                    foreach (var configProduct in newArchInitialConfigurations[productID])
                    {
                        var initialConfig = new InitialServerConfigurationInfo
                        {
                            ProductCode = configProduct.ProductCode,
                            ArticleID = configProduct.IDArticolo,
                            Description = configProduct.Name,
                            Quantity = configProduct.Quantity,
                            IsBaseConfig = Convert.ToBoolean(configProduct.IsBaseConfig),
                            IsBundle = false,
                            OriginalPrice = 0
                        };

                        result.Add(initialConfig);
                        newArchArticles.Add(initialConfig);
                    }
                }

                var newArchArticleIDs = newArchArticles.Where(article => article.ArticleID.HasValue).Select(article => article.ArticleID.Value).ToList();
                foreach (var newArchArticle in newArchArticles)
                {
                    if (newArchArticle.ArticleID.HasValue && allArticles.ContainsKey(newArchArticle.ArticleID.Value))
                    {
                        var art = allArticles[newArchArticle.ArticleID.Value];
                        newArchArticle.OriginalPrice = art.OriginalPrice ?? 0;
                        newArchArticle.DefaultPriceActivation = art.PriceActivation;
                        newArchArticle.DefaultPriceRecurring = art.Price;
                        newArchArticle.DefaultPriceCost = art.OriginalPrice;
                        newArchArticle.ArticleAccountingOneTime = art.ArticleAccountingOneTime.Value;
                        newArchArticle.ArticleAccountingRecurrent = art.ArticleAccountingRecurrent.Value;
                        newArchArticle.CategoryId = art.CategoryId;
                        newArchArticle.SubCategoryId = art.SubCategoryId;
                    }
                }

                mainResult[technorailServerArticleID] = result.Where(x => !excludedArticleIds.Contains(x.ArticleID)).ToList();
            }

            return mainResult;
        }

        public int GetIDLoginByLogin(string login)
        {
            var result = technorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(login).SingleOrDefault();
            if (result != null)
                return result.Value;
            else
                throw new Exception(String.Format("Login {0} not found", login));
        }

        public bool IsRenewAllowedForService(int idService)
        {
            var grants = technorailDal.ArubaTechnorailContext.USP_Office365_GetGrantForPlacingOrder(idService.ToString())
                                                       .Select(item => new GetGrantForPlacingOrderItem
                                                       {
                                                           LicenseId = item.LicenseId.Value,
                                                           IsAllowed = item.AllowNewOrder.Value
                                                       }).ToList();
            return grants.Any(p => p.IsAllowed);
        }

        public List<GetGrantForPlacingOrderItem> HasUserUnpaidOrderForLicense(string login)
        {
            var userId = this.GetIDLoginByLogin(login);

            var totRec = new ObjectParameter("TotRec", typeof(int));
            var ids = deliverDal.Context.GetOffice365ServiceByIdUser(userId, null, null, null, null, null, totRec)
               .Select(item => item.LicenseId.ToString())
               .ToArray();

            var office365Ids = String.Join(",", ids);

            return technorailDal.ArubaTechnorailContext.USP_Office365_GetGrantForPlacingOrder(office365Ids)
                                                        .Select(item => new GetGrantForPlacingOrderItem
                                                        {
                                                            LicenseId = item.LicenseId.Value,
                                                            IsAllowed = item.AllowNewOrder.Value
                                                        }).ToList();
        }

        public VatRateMOSS GetVatRateByCode(string vatRateCode)
        {
            return technorailDal.ArubaTechnorailContext.USP_GetVatRates(vatRateCode).Select(r => new VatRateMOSS
            {
                VatRateID = r.IDAliquotaIVA,
                VatRateCode = r.CodiceIVA,
                Rate = r.PercentualeIVA
            }).FirstOrDefault();
        }

        public VatRateMOSSInternal GetVatRateForCustomer(string customerCode)
        {
            //Preload all vat Rates on technorail
            if (ArubaVatRates == null)
            {
                lock (lockInsVatRates)
                {
                    if (ArubaVatRates == null)
                    {
                        ArubaVatRates = technorailDal.ArubaTechnorailContext.USP_GetVatRates(null)
                        .Select(v => new ArubaVatRate()
                        {
                            VatRate = v.PercentualeIVA,
                            VatRateCode = v.CodiceIVA
                        }).ToList();
                    }
                }
            }

            //Get Anagraphic Data
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Convert.ToInt32(customerCode));

            if (anagraphicData == null)
            {
                throw new WorkflowOperationException(MessageCodesSales.ERR_GETVATRATE_CUSTOMERID_NOT_FOUND.AddPar(customerCode));
            }

            var subjectLegalType = (SubjectLegalType)CUST_ReadModelInterface.GetSubjectLegalTypeID(anagraphicData.Anagrafica, anagraphicData.DatiAggiuntivi);

            if ((int)subjectLegalType < 1 || (int)subjectLegalType > 4)
            {
                subjectLegalType = SubjectLegalType.Company_Business;
            }

            var vat = new Aruba.ServiceReferences.VatService.DtoGetVatCustomerResult();

            var vatService = ServiceManager.GetVatService();

            bool? isVatExempt = null;
            if (anagraphicData.DatiAggiuntivi != null)
            {
                isVatExempt = anagraphicData.DatiAggiuntivi.FlagEsenteIva;
            }

            vat = vatService.GetVatCustomer(new ServiceReferences.VatService.DtoGetVatCustomer()
            {
                CustomerId = customerCode,
                CustomerTableName = "Anagrafica",
                CustomerType = (int)subjectLegalType,
                NationIsoCode = anagraphicData.Anagrafica.Stato, //Codice nazione
                TaxCode = anagraphicData.Anagrafica.CodiceFiscale, // codice fiscale
                VatNumber = anagraphicData.Anagrafica.PartitaIva, // partita iva
                IsVatExempt = isVatExempt
            });

            if (!string.IsNullOrWhiteSpace(vat.ErrorDescription))
            {
                throw new WorkflowOperationException(MessageCodesSales.ERR_GETVATRATE_SERVICE_ERROR.AddPar(vat.Error, vat.ErrorDescription, customerCode, "Anagrafica", (int)subjectLegalType, anagraphicData.Anagrafica.Stato, anagraphicData.Anagrafica.CodiceFiscale, anagraphicData.Anagrafica.PartitaIva));
            }

            if (string.IsNullOrWhiteSpace(vat.VatCode) || vat.VatRate < 0)
            {
                throw new WorkflowOperationException(MessageCodesSales.ERR_GETVATRATE_SERVICE_WRONG_RESULT.AddPar(vat.VatCode, vat.VatRate, customerCode, "Anagrafica", (int)subjectLegalType, anagraphicData.Anagrafica.Stato, anagraphicData.Anagrafica.CodiceFiscale, anagraphicData.Anagrafica.PartitaIva));
            }

            if (!ArubaVatRates.Any(v => v.VatRateCode == vat.VatCode))
            {
                lock (lockInsVatRate)
                {
                    if (!ArubaVatRates.Any(v => v.VatRateCode == vat.VatCode))
                    {
                        technorailDal.ArubaTechnorailContext.USP_AddVatRate(vat.VatCode, vat.VatRate);
                        ArubaVatRates.Add(new ArubaVatRate()
                        {
                            VatRateCode = vat.VatCode,
                            VatRate = vat.VatRate
                        });
                    }
                }
            }

            return new VatRateMOSSInternal()
            {
                Rate = vat.VatRate,
                VatRateCode = vat.VatCode,
                Token = vat.Token
            };
        }

        public VatRateMOSSInternal GetMOSSVatRateDefault()
        {
            var vatService = ServiceManager.GetVatService();
            var vatDefault = vatService.GetVatDefault();

            return new VatRateMOSSInternal
            {
                Rate = vatDefault.VatRate,
                Token = vatDefault.Token,
                VatRateCode = vatDefault.VatCode
            };
        }

        public List<PriceModifierRule> GetPriceModifierRules(string brandCode)
        {
            return dal.Context.GetPriceModifierRulesByBrandCode(brandCode).Select(rule => new PriceModifierRule
            {
                PriceModifierRuleID = rule.PriceModifierRuleID,
                BrandCode = rule.BrandCode,
                CustomerCode = rule.CustomerCode,
                PriceListCode = rule.PriceListCode,
                CategoryCode = rule.CategoryCode,
                ProductCode = rule.ProductCode,
                ParentCategoryCode = rule.ParentCategoryCode,
                ParentProductCode = rule.ParentProductCode,
                PricingTypeID = rule.PricingTypeID,
                ProvisioningParameterName = rule.ProvisioningParameterName,
                ProvisioningParameterValueExpression = rule.ProvisioningParameterValueExpression,
                Price = rule.Price,
                DiscountRate = rule.DiscountRate,
                CustomModifier = rule.CustomModifier
            }).ToList();
        }

        public decimal GetProductPriceModified(Catalog catalog, string productCode, string parentProductCode, int pricingTypeId, int quantity, decimal price)
        {
            var resultPrice = price;
            var priceModifierRules = catalog.PriceModifierRules;
            var priceList = catalog.PriceList;
            var lstPriceModMatched = new List<PriceModifierRule>();
            var product = catalog.Products.FirstOrDefault(p => p.ProductCode == productCode);
            var productCategoryTree = GetCategoryTree(product.CategoryCode).Select(c => c.ProductCategoryCode);
            var parentProduct = parentProductCode != null ? catalog.Products.FirstOrDefault(p => p.ProductCode == parentProductCode) : null;
            var parentProductCategoryTree = parentProduct != null ? GetCategoryTree(parentProduct.CategoryCode).Select(c => c.ProductCategoryCode) : null;

            //Check if exists a Modifier for this product
            foreach (var priceMod in priceModifierRules)
            {
                if ((priceMod.ProductCode == productCode || priceMod.ProductCode == null) &&
                    (productCategoryTree.Contains(product.CategoryCode) || priceMod.CategoryCode == null) &&
                    (priceMod.ParentProductCode == (parentProductCode != null ? parentProductCode : null) || priceMod.ParentProductCode == null) &&
                    (parentProduct != null && priceMod.ParentCategoryCode != null ? parentProductCategoryTree.Contains(parentProduct.CategoryCode) : (priceMod.ParentCategoryCode != null ? false : true)) &&
                    (priceMod.PriceListCode == priceList.PriceListCode || priceMod.PriceListCode == null) &&
                    (priceMod.PricingTypeID == pricingTypeId || priceMod.PricingTypeID == null) &&
                    (priceMod.FromQuantity <= quantity || priceMod.FromQuantity == null)
                    )
                {
                    lstPriceModMatched.Add(priceMod);
                }
            }

            if (lstPriceModMatched.Any())
            {
                var selectedPriceModifier = lstPriceModMatched
                    .OrderByDescending(l => l.CustomerCode)
                    .ThenByDescending(l => l.ProductCode)
                    .ThenByDescending(l => l.CategoryCode)
                    .ThenByDescending(l => l.ParentProductCode)
                    .ThenByDescending(l => l.ParentCategoryCode)
                    .ThenByDescending(l => l.PriceListCode)
                    .ThenByDescending(l => l.PricingTypeID)
                    .ThenByDescending(l => l.ProvisioningParameterName)
                    .ThenByDescending(l => l.ProvisioningParameterValueExpression)
                    .ThenByDescending(l => l.FromQuantity)
                    .FirstOrDefault();

                if (selectedPriceModifier.DiscountRate.HasValue)
                {
                    resultPrice = resultPrice - (resultPrice * selectedPriceModifier.DiscountRate.Value);
                }
                else if (selectedPriceModifier.Price.HasValue)
                {
                    resultPrice = selectedPriceModifier.Price.Value;
                }
            }

            return resultPrice;
        }

        public CatalogProductInfo GetProductFromTechnorailArticleId(int technorailArticleId)
        {
            return dal.Context.GetProductFromTechnorailArticleId(technorailArticleId)
                .Select(p => new CatalogProductInfo
                {
                    ProductCode = p.ProductCode,
                    ProductName = p.Name,
                    ProductDisplayName = p.DisplayName,
                    CategoryCode = p.ProductCategoryCode,
                    VatRate = null
                }).FirstOrDefault();
        }

        public string GetProductDescriptionFromTechnorailArticleId(int technorailArticleId)
        {
            string result = "";

            #region SQL

            string sql = $@"
                SELECT 
	                CASE 
		                WHEN CAT.ProductCategoryCode = 'OFFERTE' THEN CONF.DisplayName 
		                ELSE P.[Name] 
	                END AS 'DisplayName'

                FROM 
	                (
		                SELECT TOP 1 * 
		                FROM COMM_ProductTechnorailSingleMappings 
			                WHERE TechnorailID = @technorailArticleID order by MappingTypeID DESC
	                ) MAPPING
		                INNER JOIN COMM_Products P on P.ProductID = MAPPING.ProductID
		                INNER JOIN COMM_ProductCategories CAT on CAT.ProductCategoryID = P.ProductCategoryID
		                LEFT JOIN COMM_BaseConfigurations CONF on CONF.MainProductCode = P.ProductCode

                WHERE TechnorailID = @technorailArticleID
            ";

            #endregion

            var sqlParameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@technorailArticleID",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = technorailArticleId
                }
            };

            result = dal.Context.Database.SqlQuery<string>(sql, sqlParameters.ToArray()).FirstOrDefault();

            return result;
        }


        public bool IsDomainUseExternalDns(string domainName)
        {
            var dnsServerList = ConfigurationManager.AppSettings["DnsServerList"].Split(';');
            return !LookupService.IsArubaDomain(domainName, dnsServerList);
        }

        public List<DiscountItem> GetItemsDiscount(string brandCode, string priceListCode, string productCode, string productCategoryCode, int duration, int quantity, decimal unitPrice, Dictionary<string, string> provisioningParameters, int pricingTypeId, string context)
        {
            //Get discount to use
            var discounts = GetAllActiveDiscounts(brandCode, priceListCode);
            return GetItemsDiscount(discounts, productCode, productCategoryCode, duration, quantity, unitPrice, provisioningParameters, pricingTypeId, context);
        }

        public List<DiscountItem> GetItemsDiscountByContexts(List<Discount> discounts, string productCode, string productCategoryCode, int duration, int quantity, decimal unitPrice, Dictionary<string, string> provisioningParameters, int pricingTypeId, List<string> contexts)
        {
            var discountsToApply = new List<DiscountItem>();

            List<string> contextsToApply = contexts != null && contexts.Count > 0 ? contexts : new List<string> { null };
            foreach (string context in contextsToApply)
            {
                List<DiscountItem> foundDiscounts = GetItemsDiscount(discounts, productCode, productCategoryCode, duration, quantity, unitPrice, provisioningParameters, pricingTypeId, context);
                foreach (DiscountItem foundDiscount in foundDiscounts)
                {
                    Discount discount = discounts.Single(d => d.DiscountCode == foundDiscount.AppliedDiscountCode);

                    if (discount.Context == context)
                    {
                        discountsToApply.Add(foundDiscount);
                    }
                }
            }

            return discountsToApply;
        }

        public List<DiscountItem> GetItemsDiscount(List<Discount> discounts, string productCode, string productCategoryCode, int duration, int quantity, decimal unitPrice, Dictionary<string, string> provisioningParameters, int pricingTypeId, string context)
        {
            var discountsToApply = new List<Discount>();
            var result = new List<DiscountItem>();

            foreach (var discount in discounts.Where(d => d.ApplyToOrder == false))
            {
                Regex ProvisioningParameterValueExpressionRegex = null;
                if (!string.IsNullOrWhiteSpace(discount.ProvisioningParameterValueExpression))
                {
                    ProvisioningParameterValueExpressionRegex = new Regex(discount.ProvisioningParameterValueExpression);
                }

                if ((discount.ProductCode == productCode || discount.ProductCode == null) &&
                    (discount.CategoryCode == productCategoryCode || discount.CategoryCode == null) &&
                    (discount.FromDuration <= duration || discount.FromDuration == null) &&
                    (discount.ToDuration >= duration || discount.ToDuration == null) &&
                    (discount.FromQuantity <= quantity || discount.FromQuantity == null) &&
                    (discount.ToQuantity >= quantity || discount.ToQuantity == null) &&
                    (discount.Context == context || discount.Context == null) &&
                    (discount.PricingTypeID == pricingTypeId || discount.PricingTypeID == null) &&
                    (discount.ProvisioningParameterName == null || provisioningParameters.ContainsKey(discount.ProvisioningParameterName)) &&
                    ((discount.ProvisioningParameterName != null && ProvisioningParameterValueExpressionRegex != null && ProvisioningParameterValueExpressionRegex.IsMatch(provisioningParameters[discount.ProvisioningParameterName])) || ProvisioningParameterValueExpressionRegex == null)
                    )
                {
                    discountsToApply.Add(discount);
                }
            }

            //Apply discounts
            foreach (var discountToApply in discountsToApply)
            {
                int? durationDiscounted = 0;
                int? quantityDiscounted = 0;
                int? durationAdded = 0;
                decimal unitPriceDiscounted = 0;

                if (discountToApply.BehaviourType == DiscountBehaviourType.ApplyOnUnitPrice)
                {

                    if (discountToApply.DiscountPrice.HasValue)
                    {
                        unitPriceDiscounted = unitPrice - discountToApply.DiscountPrice.Value;
                    }
                    else if (discountToApply.DiscountRate.HasValue)
                    {
                        unitPriceDiscounted = unitPrice - (unitPrice * discountToApply.DiscountRate.Value);
                    }

                    //Apply on duration
                    if (discountToApply.ApplyDuration.HasValue)
                    {
                        if (discountToApply.ApplyDuration > duration)
                        {
                            durationDiscounted = duration;
                        }
                        else
                        {
                            durationDiscounted = discountToApply.ApplyDuration.Value;
                        }
                    }
                    else
                    {
                        durationDiscounted = null;
                    }

                    //Apply on quantity
                    if (discountToApply.ApplyQuantity.HasValue)
                    {
                        if (discountToApply.ApplyQuantity > quantity)
                        {
                            quantityDiscounted = quantity;
                        }
                        else
                        {
                            quantityDiscounted = discountToApply.ApplyQuantity.Value;
                        }
                    }
                    else
                    {
                        quantityDiscounted = null;
                    }

                    //Add Duration
                    if (discountToApply.AddDuration.HasValue)
                    {
                        durationAdded = discountToApply.AddDuration.Value;
                    }
                    else
                    {
                        durationAdded = null;
                    }
                }

                result.Add(new DiscountItem()
                {
                    AppliedDiscountCode = discountToApply.DiscountCode,
                    AppliedOnDuration = durationDiscounted,
                    AppliedOnProductCode = productCode,
                    AppliedOnQuantity = quantityDiscounted,
                    DiscountedPrice = unitPriceDiscounted,
                    OrderIndex = discountToApply.OrderIndex,
                    ProductCodeDiscount = discountToApply.ProductCodeDiscount,
                    AddDuration = durationAdded
                });

            }

            return result;
        }




        public decimal GetProductPriceDiscounted(string brandCode, string priceListCode, string productCode, string productCategoryCode, int duration, int quantity, decimal price, Dictionary<string, string> provisioningParameters, int pricingTypeId, string context)
        {
            decimal discountedPrice = 0;
            var discountItems = GetItemsDiscount(brandCode, priceListCode, productCode, productCategoryCode, duration, quantity, price, provisioningParameters, pricingTypeId, context);
            discountedPrice = price - discountItems.Sum(di => di.DiscountedPrice);
            return discountedPrice;
        }

        public List<PaymentProductGroup> GetAllowedPaymentTypes(string countryCode, PaymentCurrency currency, PaymentProvider paymentProvider, bool tokenize)
        {
            var cbaService = ServiceManager.Get_CBA_ServiceClient(); 

            //PaymentProvider Mapping
            var cbaProvider = (ServiceReferences.CBA_ServiceReference.Provider)paymentProvider;
            var cbaProviders = new List<ServiceReferences.CBA_ServiceReference.Provider>() { cbaProvider }.ToArray();

            //Currency Mapping
            var cbaCurrency = (ServiceReferences.CBA_ServiceReference.Currency)currency;

            //Company Mapping
            var companyId = dal.Context.Get_CerberoCompanyId_By_CompanyCode(UserContext.CompanyCode).FirstOrDefault();

            var result = cbaService.HostedCheckoutProductsGet(new ServiceReferences.CBA_ServiceReference.HostedCheckoutProductsGet_Request()
            {
                AllowsTokenization = tokenize,
                Company_ID = companyId.Value,
                Correlation_ID = new Guid(),
                CountryCode = countryCode,
                Currency = cbaCurrency,
                Providers = cbaProviders
            });

            if (result != null)
            {
                switch (paymentProvider)
                {
                    case PaymentProvider.INGENICO:
                        List<PaymentProductGroup> resultIngenico = null;

                        resultIngenico = result.Ingenico != null ? result.Ingenico.Select(p => (PaymentProductGroup)p).ToList() : null;
                        resultIngenico = ForceDeferredPaymentType(resultIngenico);
                        return resultIngenico;
                    case PaymentProvider.PAYPAL:
                        return result.PayPal != null ? result.PayPal.Select(p => (PaymentProductGroup)p).ToList() : null;
                    case PaymentProvider.SELLA:
                        return result.Sella != null ? result.Sella.Select(p => (PaymentProductGroup)p).ToList() : null;
                    default:
                        return null;
                }
            }

            return null;
        }

        private List<PaymentProductGroup> ForceDeferredPaymentType(List<PaymentProductGroup> paymentProducts)
        {
            //forzato pagamento DEFERRED per far comparire il wiretransfer sul carrello cloud anche per gli utenti stranieri
            if (paymentProducts == null || !paymentProducts.Any())
            {
                paymentProducts = new List<PaymentProductGroup>();
            }
            paymentProducts.Add(PaymentProductGroup.DEFERRED);
            return paymentProducts;
                
        }

        public GetFraudRiskAssessmentResponse GetFraudRiskAssessment(DTO.GetFraudRiskAssessmentRequest data, string ipAddress, string appName, RiskAssessmentChannelType? channelType = null)
        {
            GetFraudRiskAssessmentResponse result = null;
            var request = GetRiskAssessmentRequest(data, ipAddress, appName, channelType);

            //Make call
            using (HttpClient client = new HttpClient())
            {
                var fraudPreventionSystemUri = ConfigurationManager.AppSettings["FraudPreventionSystemUri"];
                client.BaseAddress = new Uri(fraudPreventionSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                DTO.ExternalServices.PutRiskAssessmentResponse putRiskAssessmentResponse = null;

                var requestId = Guid.NewGuid();
                using (HttpResponseMessage response = client.PutAsJsonAsync(string.Format("api/RiskAssessment/{0}", requestId.ToString()), request).Result)
                {
                    var resHttpCall = response.EnsureSuccessStatusCode();
                    putRiskAssessmentResponse = response.Content.ReadAsAsync<DTO.ExternalServices.PutRiskAssessmentResponse>().Result;
                }

                if (putRiskAssessmentResponse != null && !string.IsNullOrWhiteSpace(putRiskAssessmentResponse.AlgorithmId))
                {
                    using (HttpResponseMessage response = client.GetAsync(string.Format("api/RiskAssessment/{0}?algorithmId={1}", requestId.ToString(), putRiskAssessmentResponse.AlgorithmId)).Result)
                    {
                        var resHttpCall = response.EnsureSuccessStatusCode();
                        var getRiskAssessmentResponse = response.Content.ReadAsAsync<DTO.ExternalServices.GetRiskAssessmentResponse>().Result;

                        result = new GetFraudRiskAssessmentResponse()
                        {
                            Result = getRiskAssessmentResponse.Result,
                            OperationId = requestId.ToString(),
                            Details = new List<FraudRiskAssessmentDetail>()

                        };

                        foreach (var detail in getRiskAssessmentResponse.Details)
                        {
                            result.Details.Add(new FraudRiskAssessmentDetail()
                            {
                                Result = detail.Result,
                                Type = detail.Type
                            });
                        }
                    }
                }

            }

            return result;
        }

        public bool RiskAssessmentAddOrder(DTO.SetRiskAssessmentOrderRequest request)
        {
            var fraudPreventionSystemUri = ConfigurationManager.AppSettings["FraudPreventionSystemUri"];

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(fraudPreventionSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var requestApi = new
                {
                    OrderId = request.OrderId.ToString()
                };

                using (HttpResponseMessage response = client.PostAsJsonAsync(string.Format("api/RiskAssessment/{0}/order", request.OperationId), requestApi).Result)
                {
                    return response.IsSuccessStatusCode;
                }
            }
        }

        public GetFraudRiskAssessmentResponse GetFraudRiskAssessmentWithCache(DTO.GetFraudRiskAssessmentRequest data, string ipAddress, string appName, RiskAssessmentChannelType? channelType = null)
        {
            GetFraudRiskAssessmentResponse result = null;

            var request = GetRiskAssessmentRequest(data, ipAddress, appName, channelType);

            //Make call
            using (HttpClient client = new HttpClient())
            {
                var fraudPreventionSystemUri = ConfigurationManager.AppSettings["FraudPreventionSystemUri"];
                client.BaseAddress = new Uri(fraudPreventionSystemUri);

                // Add an Accept header for JSON format.
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                PutRiskAssessmentResponse putRiskAssessmentResponse = null;


                //Get cache value
                using (HttpResponseMessage response = client.GetAsync(string.Format("api/RiskAssessment/?companyId={0}&orderId={1}", UserContext.CompanyID, data.OrderId)).Result)
                {
                    RiskAssessmentOrderResponse riskResponse = null;

                    if (response.IsSuccessStatusCode)
                    {
                        riskResponse = response.Content.ReadAsAsync<DTO.ExternalServices.RiskAssessmentOrderResponse>().Result;
                    }

                    if (riskResponse != null && riskResponse?.Result == true)
                    {
                        result = new GetFraudRiskAssessmentResponse()
                        {
                            Result = riskResponse.Result,
                            OperationId = riskResponse.Id,
                            Details = new List<FraudRiskAssessmentDetail>()

                        };

                        foreach (var detail in riskResponse.Details)
                        {
                            result.Details.Add(new FraudRiskAssessmentDetail()
                            {
                                Result = detail.Result,
                                Type = detail.Type
                            });
                        }
                    }
                }

                if (result == null)
                {
                    var requestId = Guid.NewGuid();
                    using (HttpResponseMessage response = client.PutAsJsonAsync(string.Format("api/RiskAssessment/{0}", requestId.ToString()), request).Result)
                    {
                        var resHttpCall = response.EnsureSuccessStatusCode();
                        putRiskAssessmentResponse = response.Content.ReadAsAsync<DTO.ExternalServices.PutRiskAssessmentResponse>().Result;
                    }

                    if (putRiskAssessmentResponse != null && !string.IsNullOrWhiteSpace(putRiskAssessmentResponse.AlgorithmId))
                    {
                        using (HttpResponseMessage response = client.GetAsync(string.Format("api/RiskAssessment/{0}?algorithmId={1}", requestId.ToString(), putRiskAssessmentResponse.AlgorithmId)).Result)
                        {
                            var resHttpCall = response.EnsureSuccessStatusCode();
                            var getRiskAssessmentResponse = response.Content.ReadAsAsync<DTO.ExternalServices.GetRiskAssessmentResponse>().Result;

                            result = new GetFraudRiskAssessmentResponse()
                            {
                                Result = getRiskAssessmentResponse.Result,
                                OperationId = requestId.ToString(),
                                Details = new List<FraudRiskAssessmentDetail>()

                            };

                            foreach (var detail in getRiskAssessmentResponse.Details)
                            {
                                result.Details.Add(new FraudRiskAssessmentDetail()
                                {
                                    Result = detail.Result,
                                    Type = detail.Type
                                });
                            }
                        }
                    }
                }
            }

            return result;
        }

        private DTO.ExternalServices.RiskAssessmentRequest GetRiskAssessmentRequest(
            DTO.GetFraudRiskAssessmentRequest data,
            string ipAddress,
            string appName,
            RiskAssessmentChannelType? channelType = null)
        {
            //Fill request
            int customerId = UserContext.IDAnagraficaTechnorail.Value;
            string login = UserContext.UserName;

            var voucherReadModelInterface = new VOUCHER_ReadModelInterface(UserContext);
            var readModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var customerDetails = readModelInterface.GetAnagraficaDetails(customerId);
            var loginCreationDate = readModelInterface.GetLastLoginCreationDate(login);
            var technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            DateTime orderCreationDate = DateTime.Now;

            try
            {
                orderCreationDate = GetOrderCreationDate(data.OrderId);
            }
            catch { }

            var request = new DTO.ExternalServices.RiskAssessmentRequest()
            {
                CompanyId = UserContext.CompanyID,
                IPAddress = ipAddress,
                Website = appName,
                Order = new Business.DTO.ExternalServices.RiskAssessmentOrder()
                {
                    AmountOfMoney = new Business.DTO.ExternalServices.AmountOfMoney() { Amount = data.OrderAmount },
                    OrderId = data.OrderId,
                    CreationDate = orderCreationDate,
                    ProductTypeId = (int)data.ProductTypeId,
                    OrderType = (int)data.OrderType,
                    ServiceType = (int)data.RiskAssessmentServiceType,
                    Customer = new DTO.ExternalServices.RiskAssessmentCustomer()
                    {
                        MerchantCustomerId = customerId.ToString(),
                        BillingAddress = new DTO.ExternalServices.RiskAssessmentAddress() { CountryCode = customerDetails.CountryCode },
                        ShippingAddress = new DTO.ExternalServices.RiskAssessmentAddress() { CountryCode = customerDetails.CountryCode },
                        CreationDate = loginCreationDate ?? DateTime.MinValue,
                        Login = login,
                        ContactDetails = new DTO.ExternalServices.RiskAssessmentContactDetails()
                        {
                            EmailAddress = customerDetails.Email,
                            PhoneNumber = customerDetails.PhoneNumber != null ? customerDetails.PhoneNumber.ToString() : null,
                            MobilePhoneNumber = customerDetails.MobilePhoneNumber != null ? customerDetails.MobilePhoneNumber.ToString() : null,
                            InvoiceEmailAddress = customerDetails.Email
                        },
                        PersonalInformation = new DTO.ExternalServices.RiskAssessmentPersonalInformation()
                        {
                            Name = new DTO.ExternalServices.RiskAssessmentPersonalName()
                            {
                                FirstName = customerDetails.FirstName,
                                Surname = customerDetails.LastName
                            }
                        }
                    }
                }
            };

            #region Voucher

            if (data.VoucherAmount.HasValue)
            {
                request.Order.VoucherDetails = new RiskAssessmentVoucherDetails()
                {
                    AmountOfMoney = new AmountOfMoney()
                    {
                        Amount = data.VoucherAmount.Value,
                    }
                };
            }
            //Check on [ArubaVoucher].[dbo].[VoucherUse] table if the order have a voucher
            else if (!string.IsNullOrWhiteSpace(data.OrderId))
            {
                var voucherUse = voucherReadModelInterface
                    .GetVoucherUsesByOrderCode(data.OrderId)
                    .FirstOrDefault();

                if (voucherUse != null)
                {
                    request.Order.VoucherDetails = new RiskAssessmentVoucherDetails()
                    {
                        AmountOfMoney = new AmountOfMoney()
                        {
                            Amount = voucherUse.DiscountAmount,
                        }
                    };
                }
            }
            #endregion

            #region Cloud
            //Cloud
            if (data.ProductTypeId == RiskAssessmentProductType.Cloud)
            {
                DateTime? accountCreationDate = null;
                var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                var cloudComputing = technoCloudReadModelInterface.GetActiveCloudComputing(UserContext.IDLoginTechnorail.Value);
                if (cloudComputing != null)
                {
                    accountCreationDate = cloudComputing.ActivationDate;
                }

                // Get channeltype
                if (!channelType.HasValue)
                {
                    if (cloudComputing != null && cloudComputing.ParentCompanyId.HasValue)
                    {
                        channelType = RiskAssessmentChannelType.RESELLER;
                    }
                    else
                    {
                        channelType = RiskAssessmentChannelType.DIRECT;
                    }
                }

                //Get cloudCompanyId
                int? cloudCompanyId = (int?)null;
                if (cloudComputing != null)
                {
                    if (cloudComputing.ParentCompanyId.HasValue)
                    {
                        cloudCompanyId = cloudComputing.ParentCompanyId;
                    }
                    else
                    {
                        cloudCompanyId = cloudComputing.CompanyID;
                    }
                }

                //Get cloudContactEmail
                string cloudContactEmail = null;
                string cloudContactPhoneNumber = null;
                if (cloudComputing != null && cloudComputing.UserID.HasValue)
                {
                    cloudContactEmail = technoCloudReadModelInterface.GetCloudUserContactEMail(cloudComputing.UserID.Value, cloudCompanyId);
                    cloudContactPhoneNumber = technoCloudReadModelInterface.GetCloudUserContactPhoneNumber(cloudComputing.UserID.Value, cloudCompanyId);
                }

                request.Order.CloudDetails = new Business.DTO.ExternalServices.RiskAssessmentCloudDetails()
                {
                    ChannelType = (int)channelType.Value,
                    Account = new RiskAssessmentCloudDetailsAccount()
                    {
                        CreationDate = accountCreationDate,
                        NotificationEmail = cloudContactEmail,
                        CloudMobileNumber = cloudContactPhoneNumber
                    },
                };

            }
            #endregion
            #region Server dedicati
            else if (data.ProductTypeId == RiskAssessmentProductType.ServerDedicati)
            {
                if (!channelType.HasValue)
                    channelType = RiskAssessmentChannelType.DIRECT;//Default Value

                request.Order.DedicatedServerDetails = new RiskAssessmentDedicatedServerDetails()
                {
                    ChannelType = (int)channelType.Value,
                };

                if (data.ServiceId.HasValue && data.ServiceType.HasValue)
                {
                    if (data.ServiceType.Value == DTOEnums.ServiceType.DedicatedServer)
                    {
                        var serverInfo = technorailDal.ArubaTechnorailContext.USP_DedicatedServers_GetServer(data.ServiceId.Value).FirstOrDefault();

                        if (serverInfo != null)
                        {
                            request.Order.DedicatedServerDetails.Accounts = new List<RiskAssessmentDedicatedServerDetailsAccount>()
                            {
                                new RiskAssessmentDedicatedServerDetailsAccount()
                                {
                                    Name = serverInfo.NomeServer,
                                    CreationDate = serverInfo.DataAttivazione
                                }
                            };
                        }
                    }
                    else if (data.ServiceType.Value == DTOEnums.ServiceType.Housing)
                    {
                        var housingInfo = technorailDal.ArubaTechnorailContext.USP_Housing_GetHousing(data.ServiceId.Value).FirstOrDefault();

                        if (housingInfo != null)
                        {
                            request.Order.DedicatedServerDetails.Accounts = new List<RiskAssessmentDedicatedServerDetailsAccount>()
                            {
                                new RiskAssessmentDedicatedServerDetailsAccount()
                                {
                                    Name = housingInfo.NomeServer,
                                    CreationDate = housingInfo.DataAttivazione
                                }
                            };
                        }
                    }

                }
            }
            #endregion
            #region Altri prodotti
            else if (data.ProductTypeId == RiskAssessmentProductType.AltriProdotti)
            {
                if (!data.ServiceType.HasValue || data.ServiceType == DTOEnums.ServiceType.SmsTrendoo)
                {
                    var orderItems = technorailDal.ArubaTechnorailContext.USP_Items_GetItemsByOrderId(data.OrderId.ToInt()).ToList();
                    if (orderItems != null)
                    {
                        var item = orderItems.FirstOrDefault(i => i.IDCollegamento.HasValue);
                        if (item != null)
                        {
                            var profileId = item.IDCollegamento;
                            var profileInfo = technorailDal.ArubaTechnorailContext.USP_SmsCart_GetProfileInfo(profileId).FirstOrDefault();

                            if (profileInfo != null)
                            {
                                request.Order.AllProdDetails = new Business.DTO.ExternalServices.RiskAssessmentAllProdDetails()
                                {
                                    Account = new RiskAssessmentAllProdDetailsAccount()
                                    {
                                        CreationDate = profileInfo.DataCreazione,
                                        Name = profileInfo.UsernameMobyt
                                    },
                                };

                            }
                        }
                    }
                }

            }
            #endregion

            return request;
        }

        /// <summary>
        /// Get creation date of Order or MultiOrder
        /// </summary>
        /// <param name="orderId">OrderID or MultiOrderID</param>
        /// <returns></returns>
        public DateTime GetOrderCreationDate(string orderId)
        {

            var technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            DateTime orderDate = DateTime.Now;

            //Check if order or multiorder
            if (orderId.StartsWith("MO", StringComparison.InvariantCultureIgnoreCase))
            {
                //multiorder
                var multiOrderDetail = technoReadModelInterface.GetMultiorderdetail(orderId);
                if (multiOrderDetail != null && multiOrderDetail.Orders != null && multiOrderDetail.Orders.Any())
                {
                    var orderIdInt = multiOrderDetail.Orders.First().OrderId;
                    var orderDetail = technoReadModelInterface.GetOrderDetail(orderIdInt);

                    if (orderDetail.DataOrdine.HasValue)
                        orderDate = orderDetail.DataOrdine.Value;
                }
            }
            else
            {
                //order
                var orderDetail = technoReadModelInterface.GetOrderDetail(Convert.ToInt32(orderId));

                if (orderDetail.DataOrdine.HasValue)
                    orderDate = orderDetail.DataOrdine.Value;
            }

            return orderDate;
        }

        public string GetProductCodeByIdVarianteArticolo(int IDVarianteArticolo)
        {
            var prodMap = dal.Context.USP_GetProductCodeByIdVarianteArticolo(IDVarianteArticolo).FirstOrDefault();
            if (prodMap != null)
            {
                return prodMap.ProductCode;
            }
            return null;
        }

        public CloudState GetCloudState(string key)
        {
            var state = dal.Context.USP_CLOUD_GetState(key).SingleOrDefault();

            if (state == null || string.IsNullOrEmpty(state.State))
                return new CloudState();

            return JsonSerializer.StringToObject<CloudState>(state.State);
        }

        public PaginatedResult<BlackListItemToSync> GetBlackListItemsToSync(DateTime? fromDate, BlacklistItemTypes itemType, int pageNum, int pageSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var items = dal.Context.USP_BLK_GetBlackListItemsToSync(fromDate, (int)itemType, pageNum, pageSize, totRec)
                .Select(u => new BlackListItemToSync
                {
                    CreatedBy = u.CreatedBy,
                    CreatedOnUtc = u.CreatedOnUtc,
                    Description = u.Description,
                    EntryTypeID = u.EntryTypeID,
                    Item = u.Item,
                    ItemID = u.ItemID,
                    ItemType = (BlacklistItemTypes)u.ItemTypeID,
                    Status = (Business.ReadModel.Blacklist.BlacklistStatuses)u.StatusID
                }).ToList();

            return new PaginatedResult<BlackListItemToSync>
            {
                Items = items,
                PageNum = pageNum,
                TotalItems = (int)totRec.Value
            };
        }

        public ServiceAutomaticPaymentsAuthAmount GetServiceAutomaticPaymentsAuthAmount(int serviceId, DTOEnums.ServiceType serviceType)
        {
            var serviceManager = new ServiceManager();
            using (AddebitiService.AddebitiSoapClient addebitiService = serviceManager.GetAddebitiService())
            {
                AddebitiService.WebServiceResultOfNullableOfDecimal result = addebitiService.GetServiceRenewOrderCostByService(serviceId, (int)serviceType);

                if (!result.Success)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_GETSERVICEAUTOMATICPAYMENTSAUTHAMOUNT_ADDEBITIERROR.AddPar(result.ResultCode, result.ResultMessage));
                }

                return new ServiceAutomaticPaymentsAuthAmount { AuthenticationAmount = result.Value };
            }
        }

        public DeviceAutomaticPaymentsAuthAmount GetDeviceAutomaticPaymentsAuthAmount(int deviceId)
        {
            var serviceManager = new ServiceManager();
            AddebitiService.ServiceRenewOrderMaxAmountRequest request = new AddebitiService.ServiceRenewOrderMaxAmountRequest()
            {
                DeviceId = deviceId
            };
            using (AddebitiService.AddebitiSoapClient addebitiService = serviceManager.GetAddebitiService())
            {
                AddebitiService.WebServiceResultOfNullableOfDecimal result = addebitiService.CalculateMaxAutoRenewAmount(request);

                if (!result.Success)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_GETDEVICEAUTOMATICPAYMENTSAUTHAMOUNT_ADDEBITIERROR.AddPar(result.ResultCode, result.ResultMessage));
                }

                return new DeviceAutomaticPaymentsAuthAmount { AuthenticationAmount = result.Value };
            }
        }

        public LoginAutomaticPaymentsAuthAmount GetLoginAutomaticPaymentsAuthAmount(string login)
        {
            var serviceManager = new ServiceManager();
            AddebitiService.ServiceRenewOrderMaxAmountRequest request = new AddebitiService.ServiceRenewOrderMaxAmountRequest()
            {
                Login = login

            };
            using (AddebitiService.AddebitiSoapClient addebitiService = serviceManager.GetAddebitiService())
            {
                AddebitiService.WebServiceResultOfNullableOfDecimal result = addebitiService.CalculateMaxAutoRenewAmount(request);

                if (!result.Success)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_GETLOGINAUTOMATICPAYMENTSAUTHAMOUNT_ADDEBITIERROR.AddPar(result.ResultCode, result.ResultMessage));
                }

                return new LoginAutomaticPaymentsAuthAmount { AuthenticationAmount = result.Value };
            }
        }

        public List<ProductFeature> GetProductFeatures(string productCode)
        {
            return dal.Context.GetProductFeatures(productCode).Select(feature => new ProductFeature {
                ProductFeatureCode = feature.ProductFeatureCode,
                Name = feature.Name,
                Value = feature.Value,
                UnitAbbreviation = feature.Abbreviation,
                UnitName = feature.EnglishName
            }).ToList();
        }

        public int GetProductIDByProductCode(string productCode)
        {            
            return dal.Context.GetPriceListElementsByProduct(productCode).Select(p => p.ProductID).Distinct().First();
        }

        public int? Get_TechnorailID_Articoli(string priceListElementID)
        {
            return dal.Context.Get_TechnorailID_Articoli(priceListElementID).FirstOrDefault();
    }

    }

    public interface IConventionReadModelInterface
    {
        List<ServiceConventionProduct> GetServiceConventionProducts(string serviceCode, string conventionCode, DateTime? ValidInDate);
    }
}