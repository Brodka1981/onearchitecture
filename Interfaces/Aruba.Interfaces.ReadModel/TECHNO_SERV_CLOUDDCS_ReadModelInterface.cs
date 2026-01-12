using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Common;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.SDN;
using Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.Bundle;
using Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.SQLQueryResults;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Common.CloudDcs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace Aruba.Interfaces.ReadModel
{
    public partial class TECHNO_SERV_ReadModelInterface
    {

        #region constants
        /// <summary>
        /// Number of days before expiration starting from which service upgrades are no longer allowed (even though the service is still active).
        /// Default: 15 days
        /// </summary>
        public static int CLOUDDCS_SERVICES_UPGRADETHRESHOLD {
            get {
                int threshold;
                return int.TryParse(ConfigurationManager.AppSettings["CloudDcs_Services_UpgradeThreshold"], out threshold) ? threshold : 15;
            }
        }
        #endregion constants

        #region BUNDLES

        public CloudDcsPaginatedList<CloudDcsBundleContent> GetCloudDcsBundles(string bundleType, string bundleName, string sortBy, string sortMode, int? pageSize, int? offset)
        {
            if (pageSize <= 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_INVALID_PARAMETERS.AddPar(nameof(pageSize), pageSize));
            }

            if (offset < 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_INVALID_PARAMETERS.AddPar(nameof(offset), offset));
            }

            var retBundles = new List<CloudDcsBundleContent>();

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var bundles = dal.ArubaTechnorailContext.USP_CloudDcs_GetPaginatedBundleList(bundleType, idLogin, cloudUsername, bundleName, sortBy?.ToUpper(), sortMode?.ToUpper(), pageSize, offset).ToList();

            if (bundles[0].Idx != null)
            {
                foreach (var bundle in bundles)
                {
                retBundles.Add(new CloudDcsBundleContent
                {
                    Id = bundle.BundleId ?? 0,
                    Name = bundle.BundleName,
                        Status = (CloudDcsBundleStatus)Enum.Parse(typeof(CloudDcsBundleStatus), bundle.Status),
                    ActivationDate = bundle.ActivationDate,
                    ExpirationDate = bundle.ExpirationDate,
                    NumServices = bundle.NumServices ?? 0,
                });
            }
            }

            return new CloudDcsPaginatedList<CloudDcsBundleContent>()
            {
                Items = retBundles,
                Offset = offset ?? 0,
                TotalItems = bundles?.FirstOrDefault()?.TotalRows ?? 0
            };
        }

        public List<CloudDcsBundleConfiguration> GetCloudDcsBundleConfigurations(string bundleType, string priceListCode)
        {
            var retConfigs = new List<CloudDcsBundleConfiguration>();

            try
            {
                var bundleConfigs = dal.ArubaTechnorailContext.USP_CloudDcs_GetBundleConfigurations(bundleType, priceListCode).ToList();

                foreach (var conf in bundleConfigs)
                {
                    var config = new CloudDcsBundleConfiguration()
                    {
                        BundleConfigurationCode = conf.MyDatacenterProjectBundleConfigurationCode,
                        ModuleType = (MyDatacenterModuleType)conf.ServiceTypeId,
                        ProductCode = conf.ProductCode,
                        Quantity = conf.Quantity,
                        Price = conf.Price,
                    };

                    retConfigs.Add(config);
                }

            }
            catch (Exception ex)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC, ex);
            }

            return retConfigs;
        }

        public CloudDcsBundleDetails GetCloudDcsBundleDetails(int bundleID, string serviceName = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? offset = null, bool calculatePrice = false)
        {
            CloudDcsBundleDetails retBundle = new CloudDcsBundleDetails();

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            if (pageSize <= 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_INVALID_PARAMETERS.AddPar(nameof(pageSize), pageSize));
            }

            if (offset < 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_INVALID_PARAMETERS.AddPar(nameof(offset), offset));
            }

            try
            {
                var bundleModules = dal.ArubaTechnorailContext.USP_CloudDcs_GetBundleModules(bundleID, idLogin, cloudUsername, serviceName, sortBy?.ToUpper(), sortMode?.ToUpper(), pageSize, offset).ToList();

                if (bundleModules?.Count() > 0)
                {
                    var topService = bundleModules.FirstOrDefault();

                    retBundle.Id = bundleID;
                    retBundle.Name = topService.BundleName;
                    retBundle.ServerFarmCode = topService.ServerFarmCode;
                    retBundle.ActivationDate = bundleModules.Max(m => m.ActivationDate);
                    retBundle.ExpirationDate = bundleModules.Max(m => m.ExpirationDate);

                    retBundle.NumServices = bundleModules.Count();
                    retBundle.BundleContent = new List<CloudDcsBundleService>();

                    var bundleStatusActive = bundleModules.Sum(m => Convert.ToInt32(m.BundleServiceActive));
                    var bundleStatusSuspended = bundleModules.Sum(m => Convert.ToInt32(m.BundleServiceSuspended));
                    var bundleStatusSpianato = bundleModules.Sum(m => Convert.ToInt32(m.BundleServiceSpianato));

                    if (bundleStatusActive == bundleModules.Count()) retBundle.Status = CloudDcsBundleStatus.Active;
                    if (bundleStatusSuspended > 0) retBundle.Status = CloudDcsBundleStatus.Suspended;

                    retBundle.AutoRenewEnabled = bundleModules.All(m => m.AutorenewEnabled == true);
                    retBundle.RenewAllowed = !bundleModules.Any(m => m.HasUnevadedItems == true);

                    retBundle.AutoRenewInfo = new CloudDcsBundleAutoRenewInfo
                    {
                        DeviceId = topService.DeviceID ?? 0,
                        DeviceType = topService.DeviceType ?? 0,
                        RenewMonths = topService.RenewMonths ?? 0,
                    };

                    var bundleMonthlyPrice = (decimal)0.00;

                    foreach (var module in bundleModules)
                    {
                        var bundleService = new CloudDcsBundleService
                        {
                            ServiceID = module.BundleServiceID,
                            ServiceName = module.BundleServiceName,
                            ServiceType = (MyDatacenterModuleType)module.BundleServiceType
                        };

                        if (module.BundleServiceActive ?? false) bundleService.ServiceStatus = CloudDcsModuleStatus.Active;
                        if (module.BundleServiceSuspended ?? false) bundleService.ServiceStatus = CloudDcsModuleStatus.Suspended;
                        if (module.BundleServiceSpianato ?? false) bundleService.ServiceStatus = CloudDcsModuleStatus.Spianato;

                        if(calculatePrice)
                        {
                            bundleMonthlyPrice += CalculateServicePrice(module.BundleServiceID, (MyDatacenterModuleType)module.BundleServiceType, 1);
                        }

                        retBundle.BundleContent.Add(bundleService);
                    }

                    retBundle.MonthlyUnitPrice = bundleMonthlyPrice;
                }
            }
            catch (Exception ex)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC, ex);
            }


            return retBundle;
        }

        #endregion BUNDLES

        #region SERVERS

        public CloudDcsPaginatedList<CloudDcsServer> GetCloudDcsServers(string serverName, string sortBy, string sortMode, int? pageSize, int? offset)
        {

            if (pageSize <= 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_INVALID_PARAMETERS.AddPar(nameof(pageSize), pageSize));
            }

            if (offset < 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_INVALID_PARAMETERS.AddPar(nameof(offset), offset));
            }

            var retServers = new List<CloudDcsServer>();

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var servers = dal.ArubaTechnorailContext.USP_CloudDcs_GetPaginatedServersList(idLogin, cloudUsername, serverName, sortBy?.ToUpper(), sortMode?.ToUpper(), pageSize, offset).ToList();

            if (servers[0].Idx != null) //if idx is null then usp has returned no results
            {

                var readModelInterface = new COMM_ReadModelInterface(UserContext);
                COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);   //<<-- inits/refreshes catalog cache (static dictionaries)
                var baseConfigurations = readModelInterface.GetAllMyDatacenterBaseConfigurations();

                foreach (var srv in servers)
                {
                    string srvCPU = null;
                    string srvGPU = null;
                    string srvRAM = null;
                    string srvHDD = null;

                    //List<string> IncludedInFoldersList = new List<string>();

                    var baseConfigurationProducts = baseConfigurations.Where(bcp => bcp.TechnorailArticleId == srv.MainArticleId && bcp.StartDate < srv.FirstOrderDate);

                    //ModelTypeCode
                    var modelTypeCode = baseConfigurationProducts.FirstOrDefault()?.ServerCategoryCode;

                    //CPU
                    srvCPU = GetBaseConfigServerAddonName(srv.CPU, "CPUNV", baseConfigurationProducts);

                    //GPU
                    srvGPU = GetBaseConfigServerAddonName(null, "GPUNV", baseConfigurationProducts);

                    //RAM
                    srvRAM = GetBaseConfigServerAddonName(srv.RAM, "RAMNV", baseConfigurationProducts);

                    //HDD
                    srvHDD = GetBaseConfigServerAddonName(srv.HDD, "HDDNV", baseConfigurationProducts);

                    ////IncludedInFolders
                    //if (srv.IncludedInFolders != null)
                    //{
                    //    IncludedInFoldersList = srv.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
                    //}


                    retServers.Add(
                                    new CloudDcsServer
                                    {
                                        Id = srv.Id.Value,
                                        Name = srv.Name,
                                        Status = (CloudDcsServerStatus)Enum.Parse(typeof(CloudDcsServerStatus), srv.Status),
                                        Model = srv.Model,
                                        CPU = srvCPU,
                                        GPU = srvGPU,
                                        RAM = srvRAM,
                                        OS = srv.OS,
                                        HDD = srvHDD,
                                        IpAddress = srv.IPAddress,
                                        ServerFarmCode = srv.ServerFarmCode,
                                        //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                                        ExpirationDate = srv.ExpirationDate,
                                        ActivationDate = srv.ActivationDate,
                                        ModelTypeCode = modelTypeCode
                                    });
                }
            }

            return new CloudDcsPaginatedList<CloudDcsServer>()
            {
                Items = retServers,
                Offset = offset ?? 0,
                TotalItems = servers?.FirstOrDefault()?.TotalRows ?? 0
            };
        }

        public CloudDcsServerDetails GetCloudDcsServerDetails(int serverId)
        {

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            //COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);   //<<-- inits/refreshes catalog cache (static dictionaries)
            readModelInterface.InitializeCatalogData("Aruba", null);
            var baseConfigurations = readModelInterface.GetAllMyDatacenterBaseConfigurations();

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var cloudDcsSrvDet = dal.ArubaTechnorailContext.USP_CloudDcs_GetServerDetails(idLogin, cloudUsername, serverId).FirstOrDefault();

            if (cloudDcsSrvDet == null) {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_NOTFOUND.AddPar(serverId));
            }

            string srvCPU = null;
            string srvGPU = null;
            string srvRAM = null;
            string srvHDD = null;

            var IncludedInFoldersList = new List<string>();
            var Components = new List<CloudDcsServerComponent>();

            var baseConfigurationProducts = baseConfigurations.Where(bcp => bcp.TechnorailArticleId == cloudDcsSrvDet.MainArticleId && bcp.StartDate < cloudDcsSrvDet.FirstOrderDate);

            //ModelTypeCode
            var modelTypeCode = baseConfigurationProducts.FirstOrDefault()?.ServerCategoryCode;

            //CPU
            srvCPU = GetBaseConfigServerAddonName(cloudDcsSrvDet.CPU, "CPUNV", baseConfigurationProducts);

            //GPU
            srvGPU = GetBaseConfigServerAddonName(null, "GPUNV", baseConfigurationProducts);

            //RAM
            srvRAM = GetBaseConfigServerAddonName(cloudDcsSrvDet.RAM, "RAMNV", baseConfigurationProducts);

            //HDD
            srvHDD = GetBaseConfigServerAddonName(cloudDcsSrvDet.HDD, "HDDNV", baseConfigurationProducts);

            //IncludedInFolders
            //if (cloudDcsSrvDet.IncludedInFolders != null)
            //{
            //    IncludedInFoldersList = cloudDcsSrvDet.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
            //}

            //Components
            if (cloudDcsSrvDet.Components != null) {

                var doc = XDocument.Parse(cloudDcsSrvDet.Components);
                Components = doc.Root.Elements("Component")
                    .Select(x => new CloudDcsServerComponent {
                        Name = (string)x.Element("Name"),
                        Quantity = (int)x.Element("Quantity")
                    }).ToList();
            }

            CloudDcsServerStatus srvStatus = (CloudDcsServerStatus)Enum.Parse(typeof(CloudDcsServerStatus), cloudDcsSrvDet.Status);

            var result = new CloudDcsServerDetails
            {
                Id = cloudDcsSrvDet.Id,
                Name = cloudDcsSrvDet.Name,
                CustomName = cloudDcsSrvDet.CustomName,
                Status = srvStatus,
                Model = cloudDcsSrvDet.Model,
                ModelTypeCode = modelTypeCode,
                CPU = srvCPU,
                GPU = srvGPU,
                RAM = srvRAM,
                OS = cloudDcsSrvDet.OS,
                HDD = srvHDD,
                IpAddress = cloudDcsSrvDet.BundleCode == "MCI" ? "" : cloudDcsSrvDet.IPAddress, //SWPMC-11353: do not show IP address if it's a MCI Bundle
                ServerFarmCode = cloudDcsSrvDet.ServerFarmCode,
                //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                ExpirationDate = cloudDcsSrvDet.ExpirationDate,
                ActivationDate = cloudDcsSrvDet.ActivationDate,
                AutoRenewEnabled = cloudDcsSrvDet.AutoRenewEnabled ?? false,
                Components = Components,
                MonthlyUnitPrice = null,
                RenewAllowed = null,
                RenewUpgradeAllowed = null,
                UpgradeAllowed = null,
                PleskLicensesInfo = null,
                AutoRenewInfo = null,
                BundleCode = cloudDcsSrvDet.BundleCode,
                BundleProjectName = cloudDcsSrvDet.BundleProjectName
            };

            if(cloudDcsSrvDet != null && cloudDcsSrvDet.AutoRenewEnabled.Value)
            {
                result.AutoRenewInfo = new CloudDcsAutoRenewInfo()
                {
                    RenewMonths = cloudDcsSrvDet.AutoRenewMonths.Value
                };
        }

            return result;
        }

        public List<CloudDcsCatalogCategory> GetCloudDcsAvailableModels(string[] categories)
        {
            const string OFFERS_CATEGORY = "OFFERTE";

            List<CloudDcsCatalogCategory> result = new List<CloudDcsCatalogCategory>();

            var commReadModel = new COMM_ReadModelInterface(UserContext);

            //if the currently logged user is bound to a custom pricelist and this is not expired and it is possible to do purchases, then retrieve the custom pricelist code and use this pricelist to execute the check for the products
            string customPriceListCode = null;
            var customPriceListInfo = commReadModel.GetCustomPriceListInfoByUser(UserContext.UserName, "DED-SRV"); 
            if (customPriceListInfo != null)
            {
                //check if this configuration is expired and return empty list if it is (active link on expired cpl-configuration policy)
                if (customPriceListInfo.IsConfigurationExpired)
                {
                    return result;
                }

                //check custom pricelist first-purchase limit date policy
                if (customPriceListInfo.ConfigurationValidityFirstPurchaseEndUtc.HasValue && customPriceListInfo.ConfigurationValidityFirstPurchaseEndUtc.Value.Date <= DateTime.UtcNow.Date)
                {
                    return result;
                }

                customPriceListCode = customPriceListInfo.PriceListCode;
            }
            
            Catalog catalog = commReadModel.GetCatalog(null, "ARUBA", "DED-SRV", false, null, customPriceListCode /*it's null if user is not bound to any custom pl*/);
            var allDiscounts = commReadModel.GetAllActiveDiscounts("Aruba", catalog.PriceList.PriceListCode);


            var soldOutProductCodes = ConfigurationManager.AppSettings["CloudDcs_ProductCodes_SoldOut"]?.Split(',');

            var validproducts = catalog.Products
                                        .Where(p => categories.Contains(p.CategoryCode)
                                                    && p.ProductPricings.Any(pp => pp.PricingTypeID == 2 
                                                    && (pp.ValidityBeginUtc == null || pp.ValidityBeginUtc <= DateTime.Now) 
                                                    && (pp.ValidityEndUtc == null || pp.ValidityEndUtc >= DateTime.Now)));
            
            var validProductCodes = validproducts.Select(p => p.ProductCode);
            
            var baseConfigurations = catalog.BaseConfigurations.Where(x => categories.Contains(x.CategoryCode)).GroupBy(c => c.CategoryCode);
            
            if(baseConfigurations.Any())
            {
                foreach (var baseConfiguration in baseConfigurations)
                {
                    var newCategory = new CloudDcsCatalogCategory(baseConfiguration.Key);

                    //Getting all the current category base configurations
                    var serverConfigs = catalog.BaseConfigurations
                                                .Where(bc => bc.CategoryCode == baseConfiguration.Key && validProductCodes.Contains(bc.MainProductCode))
                                                .OrderBy(s => s.MainProductCode.Replace("_", ""));

                    foreach (var serverConfig in serverConfigs)
                    {
                        var mainProduct = catalog.Products.FirstOrDefault(x => string.Equals(x.ProductCode.ToLowerInvariant(), serverConfig.MainProductCode.ToLowerInvariant()));
                        string mainProductName = mainProduct?.ProductName ?? string.Empty;

                        var productPrice = GetProductPrice(catalog, serverConfig.MainProductCode);
                        var productDiscount = CalculateTotalDiscount(mainProduct, catalog, PricingType.FirstPurchase, 1, 1, string.Empty, productPrice);
                        var productFee = CalculateTotalFee(mainProduct, catalog, PricingType.FirstPurchase, 1, 1, string.Empty, productPrice);

                        newCategory.Elements.Add(new CloudDcsCatalogElement()
                        {
                            IsSoldOut = soldOutProductCodes == null ? false : soldOutProductCodes.Any(p => p == serverConfig.MainProductCode),
                            ProductCode = serverConfig.MainProductCode,
                            DisplayName = baseConfiguration.Key == OFFERS_CATEGORY ? serverConfig.DisplayName : mainProductName,
                            Price = productPrice,
                            BaseConfigProducts = baseConfiguration.Key == OFFERS_CATEGORY ? BuildBaseConfigurationProducts(serverConfig, catalog) : null,
                            DiscountedPrice = productPrice - productDiscount,
                            SetupFeePrice = productFee,
                            Features = mainProduct?.ProductFeatures.Select(x => new CloudDcsProductFeature(x)).ToList() ?? new List<CloudDcsProductFeature>()

                        });
                    }

                    result.Add(newCategory);
                }
            }
            else
            {
                //these category are not managed by baseConfigurations:
                var groupedProductsByCat = validproducts.GroupBy(x => x.CategoryCode).ToList();

                foreach (var productCat in groupedProductsByCat) 
                {
                    var newCategory = new CloudDcsCatalogCategory(productCat.Key);

                    foreach(var product in productCat)
                    {
                        var productPrice = GetProductPrice(catalog, product.ProductCode);
                        var productDiscounts = CalculateTotalDiscount(product, catalog, PricingType.FirstPurchase, 1, 1, string.Empty, productPrice);
                        var productFees = CalculateTotalFee(product, catalog, PricingType.FirstPurchase, 1, 1, string.Empty, productPrice);

                        newCategory.Elements.Add(new CloudDcsCatalogElement()
                        {
                            IsSoldOut = soldOutProductCodes == null ? false : soldOutProductCodes.Any(p => p == product.ProductCode),
                            ProductCode = product.ProductCode,
                            DisplayName = productCat.Key == OFFERS_CATEGORY ? product.ProductDisplayName : product.ProductName,
                            Price = productPrice,
                            BaseConfigProducts = null,
                            DiscountedPrice = productPrice - productDiscounts,
                            SetupFeePrice = productFees,
                            Features = product.ProductFeatures.Select(x => new CloudDcsProductFeature(x)).ToList()
                        });

                    }

                    result.Add(newCategory);
                }
            }


            var test = JsonConvert.SerializeObject(result);
            return result;
        }

        public CloudDcsDedicatedServerDetailsInfo GetCloudDcsDedicatedServerDetailsInfo(int serverID, int ownerID, CloudDcsServerStatus cloudDcsServerStatus)
        {
            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            decimal? vatRate;
            try
            {
                vatRate = ConfigurationManager.AppSettings["order.vatrate"].ToDecimal() / 100;
            }
            catch { vatRate = null; }

            var serverInfo = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerInfo(serverID).FirstOrDefault();
            if (serverInfo == null || serverInfo.IDAnagrafica != ownerID || !serverInfo.ServerAttivo.HasValue || (serverInfo.ServerAttivo.HasValue && !serverInfo.ServerAttivo.Value))
            {
                return null;
            }

            var result = new CloudDcsDedicatedServerDetailsInfo
            {
                Attributes = new List<ServerDetailsInfoElement>(),
                LinkID = serverInfo.IDCollegamento,
                Name = serverInfo.NomeServer,
                Label = serverInfo.NomeServer,
                CustomName = serverInfo.NomeServerCustom,
                ServiceTypeID = (int)Business.ReadModel.Enums.ServiceTypes.DedicatedServer,
                IPAddress = serverInfo.IPAddress,
                ActivatedOnUTC = serverInfo.DataAttivazione,
                ExpiringOnUTC = serverInfo.DataScadenza,
                Renewable = serverInfo.Renewable == 1,
                StatusTypeID = serverInfo.Status.Value,
                CloudDcsServerStatus = cloudDcsServerStatus,
                IsAutomaticallyRenewed = false,
                GroupID = serverInfo.IdOfferta,
                OwnerIDAnagrafica = serverInfo.IDAnagrafica,
                DateFirstOrder = serverInfo.DataPrimoOrdine,
                CommercialContractID = serverInfo.CommContractsID,
                ContractCode = serverInfo.ContractCode,
                IsDummyContract = serverInfo.IsDummyContract ?? false,
                IdLogin = serverInfo.IdLogin,
                EnableAutoRenew = serverInfo.EnableAutoRinnovo ?? false,
                AutoRenewFrequencyDuration = serverInfo.FrequenzaAutoRinnovo,
                DeviceID = (serverInfo.EnableAutoRinnovo ?? false) == true ? serverInfo.DeviceID : null,
                DeviceType = (serverInfo.EnableAutoRinnovo ?? false) == true ? serverInfo.DeviceType : null,
                NextRenewDate = serverInfo.NextRenewDate,
                LastOrderPrice = serverInfo.LastOrderPrice,
                LastOrderDuration = serverInfo.DurataUltimoOrdine,
                IsActive1MonthOffer = serverInfo.Offerta1MeseAttiva > 0 ? true : false,
                SwitchIp = serverInfo.SwitchIp,
                SwitchPort = serverInfo.SwitchPort,
                MaxOrderId = serverInfo.MaxIDOrdine,
                DateOffLine = serverInfo.DataOffLine,
                CloudBackupAccountId = serverInfo.CloudBackupAccountId,
                CloudBackupArticleId = serverInfo.CloudBackupArticleId,
                CloudBackupUsername = serverInfo.CloudBackupUsername,
                HasPleskLicense = serverInfo.HasPleskLicense ?? false,
                HasUnEvadedItems = serverInfo.HasUnEvadedItems ?? false,
                IsPleskLicenseActive = serverInfo.IsPleskLicenseActive ?? false,
                HddSoInstallArticleId = serverInfo.HddSoInstallArticleId,
                HddSoInstallArticleDesc = serverInfo.HddSoInstallArticleDesc,
            };

            //set custom pricelist code if linked to the service or try to retrieve the right pricelist of this service
            var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(serverID, ServiceType.DedicatedServer, commReadModelInterface);
            result.PriceListCode = customPriceListInfo?.PriceListCode ?? commReadModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", result.DateFirstOrder.Value)?.PriceListCode;
            

            result.CustomPriceListInfo = customPriceListInfo;


            var serverItems = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerDetails(serverID).Select(item => new ServerDetailsInfoElement
            {
                ArticleId = item.IDArticolo,
                Price = item.Costo,
                FuturePrice = item.CostoFuturo,
                Quantity = item.Quantita,
                SumQuantity = item.SumQuantity ?? 0,
                Duration = item.Durata,
                DescriptionArt = item.DescrizioneArt,
                DescriptionFullArt = item.DescrizioneFullArt,
                ServerExpiration = item.DataScadenza,
                UnitPrice = item.CostoUnitario ?? 0,
                IsUpgrade = item.IsUpgrade == 1,
                IsRenew = item.IsRenew == 1,
                VatRate = vatRate,
                RealArticleId = item.IDArticoloReale,
                ArticleType = item.ArticleType,
                OrderId = item.IdOrdine,
                ProductCategoryId = item.IDCategoria ?? 0,
                ProductSubCategoryId = item.IDSottoCategoria ?? 0,
                UpgradeBlocked = item.BlockUpgrade > 0
            }).ToList();

            FixDedicatedServerEvasion(serverItems);

            if (serverItems.Count == 0)
            {
                return result;
            }

            var mappings = MapServerDetailElements(serverItems).Mappings.Values.ToList();

            var serverArticles = serverItems.ToDictionary(item => item.ArticleId);

            var dedicatedServerArticleMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Server);
            var bandtwidthMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Banda || mapping.ElementType == OrderElementType.DefaultBanda);
            var managedOrWebMatrixArticleMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Managed || mapping.ElementType == OrderElementType.WebMatrix);
            var hardwareArticleMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Class);
            var dedicatedServerArticle = dedicatedServerArticleMapping != null && serverArticles.ContainsKey(dedicatedServerArticleMapping.ArticleID)
                ? serverArticles[dedicatedServerArticleMapping.ArticleID]
                : null;
            var hardwareArticle = hardwareArticleMapping != null && serverArticles.ContainsKey(hardwareArticleMapping.ArticleID)
                ? serverArticles[hardwareArticleMapping.ArticleID]
                : null;
            var serverType = managedOrWebMatrixArticleMapping != null
                ? managedOrWebMatrixArticleMapping.ElementType
                : OrderElementType.Server;

            if (dedicatedServerArticle != null)
            {
                if (serverType == OrderElementType.Server)
                {
                    dedicatedServerArticle.Duration = hardwareArticle != null ? hardwareArticle.Duration : -1;
                    dedicatedServerArticle.ServerExpiration = serverInfo.DataScadenza;
                    dedicatedServerArticle.Price = 0;
                    dedicatedServerArticle.FuturePrice = 0;
                    dedicatedServerArticle.UnitPrice = 0;
                    dedicatedServerArticle.Quantity = 1;
                }
                else
                {
                    serverArticles.Remove(dedicatedServerArticle.ArticleId);
                }
            }

            result.Attributes = serverArticles.Values.ToList();

            AdjustUpgradedProductsPrices(result.Attributes);

            result.MonthlyUnitPrice = CalculateServicePrice(result, MyDatacenterModuleType.Server, 1);

            return result;
        }

        public List<CloudDcsPleskLicenseInfo> GetCloudDcsServerPleskLicensesInfo(int serverId)
        {
            var pleskLicenseCode = dal.ArubaTechnorailContext.USP_PleskLicenses_GetCodAndDescrByIDServer(serverId)
                .Select(license => new PleskLicenseDataPreview {
                    CodiceLicenza = license.CodiceLicenza,
                }).FirstOrDefault()?.CodiceLicenza;

            if (pleskLicenseCode == null) {
                return null;
            }

            return dal.ArubaTechnorailContext.USP_PleskLicenses_GetInfoChildPleskLicense(pleskLicenseCode, null, "it")
                .Select(c => new CloudDcsPleskLicenseInfo() {
                    LicenseCode = c.CodiceLicenza,
                    Description = c.DescrizioneLicenza,
                    ActivationCode = c.CodiceAttivazione,
                    ActivationDate = c.DataInizioLicenza,
                    IsAddon = c.IDLicenzaMadre.HasValue
                }).ToList();
        }

        #region private functions for Catalog

        private decimal CalculateTotalDiscount(BaseCatalogProduct product, Catalog catalog, PricingType pricingType, int quantity, int duration, string discountContext, decimal productPrice)
        {
            //getting discounts
            var discounts = GetProductApplicableDiscounts(product, catalog, pricingType, quantity, duration, discountContext);

            decimal totalDiscount = 0;

            foreach (var discount in discounts)
            {
                decimal unitaryDiscountPrice = 0;

                if (discount.BehaviourType == DiscountBehaviourType.ApplyOnUnitPrice)
                {
                    if (discount.DiscountPrice.HasValue)
                    {
                        if (productPrice >= discount.DiscountPrice.Value)
                        {
                            unitaryDiscountPrice = productPrice - discount.DiscountPrice.Value;
                        }
                        else
                        {
                            unitaryDiscountPrice = 0;
                        }
                    }
                    else if (discount.DiscountRate.HasValue)
                    {
                        unitaryDiscountPrice = productPrice - (productPrice * discount.DiscountRate.Value);
                    }
                }

                var maxDiscountDuration = discount.ApplyDuration.HasValue && discount.ApplyDuration.Value < duration ? discount.ApplyDuration.Value : duration;
                var maxDiscountQuantity = discount.ApplyQuantity.HasValue && discount.ApplyQuantity < quantity ? discount.ApplyQuantity.Value : quantity;

                var discountedPrice = unitaryDiscountPrice * maxDiscountDuration * maxDiscountQuantity;
                var fullPrice = productPrice * maxDiscountDuration * maxDiscountQuantity;

                totalDiscount += fullPrice - discountedPrice;
            }

            return totalDiscount;
        }

        private decimal CalculateTotalFee(BaseCatalogProduct product, Catalog catalog, PricingType pricingType, int quantity, int duration, string discountContext, decimal productPrice)
        {
            var fees = GetProductApplicableFees(product, catalog, pricingType, quantity, duration, discountContext);

            decimal totalFee = 0;

            foreach (var fee in fees)
            {
                decimal unitaryDiscountPrice = 0;

                if (fee.BehaviourType == DiscountBehaviourType.ApplyOnUnitPrice)
                {
                    if (fee.DiscountPrice.HasValue)
                    {
                        if (productPrice >= fee.DiscountPrice.Value)
                        {
                            unitaryDiscountPrice = productPrice - fee.DiscountPrice.Value;
                        }
                        else
                        {
                            unitaryDiscountPrice = 0;
                        }
                    }
                    else if (fee.DiscountRate.HasValue)
                    {
                        unitaryDiscountPrice = productPrice - (productPrice * fee.DiscountRate.Value);
                    }
                }

                var maxDiscountDuration = fee.ApplyDuration.HasValue && fee.ApplyDuration.Value < duration ? fee.ApplyDuration.Value : duration;
                var maxDiscountQuantity = fee.ApplyQuantity.HasValue && fee.ApplyQuantity < quantity ? fee.ApplyQuantity.Value : quantity;

                var feedPrice = unitaryDiscountPrice * maxDiscountDuration * maxDiscountQuantity;
                var fullPrice = productPrice * maxDiscountDuration * maxDiscountQuantity;

                totalFee += (fullPrice - feedPrice);
            }

            return Math.Abs(totalFee);
        }

        private List<Discount> GetProductApplicableDiscounts(BaseCatalogProduct product, Catalog catalog, PricingType pricingType, int quantity, int duration, string discountContext)
        {
            var discounts = catalog.ActiveDiscounts;
            var filteredDiscounts = new List<Discount>();

            foreach (var discount in discounts)
            {
                var canApplyDiscount = ((!discount.PricingTypeID.HasValue || discount.PricingTypeID.Value == (int)pricingType) &&
                                        (string.IsNullOrWhiteSpace(discount.ProductCode) || discount.ProductCode == product.ProductCode) &&
                                        (string.IsNullOrWhiteSpace(discount.CategoryCode) || discount.CategoryCode == product.CategoryCode) &&
                                        (!discount.FromDuration.HasValue || discount.FromDuration.Value <= duration) &&
                                        (!discount.ToDuration.HasValue || discount.ToDuration.Value >= duration) &&
                                        (!discount.FromQuantity.HasValue || discount.FromQuantity.Value <= quantity) &&
                                        (!discount.ToQuantity.HasValue || discount.ToQuantity.Value >= quantity) &&
                                        (string.IsNullOrWhiteSpace(discount.Context) || discount.Context == discountContext) &&
                                        (!discount.DiscountPrice.HasValue || discount.DiscountPrice > 0) &&
                                        (!discount.DiscountRate.HasValue || discount.DiscountRate > 0)
                                        );


                if (canApplyDiscount)
                {
                    filteredDiscounts.Add(discount);
                }
            }

            return filteredDiscounts;
        }

        public static List<Discount> GetProductApplicableFees(BaseCatalogProduct product, Catalog catalog, PricingType pricingType, int quantity, int duration, string feeContext)
        {
            var fees = catalog.ActiveDiscounts;
            var filteredFees = new List<Discount>();

            foreach (var fee in fees)
            {
                var canApplyDiscount = ((!fee.PricingTypeID.HasValue || fee.PricingTypeID.Value == (int)pricingType) &&
                                        (string.IsNullOrWhiteSpace(fee.ProductCode) || fee.ProductCode == product.ProductCode) &&
                                        (string.IsNullOrWhiteSpace(fee.CategoryCode) || fee.CategoryCode == product.CategoryCode) &&
                                        (!fee.FromDuration.HasValue || fee.FromDuration.Value <= duration) &&
                                        (!fee.ToDuration.HasValue || fee.ToDuration.Value >= duration) &&
                                        (!fee.FromQuantity.HasValue || fee.FromQuantity.Value <= quantity) &&
                                        (!fee.ToQuantity.HasValue || fee.ToQuantity.Value >= quantity) &&
                                        (string.IsNullOrWhiteSpace(fee.Context) || fee.Context == feeContext) &&
                                        ( //in tab comm_discounts deve essere obbligatoriamente valorizzato uno dei 2 importi fisso e percentuale
                                          (!fee.DiscountRate.HasValue && fee.DiscountPrice < 0) || (!fee.DiscountPrice.HasValue && fee.DiscountRate < 0)
                                        )
                                        );


                if (canApplyDiscount)
                {
                    filteredFees.Add(fee);
                }
            }

            return filteredFees;
        }


        private decimal GetProductPrice(Catalog catalog, string serverProductCode)
        {
            BaseConfiguration baseConfigProducts = catalog.BaseConfigurations.FirstOrDefault(bc => bc.MainProductCode == serverProductCode);
            BaseCatalogProduct product = catalog.Products.FirstOrDefault(p => p.ProductCode == serverProductCode);

            List<decimal> recalculatedPrices = new List<decimal>();
            decimal result = 0;

            if (baseConfigProducts != null)
            {
                List<BaseCatalogProduct> basketContent = new List<BaseCatalogProduct>() { product };
                basketContent.AddRange(catalog.Products.Where(cp => baseConfigProducts.Products.Select(bc => bc.ProductCode).Contains(cp.ProductCode)).ToList());

                foreach (var prod in basketContent)
                {
                    decimal purchasePrice = 0;

                    //mi serve il prezzo del primo acquisto:
                    Business.ReadModel.ProductPricing firstPurchasePrice = prod.ProductPricings.FirstOrDefault(x => x.PricingTypeID == (int)PricingType.FirstPurchase);

                    if (firstPurchasePrice != null && firstPurchasePrice.Price > 0)
                    {
                        purchasePrice = firstPurchasePrice.Price;

                        var baseConfigProd = baseConfigProducts.Products.FirstOrDefault(p => p.ProductCode == prod.ProductCode);

                        if (baseConfigProd != null)
                        {
                            purchasePrice = purchasePrice * baseConfigProd.Quantity;
                        }
                    }

                    result += purchasePrice;
                }
            }
            else
            {
                var pricing = product.ProductPricings.FirstOrDefault(p => p.PricingTypeID == (int)PricingType.FirstPurchase);
                if (pricing != null)
                {
                    result = pricing.Price;
                }
            }

            return result;
        }

        private List<CloudDcsBaseConfigProduct> BuildBaseConfigurationProducts(BaseConfiguration baseConfig, Catalog catalog)
        {
            List<CloudDcsBaseConfigProduct> products = new List<CloudDcsBaseConfigProduct>();

            foreach (var prod in baseConfig.Products)
            {
                BaseCatalogProduct catalogProd = null;

                if (!string.IsNullOrEmpty(prod.ProductCode))
                {
                    catalogProd = catalog.Products.FirstOrDefault(x => string.Equals(x.ProductCode.ToLowerInvariant(), prod.ProductCode.ToLowerInvariant()));
                }

                if (catalogProd != null)
                {
                    products.Add(new CloudDcsBaseConfigProduct()
                    {
                        ProductCode = catalogProd.ProductCode,
                        Quantity = prod.Quantity,
                        ProductName = catalogProd.ProductName,
                    });
                }
            }

            return products;
        }

        #endregion

        #region private methods of general utilities for servers


        private string GetBaseConfigServerAddonName(string addonName, string addonCategory, IEnumerable<MyDatacenterBaseConfiguration> baseConfigurationProducts)
        {
            if (string.IsNullOrWhiteSpace(addonName))
            {
                var prod = baseConfigurationProducts.FirstOrDefault(bcp => bcp.ServerAddonProductCategoryCode == addonCategory);
                if (prod != null)
                {
                    addonName = prod.ServerAddonName;
                }
            }

            return addonName;
        }

        #endregion private methods of general utilities for servers

        #endregion SERVERS

        #region FIREWALLS

        public CloudDcsPaginatedList<CloudDcsFirewall> GetCloudDcsFirewalls(string firewallName, string sortBy, string sortMode, int? pageSize, int? offset)
        {

            if (pageSize <= 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_FIREWALL_INVALID_PARAMETERS.AddPar(nameof(pageSize), pageSize));
            }

            if (offset < 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_FIREWALL_INVALID_PARAMETERS.AddPar(nameof(offset), offset));
            }

            var retFirewalls = new List<CloudDcsFirewall>();

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var firewalls = dal.ArubaTechnorailContext.USP_CloudDcs_GetPaginatedFirewallsList(idLogin, cloudUsername, firewallName, sortBy?.ToUpper(), sortMode?.ToUpper(), pageSize, offset).ToList();

            if (firewalls[0].Idx != null) //if idx is null then usp has returned no results
            {
                foreach (var fw in firewalls)
                {
                    //List<string> IncludedInFoldersList = new List<string>();

                    //IncludedInFolders
                    //if (fw.IncludedInFolders != null)
                    //{
                    //    IncludedInFoldersList = fw.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
                    //}

                    retFirewalls.Add(
                                    new CloudDcsFirewall
                                    {
                                        Id = fw.Id.Value,
                                        Name = fw.Name,
                                        Status = fw.Status.ToEnum<CloudDcsFirewallStatus>().Value,
                                        Model = fw.Model,
                                        ConfigurationMode = fw.ConfigurationMode?.ToEnum<CloudDcsFirewallConfigurationMode>().Value ?? null,
                                        ServerFarmCode = fw.ServerFarmCode,
                                        //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                                        ExpirationDate = fw.ExpirationDate,
                                        ActivationDate = fw.ActivationDate,
                                    });
                }
            }

            return new CloudDcsPaginatedList<CloudDcsFirewall>()
            {
                Items = retFirewalls,
                Offset = offset ?? 0,
                TotalItems = firewalls?.FirstOrDefault()?.TotalRows ?? 0
            };
        }

        public CloudDcsFirewallDetails GetCloudDcsFirewallDetails(int firewallId)
        {
            CloudDcsFirewallDetails result = null;

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var cloudDcsFirewallDet = dal.ArubaTechnorailContext.USP_CloudDcs_GetFirewallDetails(idLogin, cloudUsername, firewallId).FirstOrDefault();

            if (cloudDcsFirewallDet == null)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SWITCH_NOTFOUND.AddPar(firewallId));
            }

            var IncludedInFoldersList = new List<string>();

            //IncludedInFolders
            //if (cloudDcsFirewallDet.IncludedInFolders != null)
            //{
            //    IncludedInFoldersList = cloudDcsFirewallDet.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
            //}

            //renewable status evaluation
            var autorenewAllowed = true;
            var renewAllowed = cloudDcsFirewallDet.HasUnEvadedItems.Value == false;

            //if service is bound to a custom pricelist and its configuration is not expired then evaluate custom pricelist rules about renewability and upgradability for that service
            var commReadModel = new COMM_ReadModelInterface(UserContext);
            var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(firewallId, ServiceType.ServerDedicatiFirewall, commReadModel);
            if (customPriceListInfo != null && !customPriceListInfo.IsConfigurationExpired)
            {
                autorenewAllowed = !customPriceListInfo.ConfigurationDisableAutoRenew;

                //check RENEWAL policy 
                renewAllowed = renewAllowed && (customPriceListInfo.ConfigurationValidityRenewEndUtc.HasValue ? customPriceListInfo.ConfigurationValidityRenewEndUtc.Value.Date > DateTime.UtcNow.Date : true);

                //check MAX-EXPIRY-DATE policy (in order to allow the service renew you need to check against the configured MAX-EXPIRY-DATE the service expiration date incremented by 1 month)
                renewAllowed = renewAllowed && (customPriceListInfo.ConfigurationMaxExpireUtc.HasValue ? customPriceListInfo.ConfigurationMaxExpireUtc.Value.ConvertToItalianDate().Date >= cloudDcsFirewallDet.ExpirationDate.Value.Date.AddMonths(1) : true);
            }

            CloudDcsAutoRenewInfo autoRenewInfo = null;
            if (autorenewAllowed && cloudDcsFirewallDet.AutoRenewEnabled.HasValue && cloudDcsFirewallDet.AutoRenewEnabled.Value)
            {
                autoRenewInfo = new CloudDcsAutoRenewInfo {
                    DeviceId = cloudDcsFirewallDet.AutoRenewDeviceId.Value,
                    DeviceType = (DeviceType) cloudDcsFirewallDet.AutoRenewDeviceType.Value,
                    RenewMonths = cloudDcsFirewallDet.AutoRenewMonths.Value,
                };
            }

            result = new CloudDcsFirewallDetails
            {
                Id = cloudDcsFirewallDet.Id,
                Name = cloudDcsFirewallDet.Name,
                CustomName = cloudDcsFirewallDet.CustomName,
                Status = cloudDcsFirewallDet.Status.ToEnum<CloudDcsFirewallStatus>().Value,
                Model = cloudDcsFirewallDet.Model,
                ConfigurationMode = cloudDcsFirewallDet.ConfigurationMode?.ToEnum<CloudDcsFirewallConfigurationMode>().Value ?? null,
                IpAddress = cloudDcsFirewallDet.IPAddress,
                ServerFarmCode = cloudDcsFirewallDet.ServerFarmCode,
                //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                ExpirationDate = cloudDcsFirewallDet.ExpirationDate,
                ActivationDate = cloudDcsFirewallDet.ActivationDate,
                AutoRenewEnabled = cloudDcsFirewallDet.AutoRenewEnabled ?? false,
                AutoRenewAllowed = autorenewAllowed,
                MonthlyUnitPrice = Math.Round((cloudDcsFirewallDet.MonthlyUnitPrice ?? 0.00M), 2),
                RenewAllowed = renewAllowed,
                AutoRenewInfo = autoRenewInfo,
                BundleCode = cloudDcsFirewallDet.BundleCode,
                BundleProjectName = cloudDcsFirewallDet.BundleProjectName
            };

            return result;
        }

        public CloudDcsPaginatedList<CloudDcsFirewallVlanId> GetCloudDcsFirewallVlanIds(Business.DTO.CloudDcsFirewallVlanIdRequest request)
        {

            if (request.PageSize <= 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_FIREWALL_INVALID_PARAMETERS.AddPar(nameof(request.PageSize), request.PageSize));
            }

            if (request.Offset < 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_FIREWALL_INVALID_PARAMETERS.AddPar(nameof(request.Offset), request.Offset));
            }

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var retVlanIds = new List<CloudDcsFirewallVlanId>();

            var vlanids = dal.ArubaTechnorailContext.USP_CloudDcs_GetPaginatedFirewallVlanIdList(request.FirewallId, idLogin, cloudUsername, request.SearchString, request.SortBy, request.SortMode, request.PageSize, request.Offset).ToList();

            foreach( var vlanid in vlanids )
            {
                retVlanIds.Add(new CloudDcsFirewallVlanId()
                {
                    Vlanid = vlanid.Vlanid
                });
            }

            return new CloudDcsPaginatedList<CloudDcsFirewallVlanId>()
            {
                Items = retVlanIds,
                Offset = request.Offset ?? 0,
                TotalItems = vlanids?.FirstOrDefault()?.TotalRows ?? 0
            };
        }

        public CloudDcsPaginatedList<CloudDcsFirewallVlanId> GetCloudDcsFirewallVlanIdsNoPag(Business.DTO.CloudDcsFirewallVlanIdRequest request)
        {
            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            string sql = @"SELECT 
			                    V.VLANID as Vlanid
		                   FROM ServerDedicatiFirewall_VLANID V
		                   INNER JOIN ServerDedicatiFirewall FW 
                                ON FW.IdServerDedicatiFirewall = V.IdServerDedicatiFirewall
		                   WHERE V.IdServerDedicatiFirewall = @FirewallId 
			                    AND FW.IdLogin = @IdArubaLogin 
			                    AND FW.CloudDcsUsername = @CloudUsername
                           ORDER BY V.VLANID ASC";

            #region parameters

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@FirewallId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)request.FirewallId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@IdArubaLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)idLogin ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@CloudUsername",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(cloudUsername) ? (object)cloudUsername : DBNull.Value 
                }
            };

            #endregion parameters

            var vlanids = dal.ArubaTechnorailContext.Database.SqlQuery<FirewallVlanId_QueryResult>(sql, parameters.ToArray())
                .Select(v => new CloudDcsFirewallVlanId()
                {
                    Vlanid = v.Vlanid,
                })
                .ToList();

            return new CloudDcsPaginatedList<CloudDcsFirewallVlanId>()
            {
                Items = vlanids,
                Offset = request.Offset ?? 0,
                TotalItems = vlanids?.Count ?? 0
            };
        }

        #endregion FIREWALLS

        #region SWITCHES

        public CloudDcsPaginatedList<CloudDcsSwitch> GetCloudDcsSwitches(string switchName, string sortBy, string sortMode, int? pageSize, int? offset)
        {

            if (pageSize <= 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SWITCH_INVALID_PARAMETERS.AddPar(nameof(pageSize), pageSize));
            }

            if (offset < 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SWITCH_INVALID_PARAMETERS.AddPar(nameof(offset), offset));
            }

            var retServers = new List<CloudDcsSwitch>();

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var switches = dal.ArubaTechnorailContext.USP_CloudDcs_GetPaginatedSwitchesList(idLogin, cloudUsername, switchName, sortBy?.ToUpper(), sortMode?.ToUpper(), pageSize, offset).ToList();

            if (switches[0].Idx != null) //if idx is null then usp has returned no results
            {
                foreach (var sw in switches)
                {
                    //List<string> IncludedInFoldersList = new List<string>();

                    ////IncludedInFolders
                    //if (sw.IncludedInFolders != null)
                    //{
                    //    IncludedInFoldersList = sw.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
                    //}


                    retServers.Add(
                                    new CloudDcsSwitch
                                    {
                                        Id = sw.Id.Value,
                                        Name = sw.Name,
                                        Status = sw.Status.ToEnum<CloudDcsSwitchStatus>().Value,
                                        Model = sw.Model,
                                        ServerFarmCode = sw.ServerFarmCode,
                                        //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                                        ExpirationDate = sw.ExpirationDate,
                                        ActivationDate = sw.ActivationDate,
                                    });
                }
            }

            return new CloudDcsPaginatedList<CloudDcsSwitch>()
            {
                Items = retServers,
                Offset = offset ?? 0,
                TotalItems = switches?.FirstOrDefault()?.TotalRows ?? 0
            };
        }

        public CloudDcsSwitchDetails GetCloudDcsSwitchDetails(int switchId)
        {

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var cloudDcsSwitchDet = dal.ArubaTechnorailContext.USP_CloudDcs_GetSwitchDetails(idLogin, cloudUsername, switchId).FirstOrDefault();

            if (cloudDcsSwitchDet == null)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SWITCH_NOTFOUND.AddPar(switchId));
            }

            var IncludedInFoldersList = new List<string>();

            //IncludedInFolders
            if (cloudDcsSwitchDet.IncludedInFolders != null)
            {
                IncludedInFoldersList = cloudDcsSwitchDet.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
            }

            //renewable status evaluation
            var autorenewAllowed = true;
            var renewAllowed = cloudDcsSwitchDet.HasUnEvadedItems.Value == false;

            //if service is bound to a custom pricelist and its configuration is not expired then evaluate custom pricelist rules about renewability and upgradability for that service
            var commReadModel = new COMM_ReadModelInterface(UserContext);
            var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(switchId, ServiceType.ServerDedicatiSwitch, commReadModel);
            if (customPriceListInfo != null && !customPriceListInfo.IsConfigurationExpired)
            {
                autorenewAllowed = !customPriceListInfo.ConfigurationDisableAutoRenew;

                //check RENEWAL policy 
                renewAllowed = renewAllowed && (customPriceListInfo.ConfigurationValidityRenewEndUtc.HasValue ? customPriceListInfo.ConfigurationValidityRenewEndUtc.Value.Date > DateTime.UtcNow.Date : true);

                //check MAX-EXPIRY-DATE policy (in order to allow the service renew you need to check against the configured MAX-EXPIRY-DATE the service expiration date incremented by 1 month)
                renewAllowed = renewAllowed && (customPriceListInfo.ConfigurationMaxExpireUtc.HasValue ? customPriceListInfo.ConfigurationMaxExpireUtc.Value.ConvertToItalianDate().Date >= cloudDcsSwitchDet.ExpirationDate.Value.Date.AddMonths(1) : true);

            }


            CloudDcsAutoRenewInfo autoRenewInfo = null;
            if (autorenewAllowed && cloudDcsSwitchDet.AutoRenewEnabled.HasValue && cloudDcsSwitchDet.AutoRenewEnabled.Value)
            {
                autoRenewInfo = new CloudDcsAutoRenewInfo {
                    DeviceId = cloudDcsSwitchDet.AutoRenewDeviceId.Value,
                    DeviceType = (DeviceType) cloudDcsSwitchDet.AutoRenewDeviceType.Value,
                    RenewMonths = cloudDcsSwitchDet.AutoRenewMonths.Value
                };
            }

            return new CloudDcsSwitchDetails
            {
                Id = cloudDcsSwitchDet.Id,
                Name = cloudDcsSwitchDet.Name,
                CustomName = cloudDcsSwitchDet.CustomName,
                Status = cloudDcsSwitchDet.Status.ToEnum<CloudDcsSwitchStatus>().Value,
                Model = cloudDcsSwitchDet.Model,
                ServerFarmCode = cloudDcsSwitchDet.ServerFarmCode,
                //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                ExpirationDate = cloudDcsSwitchDet.ExpirationDate,
                ActivationDate = cloudDcsSwitchDet.ActivationDate,
                AutoRenewEnabled = cloudDcsSwitchDet.AutoRenewEnabled ?? false,
                AutoRenewAllowed = autorenewAllowed,
                MonthlyUnitPrice = Math.Round((cloudDcsSwitchDet.MonthlyUnitPrice ?? 0.00M), 2),
                RenewAllowed = renewAllowed,
                AutoRenewInfo = autoRenewInfo
            };
        }

        #endregion SWITCHES

        #region SMART STORAGES

        public CloudDcsPaginatedList<CloudDcsSmartStorage> GetCloudDcsSmartStorages(string smartStorageName, string sortBy, string sortMode, int? pageSize, int? offset)
        {

            if (pageSize <= 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_INVALID_PARAMETERS.AddPar(nameof(pageSize), pageSize));
            }

            if (offset < 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_INVALID_PARAMETERS.AddPar(nameof(offset), offset));
            }

            var retServers = new List<CloudDcsSmartStorage>();

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var smartStorages = dal.ArubaTechnorailContext.USP_CloudDcs_GetPaginatedSmartStoragesList(idLogin, cloudUsername, smartStorageName, sortBy?.ToUpper(), sortMode?.ToUpper(), pageSize, offset).ToList();

            if (smartStorages[0].Idx != null) //if idx is null then usp has returned no results
            {
                foreach (var ss in smartStorages)
                {
                    List<string> IncludedInFoldersList = new List<string>();

                    ////IncludedInFolders
                    //if (ss.IncludedInFolders != null)
                    //{
                    //    IncludedInFoldersList = ss.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
                    //}


                    retServers.Add(
                                    new CloudDcsSmartStorage
                                    {
                                        Id = ss.Id.Value,
                                        Name = ss.Name,
                                        Model = ss.Model,
                                        Status= ss.Status.ToEnum<CloudDcsSmartStorageStatus>().Value,
                                        //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                                        ExpirationDate = ss.ExpirationDate,
                                        ActivationDate = ss.ActivationDate,
                                    });
                }
            }

            return new CloudDcsPaginatedList<CloudDcsSmartStorage>()
            {
                Items = retServers,
                Offset = offset ?? 0,
                TotalItems = smartStorages?.FirstOrDefault()?.TotalRows ?? 0
            };
        }

        public CloudDcsSmartStorageDetails GetCloudDcsSmartStorageDetails(int smartStorageId)
        {
            CloudDcsSmartStorageDetails result = null;

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;
            string smartStorageDomain = ConfigurationManager.AppSettings["CloudDcs_SmartStorageDomain"];


            var cloudDcsSmartStorageDet = dal.ArubaTechnorailContext.USP_CloudDcs_GetSmartStorageDetails(idLogin, cloudUsername, smartStorageId).FirstOrDefault();

            if (cloudDcsSmartStorageDet == null)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_NOTFOUND.AddPar(smartStorageId));
            }

            var IncludedInFoldersList = new List<string>();

            //IncludedInFolders
            if (cloudDcsSmartStorageDet.IncludedInFolders != null)
            {
                IncludedInFoldersList = cloudDcsSmartStorageDet.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
            }

            //renewable status evaluation
            var autorenewAllowed = true;
            bool renewAllowed = cloudDcsSmartStorageDet.HasUnEvadedItems.Value == false;
            bool upgradeAllowed = renewAllowed;
            CloudDcsSmartStorageStatus smartStorageStatus = cloudDcsSmartStorageDet.Status.ToEnum<CloudDcsSmartStorageStatus>().Value;

            //if service is bound to a custom pricelist and its configuration is not expired then evaluate custom pricelist rules about renewability and upgradability for that service
            var commReadModel = new COMM_ReadModelInterface(UserContext);
            var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(smartStorageId, ServiceType.ServerDedicatiBoxStorage, commReadModel);
            if (customPriceListInfo != null && !customPriceListInfo.IsConfigurationExpired)
            {
                autorenewAllowed = !customPriceListInfo.ConfigurationDisableAutoRenew;

                //check RENEWAL policy 
                renewAllowed = renewAllowed && (customPriceListInfo.ConfigurationValidityRenewEndUtc.HasValue ? customPriceListInfo.ConfigurationValidityRenewEndUtc.Value.Date > DateTime.UtcNow.Date : true);

                //check UPGRADE policy 
                upgradeAllowed = upgradeAllowed && (customPriceListInfo.ConfigurationValidityUpgradeEndUtc.HasValue ? customPriceListInfo.ConfigurationValidityUpgradeEndUtc.Value.Date > DateTime.UtcNow.Date : true);

                //check MAX-EXPIRY-DATE policy (in order to allow the service renew you need to check against the configured MAX-EXPIRY-DATE the service expiration date incremented by 1 month)
                renewAllowed = renewAllowed && (customPriceListInfo.ConfigurationMaxExpireUtc.HasValue ? customPriceListInfo.ConfigurationMaxExpireUtc.Value.ConvertToItalianDate().Date >= cloudDcsSmartStorageDet.ExpirationDate.Value.Date.AddMonths(1) : true);
            }

            CloudDcsAutoRenewInfo autoRenewInfo = null;
            if (autorenewAllowed && cloudDcsSmartStorageDet.AutoRenewEnabled.HasValue && cloudDcsSmartStorageDet.AutoRenewEnabled.Value)
            {
                autoRenewInfo = new CloudDcsAutoRenewInfo
                {
                    DeviceId = cloudDcsSmartStorageDet.AutoRenewDeviceId.Value,
                    DeviceType = (DeviceType)cloudDcsSmartStorageDet.AutoRenewDeviceType.Value,
                    RenewMonths = cloudDcsSmartStorageDet.AutoRenewMonths.Value
                };
            }

            //try to contact orchestrator API
            DedicatedServerBoxStorageInfo smartStorageInfo;
            try
            {
                var bsManager = InitBoxStorageManager(cloudDcsSmartStorageDet.Name);
                smartStorageInfo = bsManager.GetBoxStorageInfo().Result;

                //if status is suspended, it's like is "staccato":
                if (smartStorageInfo.Status == DedicatedServerBoxStorageStatus.Suspend)
                {
                    smartStorageStatus = CloudDcsSmartStorageStatus.Suspended;
                }

                //Control of machine status: if not active, upgrade is not available
                if (smartStorageInfo.Status != DedicatedServerBoxStorageStatus.Active)
                {
                    upgradeAllowed = false;
                }
                else
                {
                    //if the remaining days until service expiration is lower then the configured threshold, the upgrade is not allowed
                    var upgradeThreshold = TECHNO_SERV_ReadModelInterface.CLOUDDCS_SERVICES_UPGRADETHRESHOLD;
                    var dayToExpiring = (int)cloudDcsSmartStorageDet.ExpirationDate?.Subtract(DateTime.UtcNow).TotalDays;
                    if (dayToExpiring <= upgradeThreshold)
                    {
                        upgradeAllowed = false;
                    }
                }
            }
            catch
            {
                //returning default value
                smartStorageInfo = new DedicatedServerBoxStorageInfo();
            }


            result = new CloudDcsSmartStorageDetails
            {
                Id = cloudDcsSmartStorageDet.Id,
                Name = cloudDcsSmartStorageDet.Name,
                CustomName = cloudDcsSmartStorageDet.CustomName,
                Model = cloudDcsSmartStorageDet.Model,
                //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                ExpirationDate = cloudDcsSmartStorageDet.ExpirationDate,
                ActivationDate = cloudDcsSmartStorageDet.ActivationDate,
                AutoRenewEnabled = cloudDcsSmartStorageDet.AutoRenewEnabled ?? false,
                AutoRenewAllowed = autorenewAllowed,
                MonthlyUnitPrice = Math.Round((cloudDcsSmartStorageDet.MonthlyUnitPrice ?? 0.00M), 2),
                RenewAllowed = renewAllowed,
                UpgradeAllowed = upgradeAllowed,
                AutoRenewInfo = autoRenewInfo,
                Package = cloudDcsSmartStorageDet.MaxGBStorageSpace.ToString(),
                FirstSetupDone = cloudDcsSmartStorageDet.FirstSetupDone,
                HasReplica = cloudDcsSmartStorageDet.HasReplica.HasValue ? cloudDcsSmartStorageDet.HasReplica.Value : false,
                IPAddress = cloudDcsSmartStorageDet.IPAddress,
                MaskSuffix = cloudDcsSmartStorageDet.MaskSuffix,
                MaxSmartFolders = cloudDcsSmartStorageDet.MaxSmartFolders.HasValue ? cloudDcsSmartStorageDet.MaxSmartFolders.Value : 0,
                MaxSnapshots = cloudDcsSmartStorageDet.MaxSnapshots.HasValue ? cloudDcsSmartStorageDet.MaxSnapshots.Value : 0,
                Status = smartStorageStatus,
                Username = cloudDcsSmartStorageDet.Name,
                ServerAddress = $"{cloudDcsSmartStorageDet.Name}.{smartStorageDomain}",
                SambaAddress = $"\\\\{cloudDcsSmartStorageDet.Name}.{smartStorageDomain}\\{cloudDcsSmartStorageDet.Name}",
                SmartStorageInfo = smartStorageInfo
            };

            return result;
        }

        public CloudDcsSmartStorageSmartFoldersInfo GetCloudDcsSmartStorageSmartFolders(int smartStorageId)
        {
            CloudDcsSmartStorageSmartFoldersInfo result = new CloudDcsSmartStorageSmartFoldersInfo();

            var boxStorageName = GetBoxStorageNameFromID(smartStorageId);
            var maxSmartFolders = GetBoxStorageMaxDatasetsFromID(smartStorageId);

            try
            {
                var bsManager = InitBoxStorageManager(boxStorageName);
                var bsResult = bsManager.GetBoxStorageDatasetsInfo(maxSmartFolders).Result;
                result = new CloudDcsSmartStorageSmartFoldersInfo(bsResult);
            }
            catch(Exception ex)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_COMMUNICATION.AddPar(smartStorageId), ex);
            }

            return result;
        }

        public CloudDcsSmartStorageSnapshotsInfo GetCloudDcsSmartStorageSnapshots(int smartStorageId)
        {
            CloudDcsSmartStorageSnapshotsInfo result = null;

            var boxStorageName = GetBoxStorageNameFromID(smartStorageId);
            var maxSnapshots = GetBoxStorageMaxSnapshotsFromID(smartStorageId);

            try
            {

                var bsManager = InitBoxStorageManager(boxStorageName);
                var bsResult = bsManager.GetBoxStorageSnapshotsInfo(maxSnapshots).Result;

                result = new CloudDcsSmartStorageSnapshotsInfo(bsResult);
            }
            catch (Exception ex)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_COMMUNICATION.AddPar(smartStorageId), ex);
            }

            return result;
        }

        public CloudDcsSmartStorageStats GetCloudDcsSmartStorageStatistics(int smartStorageId)
        {
            CloudDcsSmartStorageStats result = null;

            var boxStorageName = GetBoxStorageNameFromID(smartStorageId);

            try
            {

                var bsManager = InitBoxStorageManager(boxStorageName);
                var bsResult = bsManager.GetBoxStorageStats().Result;
                result = new CloudDcsSmartStorageStats(bsResult);
            }
            catch (Exception ex)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_COMMUNICATION.AddPar(smartStorageId), ex);
            }

            return result;
        }

        public List<DedicatedServerBoxStorageService> GetCloudDcsSmartStorageServicesStatus(int smartStorageId)
        {
            List<DedicatedServerBoxStorageService> result = null;

            var boxStorageName = GetBoxStorageNameFromID(smartStorageId);

            try
            {

                var bsManager = InitBoxStorageManager(boxStorageName);
                result = bsManager.GetBoxStorageServicesConfiguration().Result;
            }
            catch (Exception ex)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SMARTSTORAGE_COMMUNICATION.AddPar(smartStorageId), ex);
            }

            return result;
        }

        #endregion SMART STORAGES

        #region SWAAS

        public CloudDcsPaginatedList<CloudDcsSWAAS> GetCloudDcsSWAAS(string switchName, string sortBy, string sortMode, int? pageSize, int? offset)
        {

            if (pageSize <= 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_INVALID_PARAMETERS.AddPar(nameof(pageSize), pageSize));
            }

            if (offset < 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SWAAS_INVALID_PARAMETERS.AddPar(nameof(offset), offset));
            }

            var retServers = new List<CloudDcsSWAAS>();

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var swaas = dal.ArubaTechnorailContext.USP_CloudDcs_GetPaginatedSWAASList(idLogin, cloudUsername, switchName, sortBy?.ToUpper(), sortMode?.ToUpper(), pageSize, offset).ToList();

            if (swaas[0].Idx != null) //if idx is null then usp has returned no results
            {
                foreach (var sw in swaas)
                {
                    //List<string> IncludedInFoldersList = new List<string>();

                    ////IncludedInFolders
                    //if (sw.IncludedInFolders != null)
                    //{
                    //    IncludedInFoldersList = sw.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
                    //}


                    retServers.Add(
                                    new CloudDcsSWAAS
                                    {
                                        Id = sw.Id.Value,
                                        Name = sw.Name,
                                        Status = sw.Status.ToEnum<CloudDcsSwitchStatus>().Value,
                                        Model = sw.Model,
                                        ServerFarmCode = sw.ServerFarmCode,
                                        //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                                        ExpirationDate = sw.ExpirationDate,
                                        ActivationDate = sw.ActivationDate,
                                    });
                }
            }

            return new CloudDcsPaginatedList<CloudDcsSWAAS>()
            {
                Items = retServers,
                Offset = offset ?? 0,
                TotalItems = swaas?.FirstOrDefault()?.TotalRows ?? 0
            };
        }


        public CloudDcsSWAASDetails GetCloudDcsSWAASDetails(int swaasId)
        {
            var result = new CloudDcsSWAASDetails();

            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            var cloudDcsSwitchDet = dal.ArubaTechnorailContext.USP_CloudDcs_GetSwaasDetails(idLogin, cloudUsername, swaasId).FirstOrDefault();

            if (cloudDcsSwitchDet == null)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SWITCH_NOTFOUND.AddPar(swaasId));
            }

            //var IncludedInFoldersList = new List<string>();

            //IncludedInFolders
            //if (cloudDcsSwitchDet.IncludedInFolders != null)
            //{
            //    IncludedInFoldersList = cloudDcsSwitchDet.IncludedInFolders.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
            //}

            //renewable status evaluation
            var autorenewAllowed = true;
            var renewAllowed = cloudDcsSwitchDet.HasUnEvadedItems.Value == false;
            bool upgradeAllowed = renewAllowed;
            bool renewUpgradeAllowed = renewAllowed;

            if(cloudDcsSwitchDet.Status.ToLower() != "active")
            {
                upgradeAllowed = false;
                renewUpgradeAllowed = false;
            }
            else
            {
                //if the remaining days until service expiration is lower then the configured threshold, the upgrade is not allowed
                var upgradeThreshold = TECHNO_SERV_ReadModelInterface.CLOUDDCS_SERVICES_UPGRADETHRESHOLD;
                var dayToExpiring = (int)cloudDcsSwitchDet.ExpirationDate?.Subtract(DateTime.UtcNow).TotalDays;
                if (dayToExpiring <= upgradeThreshold)
                {
                    upgradeAllowed = false;
                    renewUpgradeAllowed = false;
                }
            }

            //if service is bound to a custom pricelist and its configuration is not expired then evaluate custom pricelist rules about renewability and upgradability for that service
            var commReadModel = new COMM_ReadModelInterface(UserContext);
            var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(swaasId, ServiceType.ServerDedicatiSwitch, commReadModel);
            if (customPriceListInfo != null && !customPriceListInfo.IsConfigurationExpired)
            {
                autorenewAllowed = !customPriceListInfo.ConfigurationDisableAutoRenew;

                //check RENEWAL policy 
                renewAllowed = renewAllowed && (customPriceListInfo.ConfigurationValidityRenewEndUtc.HasValue ? customPriceListInfo.ConfigurationValidityRenewEndUtc.Value.Date > DateTime.UtcNow.Date : true);

                //check UPGRADE policy 
                upgradeAllowed = renewUpgradeAllowed = upgradeAllowed && renewUpgradeAllowed && (customPriceListInfo.ConfigurationValidityUpgradeEndUtc.HasValue ? customPriceListInfo.ConfigurationValidityUpgradeEndUtc.Value.Date > DateTime.UtcNow.Date : true);

                //check MAX-EXPIRY-DATE policy //check MAX-EXPIRY-DATE policy (in order to allow the service renew you need to check against the configured MAX-EXPIRY-DATE the service expiration date incremented by 1 month)
                renewAllowed = renewAllowed && (customPriceListInfo.ConfigurationMaxExpireUtc.HasValue ? customPriceListInfo.ConfigurationMaxExpireUtc.Value.ConvertToItalianDate().Date >= cloudDcsSwitchDet.ExpirationDate.Value.Date.AddMonths(1) : true);

                if (!renewAllowed)
                {
                    renewUpgradeAllowed = false;
                }
            }

            CloudDcsAutoRenewInfo autoRenewInfo = null;
            if (autorenewAllowed && cloudDcsSwitchDet.AutoRenewEnabled.HasValue && cloudDcsSwitchDet.AutoRenewEnabled.Value)
            {
                autoRenewInfo = new CloudDcsAutoRenewInfo
                {
                    DeviceId = cloudDcsSwitchDet.AutoRenewDeviceId.Value,
                    DeviceType = (DeviceType)cloudDcsSwitchDet.AutoRenewDeviceType.Value,
                    RenewMonths = cloudDcsSwitchDet.AutoRenewMonths.Value
                };
            }

            result = new CloudDcsSWAASDetails
            {
                Id = cloudDcsSwitchDet.Id,
                Name = cloudDcsSwitchDet.Name,
                CustomName = cloudDcsSwitchDet.CustomName,
                Status = cloudDcsSwitchDet.Status.ToEnum<CloudDcsSwitchStatus>().Value,
                Model = cloudDcsSwitchDet.Model,
                ServerFarmCode = cloudDcsSwitchDet.ServerFarmCode,
                //IncludedInFolders = IncludedInFoldersList?.Count >= 0 ? IncludedInFoldersList : new List<string>(),
                ExpirationDate = cloudDcsSwitchDet.ExpirationDate,
                ActivationDate = cloudDcsSwitchDet.ActivationDate,
                AutoRenewEnabled = cloudDcsSwitchDet.AutoRenewEnabled ?? false,
                AutoRenewAllowed = autorenewAllowed,
                MonthlyUnitPrice = Math.Round((cloudDcsSwitchDet.MonthlyUnitPrice ?? 0.00M), 2),
                RenewAllowed = renewAllowed,
                AutoRenewInfo = autoRenewInfo,
                UpgradeAllowed = upgradeAllowed,
                RenewUpgradeAllowed = renewUpgradeAllowed,
                MaxAvailability = cloudDcsSwitchDet.MaxAvailability

            };

            return result;
        }

        public List<CloudDcsSWAASVirtualNetwork> SwaasVirtualNetworkMapping(List<SDNVirtualNetworkResponse> virtualNetworks)
        {
            return virtualNetworks.Select(x => new CloudDcsSWAASVirtualNetwork()
            {
                CreateDate = x.CreateDate,
                DeleteDate = x.DeleteDate,
                FriendlyName = x.FriendlyName,
                VirtualNetworkId = x.NetworkId,
                OwnerUserId = x.OwnerUserId,
                Region = x.Region,
                Status = x.Status,
            }).ToList();
        }

        public List<CloudDcsSWAASResourceDetails> SwaasResourceMapping(List<SDNResourceDetailsResponse> resources)
        {
            var result = new List<CloudDcsSWAASResourceDetails>();

            foreach (var resource in resources) {

                var connectedServiceId = GetServiceIdByServiceName(resource.Resource.NomeServizio, resource.Resource.ModuleType);

                if (connectedServiceId.HasValue)
        {
                    var newResource = new CloudDcsSWAASResourceDetails()
                    {
                        Resource = new SwaasResourceDetail()
                        {
                            CreatedOn = resource.Resource.CreateDate,
                            Status = resource.Resource.Status,
                            CreationUserId = resource.Resource.CreationUserId,
                            DeletedOn = resource.Resource.DeleteDate,
                            ConnectedService = new CloudDcsServiceIdentifier(connectedServiceId.Value, resource.Resource.ModuleType),
                            ConnectedServiceName = resource.Resource.NomeServizio,
                            ResourceId = resource.Resource.ResourceId,
                            ResourceName = resource.Resource.ResourceName,
                            ResourcePod = resource.Resource.ResourcePod,
                            VlanId = resource.Resource.VlanId
                        },

                        VirtualNetwork = new CloudDcsSWAASVirtualNetwork()
            {
                            CreateDate = resource.VirtualNetwork.CreateDate,
                            DeleteDate = resource.VirtualNetwork.DeleteDate,
                            FriendlyName = resource.VirtualNetwork.FriendlyName,
                            VirtualNetworkId = resource.VirtualNetwork.NetworkId,
                            OwnerUserId = resource.VirtualNetwork.OwnerUserId,
                            Region = resource.VirtualNetwork.Region,
                            Status = resource.VirtualNetwork.Status
            }
                    };

                    result.Add(newResource);
                }
                else
            {
                    throw new Exception($"Cannot find service id of {resource.Resource.NomeServizio}");
            }
            }

            return result;
            }

        public List<CloudDcsServicesWithRegion> GetCloudDcsServicesWithRegion(bool useCustomName = true)
        {
            List<CloudDcsServicesWithRegion> result = new List<CloudDcsServicesWithRegion>();
            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            string partial_query_server = useCustomName ? " COALESCE ( NULLIF( nomeservercustom,'' ) , NomeServer ) " : " NomeServer ";
            string partial_query_firewall = useCustomName ? " COALESCE ( NULLIF( nomeFirewallCustom,'' ) , NomeFirewall ) " : " NomeFirewall ";

            string sql_server = $@"SELECT IdServerDedicato AS ServiceId,  
                                    NomeServer AS ServiceName,
                                    {partial_query_server} AS CustomServiceName, 
                                    UPPER(SUBSTRING(ServerFarm.Name,1,3)) AS Region,
                                    1 AS ServiceType
                                  FROM ServerDedicati 
                                    INNER JOIN ServerPosition ON ServerPosition.ServerPositionID = serverdedicati.ServerPositionID
                                    INNER JOIN Island ON Island.IslandID = serverdedicati.IslandID
                                    INNER JOIN ServerFarm ON ServerFarm.ServerFarmID = Island.ServerFarmID
                                    WHERE idlogin = @IdLogin 
                                        AND CloudDcsUsername = @CloudUsername 
                                        AND ServerAttivo = 1";

            string sql_firewall = $@"SELECT IdServerDedicatifirewall AS ServiceId,
                                        NomeFirewall AS ServiceName,
                                        {partial_query_firewall} AS CustomServiceName, 
                                        UPPER(SUBSTRING(ServerFarm.Name,1,3)) AS Region,
                                        3 AS ServiceType
                                     FROM ServerDedicatiFirewall SDF
                                        INNER JOIN ServerPosition SP ON SP.ServerPositionID = SDF.ServerPositionID
                                        INNER JOIN Island ON Island.IslandID = SDF.IslandID
                                        INNER JOIN ServerFarm ON ServerFarm.ServerFarmID = Island.ServerFarmID
                                        INNER join FirewallArticlesAvailableForSWAAS FAAF ON FAAF.IdArticoloFirewall = SDF.IdArticolo AND FAAF.ModeSetting = SDF.ModeSetting
                                    WHERE  FAAF.[Enabled] = 1 AND idlogin = @IdLogin 
                                        AND CloudDcsUsername = @CloudUsername 
                                        AND Attivo = 1";

            string sql = $"{sql_server} UNION {sql_firewall}";

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = idLogin
                },
                new SqlParameter()
                {
                    ParameterName = "@CloudUsername",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)cloudUsername ?? SqlString.Null
                }

            };
            var dbResult = dal.ArubaTechnorailContext.Database.SqlQuery<CloudDcsServiceWithRegion_QueryResult>(sql, parameters.ToArray()).ToList();

            foreach (var res in dbResult)
            {
                result.Add(new CloudDcsServicesWithRegion(res));
            }

            return result;
        }

        #endregion

        #region Common

        /// <summary>
        /// Check if a service is valid for Context user
        /// </summary>
        /// <param name="moduleType"></param>
        /// <param name="par"></param>
        /// <remarks>Raises a ERR_CLOUDDCS_SERVICE_NOTFOUND exception if no service is linked with the Context User</remarks>
        public void EnsureServiceOwnership(int serviceId, Business.DTO.Enums.MyDatacenterModuleType moduleType)
        {
            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            #region query
            string sql = null;
            switch (moduleType)
            {
                case Business.DTO.Enums.MyDatacenterModuleType.Server:
                    sql = @"SELECT CAST(1 AS BIT)
                            FROM ServerDedicati 
                            WHERE IdServerDedicato = @ServiceId
                                AND IDLogin = @IdArubaLogin
                                AND CloudDcsUsername = @CloudUsername";

                    break;
                case Business.DTO.Enums.MyDatacenterModuleType.Switch:
                    sql = @"SELECT CAST(1 AS BIT)
                            FROM ServerDedicatiSwitch
                            WHERE IdServerDedicatiSwitch = @ServiceId
                                AND IDLogin = @IdArubaLogin
                                AND CloudDcsUsername = @CloudUsername";
                    break;
                case Business.DTO.Enums.MyDatacenterModuleType.Firewall:

                    sql = @"SELECT CAST(1 AS BIT)
                            FROM ServerDedicatiFirewall
                            WHERE IdServerDedicatiFirewall = @ServiceId
                                AND IDLogin = @IdArubaLogin
                                AND CloudDcsUsername = @CloudUsername";

                    break;

                case Business.DTO.Enums.MyDatacenterModuleType.BoxStorage:

                    sql = @"SELECT CAST(1 AS BIT)
                            FROM ServerDedicatiBoxStorage
                            WHERE IdServerDedicatiBoxStorage = @ServiceId
                                AND IDLogin = @IdArubaLogin
                                AND CloudDcsUsername = @CloudUsername";
                    break;
                default:
                    throw new NotImplementedException($"ModuleType {moduleType} case needs to be implemented");
            }
            #endregion query

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@ServiceId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@IdArubaLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)(int)idLogin ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@CloudUsername",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)cloudUsername ?? SqlString.Null
                }
            };
            #endregion parameters

            var checkUser = dal.ArubaTechnorailContext.Database.SqlQuery<bool>(sql, parameters.ToArray()).FirstOrDefault();

            if (!checkUser)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVICE_NOTFOUND.AddPar(serviceId));
            }
        }

        /// <summary>
        /// Check if a user of a given service is a legecy user for CloudDcs CMP management
        /// </summary>
        /// <param name="moduleType"></param>
        /// <param name="par"></param>
        public bool IsCloudDcsLegacyUser(int serviceId, Business.DTO.Enums.MyDatacenterModuleType moduleType)
        {
            int? idLogin = UserContext.IDLoginTechnorail;
            string cloudUsername = UserContext.ProviderLogin;

            #region query
            string sql = @"	DECLARE 
		                    @cloudDcsUsername varchar(100) = NULL,
		                    @result bit = 0,
		                    @idMigration int = NULL;";

            switch (moduleType)
            {
                case Business.DTO.Enums.MyDatacenterModuleType.Server:
                    sql += @"SELECT @cloudDcsUsername = CloudDcsUsername
                            FROM ServerDedicati
                            WHERE IDServerDedicato = @serviceId;";
                    break;

                case Business.DTO.Enums.MyDatacenterModuleType.Switch:
                    sql += @"SELECT @cloudDcsUsername = CloudDcsUsername
                            FROM ServerDedicatiSwitch
                            WHERE IDServerDedicatiSwitch = @serviceId;";
                    break;

                case Business.DTO.Enums.MyDatacenterModuleType.Firewall:
                    sql += @"SELECT @cloudDcsUsername = CloudDcsUsername
                            FROM ServerDedicatiFirewall
                            WHERE IDServerDedicatiFirewall = @serviceId;";
                    break;

                case Business.DTO.Enums.MyDatacenterModuleType.BoxStorage:
                    sql += @"SELECT @cloudDcsUsername = CloudDcsUsername
                            FROM ServerDedicatiBoxStorage
                            WHERE IDServerDedicatiBoxStorage = @serviceId;";
                    break;
                default:
                    throw new NotImplementedException($"Service of type {moduleType} not implemented");
            }

            //Checking migration table:
            sql += @"IF @cloudDcsUsername IS NOT NULL BEGIN
		                SELECT TOP 1 @idMigration = IdMyDataCenterLoginMigrationLog
		                FROM MyDatacenterLoginMigrationLog MLOG
		                WHERE Username = @cloudDcsUsername
			                AND Success = 1

		                IF @idMigration IS NOT NULL BEGIN
			                SET @result = 1
		                END

	                END ELSE BEGIN
                        -- If the user is without ARU, is legacy user
                        SET @result = 1
                    END

                	SELECT CAST(@result AS BIT) as 'IsLegacyUser'";

            #endregion query

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@serviceId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceId ?? SqlInt32.Null
                }
            };
            #endregion parameters

            bool isUserMigrated = dal.ArubaTechnorailContext.Database.SqlQuery<bool>(sql, parameters.ToArray()).FirstOrDefault();

            return isUserMigrated;
        }

        public List<CloudDcsServiceInfo> GetCloudDcsServiceInfo(bool getPrices = false, string cloudUsername = "")
        {
            var response = new List<CloudDcsServiceInfo>() { };            
            string username = string.Empty;

            if (string.IsNullOrEmpty(cloudUsername))
            {                
                username = UserContext.ProviderLogin;
            }
            else
            {
                username = cloudUsername;             
            }

            if (string.IsNullOrEmpty(username))
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_USERNAME_MISSING);
            }

            #region query

            string sql = @"
	            SELECT SD.IDServerDedicato AS 'serviceId', 1 as 'serviceType', SD.NomeServer AS 'serviceName', SD.NomeServerCustom AS 'serviceCustomName', 
		            SD.FrequenzaAutoRinnovo AS 'autoRenewFrequency', SD.ServerAttivo AS 'Active', SD.DataScadenza AS 'ExpiringDate',
		            CAST((CASE WHEN SAA.IDServizioAddebitoAutomatico IS NOT NULL THEN 1 ELSE 0 END) AS bit) AS 'AutoRenewEnabled', SAA.DeviceId, SAA.DeviceType
	            FROM ServerDedicati SD
		            LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SD.IDServerDedicato AND SAA.ServiceType = 36 AND SAA.[Enabled] = 1
	            WHERE SD.CloudDcsUsername = @CloudUsername
		            AND SD.ServerAttivo = 1 
		            AND SD.ServerSpianato = 0 
                    AND NOT EXISTS (SELECT 1 
                                    FROM MyDatacenterProjectModules PRJM 
                                        inner join MyDatacenterProjects PRJ on PRJ.MyDatacenterProjectId = PRJM.MyDatacenterProjectId
                                    WHERE PRJM.ModuleId = SD.IDServerDedicato 
                                        and PRJ.MyDatacenterProjectBundleId is not null 
                                        and PRJM.ModuleServiceTypeId = 1
                                    )

	            UNION
			    SELECT SW.IdServerDedicatiSwitch AS 'serviceId',
				    (CASE WHEN SWAAS.IdServerDedicatiSwitch IS NOT NULL THEN 6 ELSE 2 END) as 'serviceType',
				    SW.NomeSwitch AS 'serviceName', SW.NomeSwitchCustom AS 'serviceCustomName', SW.FrequenzaAutoRinnovo AS 'autoRenewFrequency',
				    SW.Attivo AS 'Active', SW.DataScadenza AS 'ExpiringDate',
				    CAST((CASE WHEN SAA.IDServizioAddebitoAutomatico IS NOT NULL THEN 1 ELSE 0 END) AS bit) AS 'AutoRenewEnabled', SAA.DeviceId, SAA.DeviceType
			    FROM ServerDedicatiSwitch SW
				    LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SW.IdServerDedicatiSwitch AND SAA.ServiceType = 40 AND SAA.[Enabled] = 1
				    LEFT OUTER JOIN ServerDedicatiSwitchSWAAS SWAAS ON SWAAS.IdServerDedicatiSwitch = SW.IdServerDedicatiSwitch
			    WHERE SW.CloudDcsUsername = @CloudUsername
				    AND SW.Attivo = 1 
				    AND SW.Spianato = 0

	            UNION
	            SELECT FW.IdServerDedicatiFirewall AS 'serviceId', 3 as 'serviceType', FW.NomeFirewall AS 'serviceName', 
		            FW.NomeFirewallCustom AS 'serviceCustomName', FW.FrequenzaAutoRinnovo AS 'autoRenewFrequency', FW.Attivo AS 'Active', FW.DataScadenza AS 'ExpiringDate',
		            CAST((CASE WHEN SAA.IDServizioAddebitoAutomatico IS NOT NULL THEN 1 ELSE 0 END) AS bit) AS 'AutoRenewEnabled', SAA.DeviceId, SAA.DeviceType
	            FROM ServerDedicatiFirewall FW
		            LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = FW.IdServerDedicatiFirewall AND SAA.ServiceType = 41 AND SAA.[Enabled] = 1
	            WHERE FW.CloudDcsUsername = @CloudUsername
		            AND FW.Attivo = 1 
		            AND FW.Spianato = 0 
                    AND NOT EXISTS (SELECT 1 
                                    FROM MyDatacenterProjectModules PRJM 
                                        inner join MyDatacenterProjects PRJ on PRJ.MyDatacenterProjectId = PRJM.MyDatacenterProjectId
                                    WHERE PRJM.ModuleId = FW.IdServerDedicatiFirewall 
                                        and PRJ.MyDatacenterProjectBundleId is not null 
                                        and PRJM.ModuleServiceTypeId = 3
                                    )
	            UNION
	            SELECT SS.IdServerDedicatiBoxStorage AS 'serviceId', 5 as 'serviceType', SS.NomeBoxStorage AS 'serviceName',
		            SS.NomeBoxStorageCustom AS 'serviceCustomName', SS.FrequenzaAutoRinnovo AS 'autoRenewFrequency', SS.Attivo AS 'Active', SS.DataScadenza AS 'ExpiringDate', 
		            CAST((CASE WHEN SAA.IDServizioAddebitoAutomatico IS NOT NULL THEN 1 ELSE 0 END) AS bit) AS 'AutoRenewEnabled', SAA.DeviceId, SAA.DeviceType
	            FROM ServerDedicatiBoxStorage SS
		            LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SS.IdServerDedicatiBoxStorage AND SAA.ServiceType = 44 AND SAA.[Enabled] = 1
	            WHERE SS.CloudDcsUsername = @CloudUsername
		            AND SS.Attivo = 1 
		            AND SS.Spianato = 0 ";

            #endregion query

            #region parameters

            var parameters = new List<SqlParameter>()
            {                
                new SqlParameter()
                {
                    ParameterName = "@CloudUsername",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Size = 100,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = username
                }
            };

            #endregion parameters

            var services = dal.ArubaTechnorailContext.Database.SqlQuery<CloudDcsService_QueryResult>(sql, parameters.ToArray()).ToList();

            response = services.Select(x => new CloudDcsServiceInfo()
            {
                AutoRenewEnabled = x.AutoRenewEnabled,
                AutoRenewFrequency = x.AutoRenewFrequency.HasValue ? x.AutoRenewFrequency.Value : 0,
                Name = x.ServiceCustomName ?? x.ServiceName,
                ExpiringDate = x.ExpiringDate,
                Status = x.Active ? CloudDcsServiceStatus.Active : CloudDcsServiceStatus.Suspended,
                Price = getPrices ? CalculateServicePrice(x.ServiceID, (MyDatacenterModuleType)x.ServiceType, 1) : 0,
                Id = x.ServiceID,
                ServiceType = (CloudDcsServiceType)x.ServiceType,
                DeviceId = x.DeviceId,
                DeviceType = x.DeviceType                
            }).ToList();

            return response;
        }

        public List<CloudDcsServiceInfo> GetCloudDcsServiceInfo(List<Business.DTO.CloudDcsServiceIdentifier> services, string cloudUsername, int? idLogin = null, bool getPrices = false)
        {
            var response = new List<CloudDcsServiceInfo>() { };

            var serviceTypesGroups = services.GroupBy(g => g.ServiceType);
            string dedicatedServerIds = null;
            string firewallIds = null;
            string smartStorageIds = null;
            string switchIds = null;

            foreach (var serviceTypeGroup in serviceTypesGroups)
            {
                switch (serviceTypeGroup.Key)
                {
                    case Business.DTO.Enums.CloudDcsServiceType.Server:
                        dedicatedServerIds = string.Join(",", serviceTypeGroup.Select(x => x.Id));
                        break;

                    case Business.DTO.Enums.CloudDcsServiceType.Switch:
                        if (!string.IsNullOrEmpty(switchIds)) switchIds += ",";
                        switchIds += string.Join(",", serviceTypeGroup.Select(x => x.Id));
                        break;

                    case Business.DTO.Enums.CloudDcsServiceType.SwitchSWAAS:
                        if (!string.IsNullOrEmpty(switchIds)) switchIds += ",";
                        switchIds += string.Join(",", serviceTypeGroup.Select(x => x.Id));
                        break;

                    case Business.DTO.Enums.CloudDcsServiceType.Firewall:
                        firewallIds = string.Join(",", serviceTypeGroup.Select(x => x.Id));
                        break;

                    case Business.DTO.Enums.CloudDcsServiceType.SmartStorage:
                        if (serviceTypeGroup.Any())
                        {
                            smartStorageIds = string.Join(",", serviceTypeGroup.Select(x => x.Id));
                        }
                        break;
                }
            }

            if (string.IsNullOrEmpty(cloudUsername))
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_USERNAME_MISSING);
            }

            #region query

            string sql = $@"SELECT SD.IDServerDedicato ServiceId,1 ServiceType, SD.NomeServer ServiceName, SD.NomeServerCustom ServiceCustomName, SD.FrequenzaAutoRinnovo AutoRenewFrequency,
	                               CAST((CASE WHEN SAA.IDServizioAddebitoAutomatico IS NOT NULL THEN 1 ELSE 0 END) as bit) AS 'AutoRenewEnabled', SD.ServerAttivo Active, SD.DataScadenza ExpiringDate, SAA.DeviceId, SAA.DeviceType
                            FROM ServerDedicati SD
	                            LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SD.IDServerDedicato AND SAA.ServiceType = 36 AND SAA.[Enabled] = 1
                            WHERE SD.IDServerDedicato in ({dedicatedServerIds ?? "null"})
	                            AND SD.CloudDcsUsername = @CloudUsername
	                            AND (@IdLogin IS NULL OR SD.IDLogin = @IdLogin)
                            AND NOT EXISTS (SELECT 1 
                                            FROM MyDatacenterProjectModules PRJM 
                                                inner join MyDatacenterProjects PRJ on PRJ.MyDatacenterProjectId = PRJM.MyDatacenterProjectId
                                            WHERE PRJM.ModuleId = SD.IDServerDedicato 
                                                and PRJ.MyDatacenterProjectBundleId is not null 
                                                and PRJM.ModuleServiceTypeId = 1
                                            )
                            UNION
                            SELECT SD.IdServerDedicatiSwitch ServiceId,
 				                   (CASE WHEN SWAAS.IdServerDedicatiSwitch IS NOT NULL THEN 6 ELSE 2 END) as 'serviceType',
                                   SD.NomeSwitch ServiceName, SD.NomeSwitchCustom ServiceCustomName, SD.FrequenzaAutoRinnovo AutoRenewFrequency,
	                               CAST((CASE WHEN SAA.IDServizioAddebitoAutomatico IS NOT NULL THEN 1 ELSE 0 END) as bit) AS 'AutoRenewEnabled', SD.Attivo Active, SD.DataScadenza ExpiringDate, SAA.DeviceId, SAA.DeviceType
                            FROM ServerDedicatiSwitch SD
	                            LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SD.IdServerDedicatiSwitch AND SAA.ServiceType = 40 AND SAA.[Enabled] = 1
				                LEFT OUTER JOIN ServerDedicatiSwitchSWAAS SWAAS ON SWAAS.IdServerDedicatiSwitch = SD.IdServerDedicatiSwitch
                            WHERE SD.IdServerDedicatiSwitch in ({switchIds ?? "null"})
	                            AND SD.CloudDcsUsername = @CloudUsername	
	                            AND (@IdLogin IS NULL OR SD.IDLogin = @IdLogin)
                            UNION
                            SELECT SD.IdServerDedicatiFirewall ServiceId, 3 ServiceType, SD.NomeFirewall ServiceName, SD.NomeFirewallCustom ServiceCustomName, SD.FrequenzaAutoRinnovo AutoRenewFrequency,
	                               CAST((CASE WHEN SAA.IDServizioAddebitoAutomatico IS NOT NULL THEN 1 ELSE 0 END) as bit) AS 'AutoRenewEnabled', SD.Attivo Active, SD.DataScadenza ExpiringDate, SAA.DeviceId, SAA.DeviceType
                            FROM ServerDedicatiFirewall SD
	                            LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SD.IdServerDedicatiFirewall AND SAA.ServiceType = 41 AND SAA.[Enabled] = 1
                            WHERE SD.IdServerDedicatiFirewall in ({firewallIds ?? "null"})
	                            AND SD.CloudDcsUsername = @CloudUsername	
	                            AND (@IdLogin IS NULL OR SD.IDLogin = @IdLogin)
                            AND NOT EXISTS (SELECT 1 
                                            FROM MyDatacenterProjectModules PRJM 
                                                inner join MyDatacenterProjects PRJ on PRJ.MyDatacenterProjectId = PRJM.MyDatacenterProjectId
                                            WHERE PRJM.ModuleId = SD.IdServerDedicatiFirewall 
                                                and PRJ.MyDatacenterProjectBundleId is not null 
                                                and PRJM.ModuleServiceTypeId = 3
                                            )
                            UNION
                            SELECT SD.IdServerDedicatiBoxStorage ServiceId, 5 ServiceType, SD.NomeBoxStorage ServiceName, SD.NomeBoxStorageCustom ServiceCustomName, SD.FrequenzaAutoRinnovo AutoRenewFrequency,
	                               CAST((CASE WHEN SAA.IDServizioAddebitoAutomatico IS NOT NULL THEN 1 ELSE 0 END) as bit) AS 'AutoRenewEnabled', SD.Attivo Active, SD.DataScadenza ExpiringDate, SAA.DeviceId, SAA.DeviceType
                            FROM ServerDedicatiBoxStorage SD
	                            LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SD.IdServerDedicatiBoxStorage AND SAA.ServiceType = 44 AND SAA.[Enabled] = 1
                            WHERE SD.IdServerDedicatiBoxStorage in ({smartStorageIds ?? "null"})
	                            AND SD.CloudDcsUsername = @CloudUsername
	                            AND (@IdLogin IS NULL OR SD.IDLogin = @IdLogin)";

            #endregion query

            #region parameters

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@CloudUsername",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Size = 100,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = cloudUsername
                },
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    IsNullable = true,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)idLogin ?? SqlInt32.Null
                }
            };

            #endregion parameters

            var modules = dal.ArubaTechnorailContext.Database.SqlQuery<CloudDcsService_QueryResult>(sql, parameters.ToArray()).ToList();

            response = modules.Select(x => new CloudDcsServiceInfo()
            {
                AutoRenewEnabled = x.AutoRenewEnabled,
                AutoRenewFrequency = x.AutoRenewFrequency.HasValue ? x.AutoRenewFrequency.Value : 0,
                Name = x.ServiceCustomName ?? x.ServiceName,
                Status = x.Active ? CloudDcsServiceStatus.Active : CloudDcsServiceStatus.Suspended,
                ExpiringDate = x.ExpiringDate,                
                Price = getPrices ? CalculateServicePrice(x.ServiceID, (MyDatacenterModuleType)x.ServiceType, 1) : 0,
                Id = x.ServiceID,
                ServiceType = (CloudDcsServiceType)x.ServiceType,
                DeviceId = x.DeviceId,
                DeviceType = x.DeviceType

            }).ToList();

            return response;
        }

        public CloudDcsAutorechargeInfo GetUserAutorechargeInfo(string cloudUsername)
        {
            var result = new CloudDcsAutorechargeInfo();

            if (string.IsNullOrEmpty(cloudUsername))
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_USERNAME_MISSING);
            }

            result = dal.ArubaTechnorailContext.USP_CloudDcs_GetUserAutorechargeInfo(cloudUsername)
                .Select(x=> new CloudDcsAutorechargeInfo() { 
                    CreditToAutoRecharge = x.CreditToAutoRecharge, 
                    DeviceId = x.DeviceID, 
                    DeviceType = (DeviceType?)x.DeviceType, 
                    Enabled= x.Enabled }).FirstOrDefault();

            return result;
        }

        public int GetIDLoginByCloudUsername(string username)
        {
            string sql = "SELECT IDLogin FROM CloudComputing WHERE Username=@CloudUsername";

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@CloudUsername",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = username
                }
            };
            #endregion parameters

            var idLogin = dal.ArubaTechnorailContext.Database.SqlQuery<int>(sql, parameters.ToArray()).FirstOrDefault();

            return idLogin;
        }

        public int? GetIDLoginFromMultiorderID(string multiOrderID)
        {
            int? result = null;

            #region SQL

            string sql = @"
	                DECLARE @IDArticolo int,
		                @IDServizio int,
		                @idLogin int

	                SELECT TOP 1 @IDArticolo = O.IDArticolo, @IDServizio = I.IDCollegamento
	                FROM MultiOrdine MO
		                INNER JOIN Ordini O ON O.IDOrdine = MO.IdOrdine
		                INNER JOIN Items I ON I.IDOrdine = O.IDOrdine
	                WHERE MO.IdMultiOrdine = @idMultiOrdine

	                IF(@IDArticolo IN (35,375)) BEGIN
		                SELECT @idLogin = IDLogin
		                FROM ServerDedicati
		                WHERE IDServerDedicato = @IDServizio

	                END ELSE IF(@IDArticolo = 800) BEGIN
		                SELECT @idLogin = IDLogin
		                FROM ServerVirtuali
		                WHERE IDServerVirtuale = @IDServizio

	                END ELSE IF(@IDArticolo = 374) BEGIN
		                SELECT @idLogin = IDLogin
		                FROM Housing
		                WHERE IDHousing = @IDServizio

	                END ELSE IF(@IDArticolo = 6192) BEGIN
		                SELECT @idLogin = IDLogin
		                FROM ServerDedicatiSwitch
		                WHERE IdServerDedicatiSwitch = @IDServizio

	                END ELSE IF(@IDArticolo = 6193) BEGIN
		                SELECT @idLogin = IDLogin
		                FROM ServerDedicatiFirewall
		                WHERE IdServerDedicatiFirewall = @IDServizio

	                END ELSE IF(@IDArticolo = 6194) BEGIN
		                SELECT @idLogin = IDLogin
		                FROM ServerDedicatiCloudBackup
		                WHERE IdServerDedicatiCloudBackup = @IDServizio

	                END ELSE IF(@IDArticolo = 6866) BEGIN
		                SELECT @idLogin = IDLogin
		                FROM ServerDedicatiBoxStorage
		                WHERE IdServerDedicatiBoxStorage = @IDServizio

	                END

	                SELECT @IdLogin
            ";

            #endregion SQL

            var sqlParameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@idMultiOrdine",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Size = 50,
                    Value = multiOrderID
                },
            };

            result = dal.ArubaTechnorailContext.Database.SqlQuery<int?>(sql, sqlParameters.ToArray()).FirstOrDefault();

            return result;
        }
        #endregion Common

        #region MIGRATION

        public CloudDcsLoginInfo GetIdLoginAndIdAnagraficaFromLogin(string login)
        {
            var query = "SELECT TOP 1 IDLogin, IDAnagrafica FROM [Login] WHERE [Login] = @Login";
            return dal.ArubaTechnorailContext.Database.SqlQuery<CloudDcsLoginInfo>(query, new SqlParameter("@Login", login)).FirstOrDefault();
    }

        public CloudDcsHybridUserT0 GetCloudDcsHybridUserFromT0(string login)
        { 
            CloudDcsHybridUserT0 result = null;

            var hybridUser = dal.ArubaTechnorailContext.USP_CloudDcs_GetHybridUserFromT0(login).FirstOrDefault();

            if (hybridUser != null)
            {
                result = new CloudDcsHybridUserT0()
                {
                    Login = hybridUser.Login,
                    ArubaBusiness = hybridUser.ArubaBusiness.HasValue ? hybridUser.ArubaBusiness.Value : false,
                    CompanyId = Convert.ToInt32(hybridUser.CompanyId),
                    ResellerTag = hybridUser.RivenditoreTag,
                    ServiceCount = Convert.ToInt32(hybridUser.NumServizi),
                    UserName = hybridUser.Username,
                    UserType = (CloudDcsMigrationUserType)hybridUser.TipoUtente
                };
            }

            return result;
        }

        public List<CloudServiceToMigrate> GetCloudServicesToMigrate(int idLogin)
        {
            List<CloudServiceToMigrate> result = new List<CloudServiceToMigrate> ();
            var dbResult = dal.ArubaTechnorailContext.USP_CloudDcs_GetCloudServicesToMigrate(idLogin).ToList();

            foreach (var service in dbResult)
            {
                var newService = new CloudServiceToMigrate()
                {
                    DataCenterID = service.DataCenterId.HasValue ? service.DataCenterId.Value : 1001,
                    NewExpiryDate = service.NewExpiryDate.Value.Date.AddHours(2),   //Adapting expiry date: taking the date part and adding 2 hours to avoid day change on Cloud side adaptation
                    ServiceID = service.ServiceId,
                    ArticleID = service.ArticleId.HasValue ? service.ArticleId.Value : 0,
                    CloudID = service.CloudId.Value,
                    ServiceType = service.ServiceType
                };

                result.Add(newService);
            }

            return result;
        }

        public CloudDcsPaymentDevice GetCurrentAutoRechargeDeviceID(int idCloudComputing)
        {
            CloudDcsPaymentDevice result = null;

            string sql = @"SELECT TOP 1 SAA.DeviceID, SAA.DeviceType 
                            FROM ServiziAddebitiAutomatici SAA 
                            WHERE SAA.ServiceType = 35 
                                AND SAA.Enabled = 1
                                AND ServiceID = @idCloudComputing";

            #region parameters

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@idCloudComputing",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)idCloudComputing ?? SqlInt32.Null
                }
            };

            #endregion parameters

            var autoRechargeDevice = dal.ArubaTechnorailContext.Database.SqlQuery<PaymentDevice_QueryResult>(sql, parameters.ToArray()).FirstOrDefault();
            if (autoRechargeDevice != null)
            {
                result = new CloudDcsPaymentDevice()
                {
                    DeviceID = autoRechargeDevice.DeviceID,
                    DeviceType = (DeviceType)autoRechargeDevice.DeviceType
                };
            }

            return result;
        }

        public List<CloudDcsAutorenewEnabledService> GetAutorenewEnabledServices(int idLogin)
        {
            List<CloudDcsAutorenewEnabledService> result = new List<CloudDcsAutorenewEnabledService>();

            string sql = @"	SET NOCOUNT ON;

	                    -- SERVER
	                    SELECT SD.IDServerDedicato AS 'ServiceID', 1 AS 'ServiceType', SAA.DeviceID, SAA.DeviceType, SD.FrequenzaAutoRinnovo AS 'AutorenewFrequency'
	                    FROM ServerDedicati SD
		                    LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceId = SD.IdServerDedicato AND SAA.ServiceType = 36 AND SAA.[Enabled] = 1
		                    LEFT OUTER JOIN ServerDedicatiVDSOpenStack VDS ON VDS.IDServerDedicato = SD.IDServerDedicato
	                    WHERE IDLogin = @IdLogin 
		                    AND SD.ServerAttivo = 1
		                    AND (SD.CloudDcsUsername IS NULL OR SD.CloudDcsUsername = '') 
		                    AND SAA.IDServizioAddebitoAutomatico IS NOT NULL
		                    AND VDS.IDServerDedicato IS NULL

	                    -- SWITCH
	                    UNION
	                    SELECT SW.IdServerDedicatiSwitch AS 'ServiceID', 2 AS 'ServiceType', SAA.DeviceID, SAA.DeviceType, SW.FrequenzaAutoRinnovo AS 'AutorenewFrequency'
	                    FROM ServerDedicatiSwitch SW
		                    LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceId = SW.IDServerDedicatiSwitch AND SAA.ServiceType = 40 AND SAA.[Enabled] = 1
	                    WHERE IDLogin = @IdLogin 
		                    AND SW.Attivo = 1
		                    AND (SW.CloudDcsUsername IS NULL OR SW.CloudDcsUsername = '') 
		                    AND SAA.IDServizioAddebitoAutomatico IS NOT NULL

	                    -- FIREWALL
	                    UNION
	                    SELECT FW.IdServerDedicatiFirewall AS 'ServiceID', 3 AS 'ServiceType', SAA.DeviceID, SAA.DeviceType, FW.FrequenzaAutoRinnovo AS 'AutorenewFrequency'
	                    FROM ServerDedicatiFirewall FW
		                    LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceId = FW.IdServerDedicatiFirewall AND SAA.ServiceType = 41 AND SAA.[Enabled] = 1
	                    WHERE IDLogin = @IdLogin 
		                    AND FW.Attivo = 1
		                    AND (FW.CloudDcsUsername IS NULL OR FW.CloudDcsUsername = '') 
		                    AND SAA.IDServizioAddebitoAutomatico IS NOT NULL

	                    -- SMARTSTORAGE
	                    UNION
	                    SELECT BS.IdServerDedicatiBoxStorage AS 'ServiceID', 5 AS 'ServiceType', SAA.DeviceID, SAA.DeviceType, BS.FrequenzaAutoRinnovo AS 'AutorenewFrequency'
	                    FROM ServerDedicatiBoxStorage BS
		                    LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceId = BS.IdServerDedicatiBoxStorage AND SAA.ServiceType = 44 AND SAA.[Enabled] = 1
	                    WHERE IDLogin = @IdLogin 
		                    AND BS.Attivo = 1
		                    AND (BS.CloudDcsUsername IS NULL OR BS.CloudDcsUsername = '') 
		                    AND SAA.IDServizioAddebitoAutomatico IS NOT NULL";

            #region parameters

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = idLogin
                }
            };

            #endregion parameters

            var dbResult = dal.ArubaTechnorailContext.Database.SqlQuery<AutorenewEnabledServices_QueryResult>(sql, parameters.ToArray()).ToList();

            result = dbResult.Select(x => new CloudDcsAutorenewEnabledService()
            {
                DeviceId = x.DeviceId,
                DeviceType = (DeviceType)x.DeviceType,
                AutoRenewFrequency = x.AutoRenewFrequency,
                ServiceId = x.ServiceId,
                ServiceType = (MyDatacenterModuleType)x.ServiceType
            }).ToList();

            return result;
        }

        public int? GetIdLoginFromCloudComputingUsername(string cloudUsername)
        {
            int? result = null;
            var sql = "SELECT IDLogin FROM CloudComputing CC WHERE CC.UserName = @cloudUsername AND CC.IDStato = 2";
            
            #region parameters

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@cloudUsername",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = cloudUsername
                }
            };

            #endregion parameters

            result = dal.ArubaTechnorailContext.Database.SqlQuery<int?>(sql, parameters.ToArray()).FirstOrDefault();

            return result;
        }
        
        #endregion
    }


}
