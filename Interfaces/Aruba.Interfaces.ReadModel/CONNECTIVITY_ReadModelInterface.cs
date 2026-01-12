using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTOEnums = Aruba.Business.DTO.Enums;

namespace Aruba.Interfaces.ReadModel
{
    public class CONNECTIVITY_ReadModelInterface : ModelInterfaceBase
    {
        private static readonly bool IsOpenFiberXgsponEnabled = ConfigurationManager.AppSettings.Get("Fiber.Coverage.OpenFiberXgspon.Enabled").ToBool(true);

        private ArubaConnectivityAddressesReadDAL connectivityReadDal = new ArubaConnectivityAddressesReadDAL();
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private List<CoverageTypeInfo> addressNumberAvailabilityPriorities; // this is only meant to be an instance cache, not a shared cache
        private List<FiberServiceKitProvisioning> kitsProvisioning; // this is only meant to be an instance cache, not a shared cache

        public CONNECTIVITY_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(userContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);
        }

        private static bool IsOpenFiberFtthEnabled(string areaCode)
        {
            return ConfigurationManager.AppSettings.Get($"Fiber.Coverage.OpenFiberFtth.{areaCode.ToUpperInvariant()}.Enabled").ToBool(true);
        }

        public List<GetAddressNumberAvailabilityResult> GetAddressNumberAvailability(
            bool returnOnlyBestMatch = true,
            long? egonAddressNumberId = null,
            long? egonAddressId = null,
            string addressNumber = null,
            DTOEnums.FiberServiceProvider? provider = null,
            DTOEnums.FiberServiceConnectionType? connectionType = null,
            DTOEnums.FiberServiceTechnology? technology = null,
            bool includeMissingSvlan = false
        )
        {
            var results = new List<GetAddressNumberAvailabilityResult>();

            // let's cache priorities, but only for the lifetime of this instance of CONNECTIVITY_ReadModelInterface
            // some schedulers call this operation in a hot loop, so they will benefit from this cache
            if (addressNumberAvailabilityPriorities == null)
            {
                addressNumberAvailabilityPriorities = GetCoverageTypes()
                    .Where(coverageType => coverageType.Enabled)
                    .OrderBy(coverageType => coverageType.Priority)
                    .ToList();
            }

            List<CoverageTypeInfo> coverageTypesOrderList = addressNumberAvailabilityPriorities
                .Where(coverageTypeOrderInfo => (!provider.HasValue || (int)provider == (int)coverageTypeOrderInfo.Provider)
                    && (!connectionType.HasValue || (int)connectionType == (int)coverageTypeOrderInfo.ConnectionType)
                    && (!technology.HasValue || (int)technology == (int)coverageTypeOrderInfo.Technology))
                .OrderBy(coverageTypeOrderInfo => coverageTypeOrderInfo.Priority)
                .ToList();

            foreach (CoverageTypeInfo coverageTypeOrderInfo in coverageTypesOrderList)
            {
                List<GetAddressNumberAvailabilityResult> partialResult = null;
                switch (coverageTypeOrderInfo.ConnectionType)
                {
                    case FiberServiceConnectionType.OpenFiberFtth:
                        partialResult = GetFiberAddressAvailibility_OpenFiber_Ftth(egonAddressNumberId, egonAddressId, addressNumber);
                        break;

                    case FiberServiceConnectionType.FastwebFtthGpon:
                        partialResult = GetFiberAddressAvailibility_Fastweb_FtthGpon(egonAddressNumberId, egonAddressId, addressNumber);
                        break;

                    case FiberServiceConnectionType.FastwebFtthVulaTi:
                        partialResult = GetFiberAddressAvailibility_Fastweb_FtthVulaTi(egonAddressNumberId, egonAddressId, addressNumber);
                        break;

                    case FiberServiceConnectionType.FastwebVdsl:
                        partialResult = GetFiberAddressAvailibility_Fastweb_Vdsl(egonAddressNumberId, egonAddressId, addressNumber);
                        break;

                    case FiberServiceConnectionType.FastwebVdslVulaTi:
                        partialResult = GetFiberAddressAvailibility_Fastweb_VdslVulaTi(egonAddressNumberId, egonAddressId, addressNumber);
                        break;
                }

                if (partialResult?.Count > 0)
                {
                    if (returnOnlyBestMatch)
                    {
                        GetAddressNumberAvailabilityResult bestMatch = partialResult.FirstOrDefault(result => result.IsAvailable && result.EgonAddressNumberId.HasValue && result.EgonAddressNumberId == egonAddressNumberId);
                        if (bestMatch == null && !string.IsNullOrWhiteSpace(addressNumber))
                        {
                            bestMatch = partialResult.FirstOrDefault(result => result.IsAvailable);
                        }

                        if (bestMatch != null)
                        {
                            results.Add(bestMatch);

                            break;
                        }
                    }
                    else
                    {
                        // let's also cache KitsProvisioning (not used in the scheduler mentioned before, but this saves us many SP calls)
                        if (kitsProvisioning == null)
                        {
                            kitsProvisioning = deliveryReadModelInterface.GetFiberServiceKitsProvisioning();
                        }

                        foreach (var singleResult in partialResult)
                        {
                            var kit = string.IsNullOrEmpty(singleResult.BuildingPop)
                                ? string.Empty
                                : kitsProvisioning.SingleOrDefault(x => x.ProvinceCode.Equals(singleResult.BuildingPop.Substring(0, 2), StringComparison.InvariantCultureIgnoreCase))
                                    ?.Kit;

                            var svlans = string.IsNullOrEmpty(kit)
                                ? new List<FiberServiceSvlan>()
                                : deliveryReadModelInterface.GetFiberServiceSvlans(singleResult.BuildingPop, kit, null, null, "Svlan", "ASC").Svlans
                                    .Where(x => x.IsActive).ToList();

                            if (includeMissingSvlan || svlans.Any() || coverageTypeOrderInfo.Provider != FiberServiceProvider.OpenFiber)
                            {
                                singleResult.Svlans = svlans.Select(x => x.Svlan).ToList();
                                results.Add(singleResult);
                            }
                        }
                    }
                }
            }

            return results;
        }

        public ConnectivityAddressCoverageData GetAddressCoverageData(FiberServiceConnectionType connectionType, long? egonAddressNumberId, string buildingId, bool resolveAddress = false)
        {
            switch (connectionType)
            {
                case FiberServiceConnectionType.OpenFiberFtth:
                    if (!string.IsNullOrWhiteSpace(buildingId) && egonAddressNumberId.HasValue) egonAddressNumberId = null; // buildingId has priority
                    return GetAddressCoverageData_OpenFiber_Ftth(egonAddressNumberId, buildingId, resolveAddress);

                case FiberServiceConnectionType.FastwebFtthGpon:
                    if (!egonAddressNumberId.HasValue) throw new ArgumentNullException(nameof(egonAddressNumberId));
                    return GetAddressCoverageData_Fastweb_FtthGpon(egonAddressNumberId.Value, resolveAddress);

                case FiberServiceConnectionType.FastwebFtthVulaTi:
                    if (!egonAddressNumberId.HasValue) throw new ArgumentNullException(nameof(egonAddressNumberId));
                    return GetAddressCoverageData_Fastweb_FtthVulaTi(egonAddressNumberId.Value, resolveAddress);

                case FiberServiceConnectionType.FastwebVdsl:
                    if (!egonAddressNumberId.HasValue) throw new ArgumentNullException(nameof(egonAddressNumberId));
                    return GetAddressCoverageData_Fastweb_Vdsl(egonAddressNumberId.Value, resolveAddress);

                case FiberServiceConnectionType.FastwebVdslVulaTi:
                    if (!egonAddressNumberId.HasValue) throw new ArgumentNullException(nameof(egonAddressNumberId));
                    return GetAddressCoverageData_Fastweb_VdslVulaTi(egonAddressNumberId.Value, resolveAddress);

                default:
                    return null;
            }
        }

        public List<GetAddressNumberAvailabilityResult> GetFiberAddressAvailibility_OpenFiber_Ftth(long? egonAddressNumberId, long? egonAddressId, string civicNumber)
        {
            return connectivityReadDal.Context.GetFiberAddressAvailibility_OF_FTTH(egonAddressId, egonAddressNumberId, civicNumber).Select(address => new GetAddressNumberAvailabilityResult
            {
                IsAvailable = IsOpenFiberFtthEnabled(address.AreaCode) && address.NumDaysSLA.HasValue && deliveryReadModelInterface.IsFiberServicePopPresent(address.POP),
                EgonAddressNumberId = address.EGONAddressNumberId,
                BuildingId = address.BuildingId,
                AreaCode = address.AreaCode,
                IsWhiteArea = IsFiberCoverageWhiteArea(address.AreaCode),
                BuildingHouseNumber = address.AddressNumber,
                BuildingState = IsOpenFiberFtthEnabled(address.AreaCode) ? address.BuildingStateId : null,
                BuildingPop = address.POP,
                BuildingStreet = address.AddressName,
                Provider = FiberServiceProvider.OpenFiber,
                Technology = FiberServiceTechnology.Ftth,
                ConnectionType = FiberServiceConnectionType.OpenFiberFtth,
                ConnectionTypeVariant = IsOpenFiberXgsponEnabled && address.IsXgspon == true && !IsFiberCoverageWhiteArea(address.AreaCode) ? (FiberServiceConnectionTypeVariant?)FiberServiceConnectionTypeVariant.XgsponOfFtth : null
            }).ToList();
        }

        public List<GetAddressNumberAvailabilityResult> GetFiberAddressAvailibility_Fastweb_FtthGpon(long? egonAddressNumberId, long? egonAddressId, string civicNumber)
        {
            return connectivityReadDal.Context.GetFiberAddressAvailibility_FW_FTTHGPON(egonAddressId, egonAddressNumberId, civicNumber).Select(address => new GetAddressNumberAvailabilityResult
            {
                IsAvailable = true,
                EgonAddressNumberId = address.EGONAddressNumberId,
                BuildingId = address.EGONAddressNumberId?.ToString(),
                AreaCode = "AB",
                IsWhiteArea = false,
                BuildingHouseNumber = address.AddressNumber,
                BuildingState = null,
                BuildingPop = null,
                BuildingStreet = address.AddressName,
                Provider = FiberServiceProvider.Fastweb,
                Technology = FiberServiceTechnology.Ftth,
                ConnectionType = FiberServiceConnectionType.FastwebFtthGpon,
                ConnectionTypeVariant = null
            }).ToList();
        }

        public List<GetAddressNumberAvailabilityResult> GetFiberAddressAvailibility_Fastweb_FtthVulaTi(long? egonAddressNumberId, long? egonAddressId, string civicNumber)
        {
            return connectivityReadDal.Context.GetFiberAddressAvailibility_FW_FTTHVULATI(egonAddressId, egonAddressNumberId, civicNumber).Select(address => new GetAddressNumberAvailabilityResult
            {
                IsAvailable = true,
                EgonAddressNumberId = address.EGONAddressNumberId,
                BuildingId = address.EGONAddressNumberId?.ToString(),
                AreaCode = "AB",
                IsWhiteArea = false,
                BuildingHouseNumber = address.AddressNumber,
                BuildingState = null,
                BuildingPop = null,
                BuildingStreet = address.AddressName,
                Provider = FiberServiceProvider.Fastweb,
                Technology = FiberServiceTechnology.Ftth,
                ConnectionType = FiberServiceConnectionType.FastwebFtthVulaTi,
                ConnectionTypeVariant = null
            }).ToList();
        }

        public List<GetAddressNumberAvailabilityResult> GetFiberAddressAvailibility_Fastweb_Vdsl(long? egonAddressNumberId, long? egonAddressId, string civicNumber)
        {
            Func<string, FiberServiceConnectionTypeVariant?> mapConnectionTypeVariant = code =>
            {
                switch (code?.Trim().ToUpperInvariant())
                {
                    case "VDSL":
                        return FiberServiceConnectionTypeVariant.VdslFwFtts;

                    case "EVDSL":
                        return FiberServiceConnectionTypeVariant.EnhancedVdslFwFtts;

                    default:
                        return null;
                }
            };

            return connectivityReadDal.Context.GetFiberAddressAvailibility_FW_FTTS(egonAddressId, egonAddressNumberId, civicNumber).Select(coverageData => new GetAddressNumberAvailabilityResult
            {
                IsAvailable = true,
                EgonAddressNumberId = coverageData.EGONAddressNumberId,
                BuildingId = coverageData.EGONAddressNumberId?.ToString(),
                AreaCode = "AB",
                IsWhiteArea = false,
                BuildingHouseNumber = coverageData.AddressNumber,
                BuildingState = null,
                BuildingPop = null,
                BuildingStreet = coverageData.AddressName,
                Provider = FiberServiceProvider.Fastweb,
                Technology = FiberServiceTechnology.Fttc,
                ConnectionType = FiberServiceConnectionType.FastwebVdsl,
                ConnectionTypeVariant = mapConnectionTypeVariant(coverageData.Type)
            }).ToList();
        }

        public List<GetAddressNumberAvailabilityResult> GetFiberAddressAvailibility_Fastweb_VdslVulaTi(long? egonAddressNumberId, long? egonAddressId, string civicNumber)
        {
            Func<string, FiberServiceConnectionTypeVariant?> mapConnectionTypeVariant = code =>
            {
                switch (code?.Trim().ToUpperInvariant())
                {
                    case "VDSL":
                        return FiberServiceConnectionTypeVariant.VdslFwVula;

                    case "EVDSL":
                        return FiberServiceConnectionTypeVariant.EnhancedVdslFwVula;

                    default:
                        return null;
                }
            };

            return connectivityReadDal.Context.GetFiberAddressAvailibility_FW_FTTCVULA(egonAddressId, egonAddressNumberId, civicNumber).Select(coverageData => new GetAddressNumberAvailabilityResult
            {
                IsAvailable = true,
                EgonAddressNumberId = coverageData.EGONAddressNumberId,
                BuildingId = coverageData.EGONAddressNumberId?.ToString(),
                AreaCode = "AB",
                IsWhiteArea = false,
                BuildingHouseNumber = coverageData.AddressNumber,
                BuildingState = null,
                BuildingPop = null,
                BuildingStreet = coverageData.AddressName,
                Provider = FiberServiceProvider.Fastweb,
                Technology = FiberServiceTechnology.Fttc,
                ConnectionType = FiberServiceConnectionType.FastwebVdslVulaTi,
                ConnectionTypeVariant = mapConnectionTypeVariant(coverageData.Type)
             }).ToList();
        }

        public ConnectivityAddressCoverageData GetAddressCoverageData_OpenFiber_Ftth(long? egonAddressNumberId, string buildingId, bool resolveAddress = false)
        {
            return connectivityReadDal.Context.GetFiberCompleteAddress_OF_FTTH(egonAddressNumberId, buildingId).Select(data => new ConnectivityAddressCoverageData
            {
                EgonAddressNumberId = data.EGONAddressNumberId,
                BuildingId = data.BuildingId,
                NumDaysSla = IsOpenFiberFtthEnabled(data.AreaCode) ?  data.NumDaysSLA : null,
                AreaCode = data.AreaCode,
                IsWhiteArea = IsFiberCoverageWhiteArea(data.AreaCode),
                Pop = data.POP,
                ProvinceCode = data.POP?.Length >= 2 ? data.POP.Substring(0, 2) : null,
                Provider = FiberServiceProvider.OpenFiber,
                Technology = FiberServiceTechnology.Ftth,
                ConnectionType = FiberServiceConnectionType.OpenFiberFtth,
                ConnectionTypeVariant = IsOpenFiberXgsponEnabled && data.IsXgspon == true && !IsFiberCoverageWhiteArea(data.AreaCode) ? (FiberServiceConnectionTypeVariant?)FiberServiceConnectionTypeVariant.XgsponOfFtth : null,

                Address = resolveAddress ? new ConnectivityAddressCoverageData.AddressData
                {
                    CityName = data.IstatCityId.HasValue ? (GetResolvedCityName(data.IstatCityId.Value, stripAccents: true) ?? data.IstatCityId.ToString()).ToUpperInvariant() : null,
                    StreetName = $"{data.AddressPlaceName} {data.AddressName}",
                    HouseNumber = data.AddressNumber,
                    ProvinceCode = data.POP?.Length >= 2 ? data.POP.Substring(0, 2) : null
                } : null
            }).FirstOrDefault();
        }

        public ConnectivityAddressCoverageData GetAddressCoverageData_Fastweb_FtthGpon(long egonAddressNumberId, bool resolveAddress = false)
        {
            return connectivityReadDal.Context.GetFiberCompleteAddress_FW_FTTHGPON(egonAddressNumberId).Select(data => new ConnectivityAddressCoverageData
            {
                EgonAddressNumberId = egonAddressNumberId,
                BuildingId = egonAddressNumberId.ToString(),
                NumDaysSla = 0,
                AreaCode = "AB",
                IsWhiteArea = false,
                Pop = null,
                ProvinceCode = data.AddressProvince,
                Provider = FiberServiceProvider.Fastweb,
                Technology = FiberServiceTechnology.Ftth,
                ConnectionType = FiberServiceConnectionType.FastwebFtthGpon,
                ConnectionTypeVariant = null,

                Address = resolveAddress ? new ConnectivityAddressCoverageData.AddressData
                {
                    CityName = data.AddressCityName,
                    StreetName = $"{data.AddressPlaceName} {data.AddressName}",
                    HouseNumber = data.AddressNumber,
                    ProvinceCode = data.AddressProvince
                } : null
            }).FirstOrDefault();
        }

        public ConnectivityAddressCoverageData GetAddressCoverageData_Fastweb_FtthVulaTi(long egonAddressNumberId, bool resolveAddress = false)
        {
            return connectivityReadDal.Context.GetFiberCompleteAddress_FW_FTTHVULATI(egonAddressNumberId).Select(data => new ConnectivityAddressCoverageData
            {
                EgonAddressNumberId = egonAddressNumberId,
                BuildingId = egonAddressNumberId.ToString(),
                NumDaysSla = 0,
                AreaCode = "AB",
                IsWhiteArea = false,
                Pop = null,
                ProvinceCode = data.AddressProvince,
                Provider = FiberServiceProvider.Fastweb,
                Technology = FiberServiceTechnology.Ftth,
                ConnectionType = FiberServiceConnectionType.FastwebFtthVulaTi,
                ConnectionTypeVariant = null,

                Address = resolveAddress ? new ConnectivityAddressCoverageData.AddressData
                {
                    CityName = data.AddressCityName,
                    StreetName = $"{data.AddressPlaceName} {data.AddressName}",
                    HouseNumber = data.AddressNumber,
                    ProvinceCode = data.AddressProvince
                } : null
            }).FirstOrDefault();
        }

        public ConnectivityAddressCoverageData GetAddressCoverageData_Fastweb_Vdsl(long egonAddressNumberId, bool resolveAddress = false)
        {
            Func<string, FiberServiceConnectionTypeVariant?> mapConnectionTypeVariant = code =>
            {
                switch (code?.Trim().ToUpperInvariant())
                {
                    case "VDSL":
                        return FiberServiceConnectionTypeVariant.VdslFwFtts;

                    case "EVDSL":
                        return FiberServiceConnectionTypeVariant.EnhancedVdslFwFtts;

                    default:
                        return null;
                }
            };

            return connectivityReadDal.Context.GetFiberCompleteAddress_FW_FTTS(egonAddressNumberId).Select(data => new ConnectivityAddressCoverageData
            {
                EgonAddressNumberId = egonAddressNumberId,
                BuildingId = egonAddressNumberId.ToString(),
                NumDaysSla = 0,
                AreaCode = "AB",
                IsWhiteArea = false,
                Pop = null,
                ProvinceCode = data.AddressProvince,
                Provider = FiberServiceProvider.Fastweb,
                Technology = FiberServiceTechnology.Fttc,
                ConnectionType = FiberServiceConnectionType.FastwebVdsl,
                ConnectionTypeVariant = mapConnectionTypeVariant(data.Type),
                EstimatedDownloadMbps = data.EstDownloadMbps.Value,
                EstimatedUploadMbps = data.EstUploadMbps.Value,

                Address = resolveAddress ? new ConnectivityAddressCoverageData.AddressData
                {
                    CityName = data.AddressCityName,
                    StreetName = $"{data.AddressPlaceName} {data.AddressName}",
                    HouseNumber = data.AddressNumber,
                    ProvinceCode = data.AddressProvince
                } : null
            }).FirstOrDefault();
        }

        public ConnectivityAddressCoverageData GetAddressCoverageData_Fastweb_VdslVulaTi(long egonAddressNumberId, bool resolveAddress = false)
        {
            Func<string, FiberServiceConnectionTypeVariant?> mapConnectionTypeVariant = code =>
            {
                switch (code?.Trim().ToUpperInvariant())
                {
                    case "VDSL":
                        return FiberServiceConnectionTypeVariant.VdslFwVula;

                    case "EVDSL":
                        return FiberServiceConnectionTypeVariant.EnhancedVdslFwVula;

                    default:
                        return null;
                }
            };

            return connectivityReadDal.Context.GetFiberCompleteAddress_FW_FTTCVULA(egonAddressNumberId).Select(data => new ConnectivityAddressCoverageData
            {
                EgonAddressNumberId = egonAddressNumberId,
                BuildingId = egonAddressNumberId.ToString(),
                NumDaysSla = 0,
                AreaCode = "AB",
                IsWhiteArea = false,
                Pop = null,
                ProvinceCode = data.AddressProvince,
                Provider = FiberServiceProvider.Fastweb,
                Technology = FiberServiceTechnology.Fttc,
                ConnectionType = FiberServiceConnectionType.FastwebVdslVulaTi,
                ConnectionTypeVariant = mapConnectionTypeVariant(data.Type),
                EstimatedDownloadMbps = data.EstDownloadMbps.Value,
                EstimatedUploadMbps = data.EstUploadMbps.Value,

                Address = resolveAddress ? new ConnectivityAddressCoverageData.AddressData
                {
                    CityName = data.AddressCityName,
                    StreetName = $"{data.AddressPlaceName} {data.AddressName}",
                    HouseNumber = data.AddressNumber,
                    ProvinceCode = data.AddressProvince
                } : null
            }).FirstOrDefault();
        }

        public List<CoverageTypeInfo> GetCoverageTypes()
        {
            return connectivityReadDal.Context.GetCoverageTypes().Select(coverageType =>
            {
                CoverageTypeInfo coverageTypeInfo;

                switch (coverageType.Code)
                {
                    case "OF_FTTH":
                        coverageTypeInfo = new CoverageTypeInfo
                        {
                            ConnectionType = FiberServiceConnectionType.OpenFiberFtth,
                            Technology = FiberServiceTechnology.Ftth,
                            Provider = FiberServiceProvider.OpenFiber
                        };
                        break;

                    case "FW_FTTH_GPON":
                        coverageTypeInfo = new CoverageTypeInfo
                        {
                            ConnectionType = FiberServiceConnectionType.FastwebFtthGpon,
                            Technology = FiberServiceTechnology.Ftth,
                            Provider = FiberServiceProvider.Fastweb
                        };
                        break;

                    case "FW_FTTH_VULA_TI":
                        coverageTypeInfo = new CoverageTypeInfo
                        {
                            ConnectionType = FiberServiceConnectionType.FastwebFtthVulaTi,
                            Technology = FiberServiceTechnology.Ftth,
                            Provider = FiberServiceProvider.Fastweb
                        };
                        break;

                    case "FW_FTTS":
                        coverageTypeInfo = new CoverageTypeInfo
                        {
                            ConnectionType = FiberServiceConnectionType.FastwebVdsl,
                            Technology = FiberServiceTechnology.Fttc,
                            Provider = FiberServiceProvider.Fastweb
                        };
                        break;

                    case "FW_FTTC_VULA":
                        coverageTypeInfo = new CoverageTypeInfo
                        {
                            ConnectionType = FiberServiceConnectionType.FastwebVdslVulaTi,
                            Technology = FiberServiceTechnology.Fttc,
                            Provider = FiberServiceProvider.Fastweb
                        };
                        break;

                    default:
                        return null;
                }

                if (coverageTypeInfo != null)
                {
                    coverageTypeInfo.Priority = coverageType.Priority;
                    coverageTypeInfo.Enabled = coverageType.Enabled;
                    coverageTypeInfo.CoverageNotificationEnabled = coverageType.CoverageNotificationEnabled;
                }

                return coverageTypeInfo;

            }).Where(connType => connType != null).ToList();
        }

        public ConnectivityService GetConnectivityServiceDetail(ConnectivityType connectivityType, int serviceId)
        {
            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var result = new ConnectivityService();

            if (connectivityType == ConnectivityType.ADSL)
            {
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                var adslService = technoServReadModelInterface.GetADSLService(serviceId);

                if (adslService != null)
                {
                    var priceListCode = commReadModelInterface.GetPriceListValidInDate("Aruba", "CONNECTIVITY", adslService.FirstOrderDate.Value);

                    result.ConnectivityType = ConnectivityType.ADSL;
                    result.ServiceId = serviceId;
                    result.ExpireDate = adslService.ExpireDate;
                    result.ActivationAddress = adslService.ActivationAddress;
                    result.ActivationAddressNumber = adslService.ActivationAddressNumber;
                    result.ActivationCity = adslService.ActivationCity;
                    result.ActivationBuildingId = adslService.ActivationBuildingId;
                    result.PriceListCode = priceListCode != null ? priceListCode.PriceListCode : null;
                    result.MonthToExpire = adslService.ExpireDate.HasValue ? GetMissingMonthsToExpirationDate(adslService.ExpireDate.Value, DateTime.Now) : (int?)null;
                    result.MigrationCode = adslService.MigrationCode;

                    var productCodesServiceTypeMapping = commReadModelInterface.GetProductTechnorailMappingProductsByArticleIds(new List<string>() { adslService.ServiceArticleId.ToString() }).FirstOrDefault();
                    if (productCodesServiceTypeMapping != null)
                    {
                        result.ProductCode = productCodesServiceTypeMapping.ProductCode;
                    }
                    else
                    {
                        result.RenewAsIs = true;
                    }

                    if (adslService.LastOrderId.HasValue)
                    {
                        var lastOrderItems = technoCommReadModelInterface.GetOrderItemsByOrderID(adslService.LastOrderId.Value);

                        if (lastOrderItems != null && lastOrderItems.Any())
                        {
                            result.Components = new List<ConnectivityServiceComponents>();

                            foreach (var lastOrderItem in lastOrderItems)
                            {
                                var productCodesMapping = commReadModelInterface.GetProductTechnorailMappingProductsByArticleIds(new List<string>() { lastOrderItem.ArticleID.ToString() }).FirstOrDefault();
                                string productCode = null;
                                if (productCodesMapping != null)
                                {
                                    productCode = productCodesMapping.ProductCode;
                                }

                                result.Components.Add(new ConnectivityServiceComponents()
                                {
                                    ArticleId = lastOrderItem.ArticleID,
                                    ProductCode = productCode,
                                    Description = lastOrderItem.Description,
                                    FuturePrice = lastOrderItem.FuturePrice,
                                    Price = lastOrderItem.Price ?? 0
                                });
                            }
                        }
                    }
                }
            }
            else if (connectivityType == ConnectivityType.Fiber)
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
                if (fiberService != null)
                {
                    result.ConnectivityType = ConnectivityType.Fiber;
                    result.ServiceId = serviceId;
                    result.ProductCode = fiberService.FiberServiceTypeCode;
                    result.ExpireDate = fiberService.ExpiresOnUtc;
                    result.ActivationAddress = fiberService.ActivationAddress;
                    result.ActivationAddressNumber = fiberService.ActivationAddressNumber;
                    result.ActivationCity = fiberService.ActivationCity;
                    result.ActivationBuildingId = fiberService.ActivationBuildingId;
                    result.PriceListCode = fiberService.PriceListCode;
                    result.MonthToExpire = fiberService.ExpiresOnUtc.HasValue ? GetMissingMonthsToExpirationDate(fiberService.ExpiresOnUtc.Value, DateTime.Now) : (int?)null;
                    result.MigrationCode = fiberService.MigrationCode;
                    if (fiberService.LastOrderId.HasValue)
                    {
                        var lastOrderItems = technoCommReadModelInterface.GetOrderItemsByOrderID(fiberService.LastOrderId.Value);

                        if (lastOrderItems != null && lastOrderItems.Any())
                        {
                            result.Components = new List<ConnectivityServiceComponents>();

                            foreach (var lastOrderItem in lastOrderItems)
                            {
                                var productCodesMapping = commReadModelInterface.GetProductTechnorailMappingProductsByArticleIds(new List<string>() { lastOrderItem.ArticleID.ToString() }).FirstOrDefault();
                                string productCode = null;
                                if (productCodesMapping != null)
                                {
                                    productCode = productCodesMapping.ProductCode;
                                }

                                result.Components.Add(new ConnectivityServiceComponents()
                                {
                                    ArticleId = lastOrderItem.ArticleID,
                                    ProductCode = productCode,
                                    Description = lastOrderItem.Description,
                                    FuturePrice = lastOrderItem.FuturePrice,
                                    Price = lastOrderItem.Price ?? 0
                                });
                            }
                        }
                    }
                }
            }

            return result;
        }

        public List<CustomerConnectivityService> GetCustomerFiberServices(int idLogin, string connectivityStatusIds)
        {
            var deliveryDal = new ArubaDeliveryFullDAL();
            var technorailDal = new ArubaTechnorailDAL();

            var services = deliveryDal.Context.CustomerGetFiberServices(idLogin, connectivityStatusIds)
                .Select(service => new CustomerConnectivityService
                {
                    ServiceId = service.ServiceId,
                    ServiceStatus = (ConnectivityServiceStatus)service.ServiceStatusId,
                    ActivationAddress = new CustomerConnectivityActivationAddress
                    {
                        City = service.City,
                        Address = service.Address,
                        AddressNumber = service.AddressNumber,
                        ZipCode = service.ZipCode,
                        ProvinceCode = service.ProvinceCode
                    },
                    IdentificationCode = service.IdentificationCode,
                    ServiceType = ServiceTypes.Fiber,
                    FiberServiceType = (FiberServiceType)service.FiberServiceTypeId,
                    ServiceTypeCode = service.Code,
                    IsMise = service.IsMise,
                    ExpireDate = service.ExpiresOnUtc,
                    LoginId = service.LoginId ?? 0,
                    ActivationAppointmentDate = service.ActivationAppointmentDate,
                    FiberServiceActivationAppointmentStatus = (FiberServiceActivationAppointmentStatus)service.FiberServiceActivationAppointmentStatusId,
                    FiberServiceActivationType = (FiberServiceActivationType)service.FiberServiceActivationTypeId,
                    RouterTypeCode = service.RouterTypeCode,
                    ProviderDeviceCode = service.ProviderDeviceCode,
                    PhoneNumber = service.PhoneNumber,
                    FirstName = service.FirstName,
                    LastName = service.LastName,
                    DeactivationRequestedOnUtc = service.DeactivationRequestedOnUtc,
                    DocumentStatus = (CustomerDocumentValidationStatus?)service.DocumentStatus,
                    DocumentMiseStatus = (CustomerDocumentMISEStatus?)service.DocumentMISEStatus
                })
                .ToList();
            if (services.Count > 0)
            {
                List<List<CustomerConnectivityService>> serviceParts = services
                    .Select((x, i) => new { Index = i, Value = x })
                    .GroupBy(x => x.Index / 20)
                    .Select(x => x.Select(v => v.Value).ToList())
                    .ToList();

                Dictionary<int, CustomerConnectivityService> dictService = services
                            .GroupBy(x => x.ServiceId)
                            .ToDictionary(x => x.Key, x => x.ToList().First());

                serviceParts.ForEach(servicePart =>
                {
                    var serviceIds = string.Join(",", servicePart.Select(item => item.ServiceId.ToString()).ToArray());

                    var servicesInfo = technorailDal.ArubaTechnorailContext.USP_GetOrdersForFiber(null, UserContext.UserName, null, $"{serviceIds}", null)
                            .Where(s => s.Status == 1)
                            .ToList();

                    servicesInfo.ForEach(serviceInfo =>
                    {
                        var fiberDetails = dictService[serviceInfo.IDService.Value];
                        dictService[serviceInfo.IDService.Value].UnpaidOrder = new OrderInfo
                        {
                            CustomerCode = "ARUBA",
                            InsertedOnUtc = serviceInfo.DataOrdine,
                            OrderCode = serviceInfo.IDOrdine.ToString(),
                            Status = (OrderStatus)serviceInfo.Status,
                            TotalPriceBeforeVat = serviceInfo.TotalCosto.Value,
                            TotalPriceWithVat = serviceInfo.TotalCostWithVat.Value,
                            CurrencyCode = "EUR",
                            ServiceType = (int)ServiceTypes.Fiber,
                            ServiceId = serviceInfo.IDService,
                            AssociatedServiceStatus = (int)fiberDetails.ServiceStatus,
                            //Allow FIBER MISE order payemnt only if  fiber status is Active or Suspended and DocumentMISEStatus is ProcessCompleted
                            IsPaymentDisabled = fiberDetails.IsMise
                                && !((fiberDetails.ServiceStatus == ConnectivityServiceStatus.Active || fiberDetails.ServiceStatus == ConnectivityServiceStatus.Suspended) && fiberDetails.DocumentMiseStatus == CustomerDocumentMISEStatus.ProcessCompleted)
                        };

                        dictService[serviceInfo.IDService.Value].AutoRenewEnabled = serviceInfo.IsAutoRecharged ?? false;
                    });

                });

                services.ForEach(fiberService =>
                {
                    if (fiberService.ServiceStatus == ConnectivityServiceStatus.ActivationSuspended)
                    {
                        FiberServiceOperation lastSuspensionOperation = deliveryReadModelInterface
                            .GetFiberServiceOperations(fiberService.ServiceId, null, Business.DTO.Enums.FiberServiceEventType.ActivationSuspended, null, "RequestDateUtc", "DESC", 1, 1)
                            .Operations
                            .FirstOrDefault();

                        if (lastSuspensionOperation != null && FiberServiceOperationConsts.CustomerSupportedResponseReasonCode.Contains(lastSuspensionOperation.RequestReasonCode?.ToUpper()))
                        {
                            fiberService.StatusReasonCode = lastSuspensionOperation.RequestReasonCode;
                        }
                    }
                });
            }

            return services;
        }

        public List<CustomerConnectivityService> GetCustomerADSLServices(string login)
        {
            var technorailDal = new ArubaTechnorailDAL();

            var result = technorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(login).SingleOrDefault();
            if (result == null)
                throw new Exception(String.Format("Login {0} not found", login));

            var idLogin = result.Value;

            var services = technorailDal.ArubaTechnorailContext.USP_Customer_Adsl_GetServices(idLogin)
                .Select(service => new CustomerConnectivityService
                {
                    ServiceId = service.ServiceId,
                    ServiceStatus = (ConnectivityServiceStatus)service.ServiceStatusId,
                    ServiceTypeCode = "ADSL",
                    ActivationAddress = new CustomerConnectivityActivationAddress
                    {
                        City = service.City,
                        Address = service.Address,
                        AddressNumber = service.AddressNumber,
                        ZipCode = service.ZipCode,
                        ProvinceCode = service.ProvinceCode
                    },
                    ServiceType = ServiceTypes.ADSL,
                    ExpireDate = service.ExpiresOnUtc,
                    LoginId = service.LoginId ?? 0,
                    UnpaidOrder = !service.OrderId.HasValue ? null : new OrderInfo
                    {
                        CustomerCode = "ARUBA",
                        InsertedOnUtc = service.OrderDate,
                        OrderCode = service.OrderId.ToString(),
                        Status = (OrderStatus)service.OrderStatus,
                        TotalPriceBeforeVat = service.TotalCost.Value,
                        TotalPriceWithVat = service.TotalCostWithVat.Value,
                        CurrencyCode = "EUR",
                        ServiceType = (int)ServiceTypes.ADSL,
                        ServiceId = service.ServiceId
                    },
                    AutoRenewEnabled = service.AutoRenewEnabled ?? false
                })
                .ToList();
            return services;
        }

        public CustomerConnectivityServiceDetails GetFiberService(string login, int serviceId, string ipAddress)
        {
            var deliveryDal = new ArubaDeliveryFullDAL();
            var technorailDal = new ArubaTechnorailDAL();
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            CustomerConnectivityServiceDetails fiberService = null;

            var loginId = technorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(login)
                    .SingleOrDefault();


            var service = deliveryDal.Context.CustomerGetFiberService(serviceId).SingleOrDefault();
            if (service == null)
                return fiberService;

            if (service.LoginId != loginId)
                throw new UnauthorizedAccessException();

            fiberService = new CustomerConnectivityServiceDetails
            {
                ServiceId = service.ServiceId,
                ServiceStatus = (ConnectivityServiceStatus)service.ServiceStatusId,
                ActivationAddress = new CustomerConnectivityActivationAddress
                {
                    City = service.City,
                    Address = service.Address,
                    AddressNumber = service.AddressNumber,
                    ZipCode = service.ZipCode,
                    ProvinceCode = service.ProvinceCode
                },
                ServiceType = ServiceTypes.Fiber,
                FiberServiceType = (FiberServiceType)service.FiberServiceTypeId,
                ServiceTypeCode = service.Code,
                IsMise = service.IsMise,
                IsStaticIpv4Included = service.IsStaticIpv4Included,
                IsCgnatEnabled = service.IsCgnatEnabled,
                BillingRateId = service.BillingRateId,
                IdentificationCode = service.IdentificationCode,
                ActivatedOnUtc = service.ActivatedOnUtc,
                ExpireDate = service.ExpiresOnUtc,
                LoginId = service.LoginId ?? 0,
                ActivationAppointmentDate = service.ActivationAppointmentDate,
                FiberServiceActivationAppointmentStatus = (FiberServiceActivationAppointmentStatus)service.FiberServiceActivationAppointmentStatusId,
                FiberServiceActivationType = (FiberServiceActivationType)service.FiberServiceActivationTypeId,
                RouterTypeCode = service.RouterTypeCode,
                ProviderDeviceCode = service.ProviderDeviceCode,
                AutoRenewFrequency = service.AutoRenewFrequency,
                PhoneNumber = service.PhoneNumber,
                FirstName = service.FirstName,
                LastName = service.LastName,
                PhoneCountryCode = service.PhoneCountryCode,
                Duration = service.Duration,
                DeactivationRequestedOnUtc = service.DeactivationRequestedOnUtc,
                AreaCode = service.AreaCode,
                StaticIPv4ServiceStatus = service.StaticIpv4ServiceStatusId.HasValue ? (ServiceStatuses)service.StaticIpv4ServiceStatusId.Value : ServiceStatuses.NotActive,
                StaticIPv6ServiceStatus = service.StaticIpv6ServiceStatusId.HasValue ? (ServiceStatuses)service.StaticIpv6ServiceStatusId.Value : ServiceStatuses.NotActive,
                Provider = (FiberServiceProvider)service.ProviderId,
                ProviderCode = service.ProviderCode,
                Technology = (FiberServiceTechnology)service.TechnologyId,
                TechnologyCode = service.TechnologyCode,
                ConnectionType = (FiberServiceConnectionType)service.ConnectionTypeId,
                ConnectionTypeCode = service.ConnectionTypeCode,
                MigrationCode = service.MigrationCode,
                ReferralCode = service.ReferralCode,
                DocumentStatus = (CustomerDocumentValidationStatus?)service.DocumentStatus,
                DocumentMiseStatus = (CustomerDocumentMISEStatus?)service.DocumentMISEStatus,
                MaxDownloadMbps = service.MaxDownloadMbps,
                MaxUploadMbps = service.MaxUploadMbps
            };

            if (fiberService != null)
            {
                var serviceIds = string.Join("{0}", fiberService.ServiceId);
                var servicesInfo = technorailDal.ArubaTechnorailContext.USP_Customer_FiberService_GetServices(loginId.Value, serviceIds).ToList();

                var serviceInfo = servicesInfo
                    .FirstOrDefault(si => si.FiberServiceId == fiberService.ServiceId);
                if (serviceInfo != null)
                {
                    fiberService.OrderId = serviceInfo.OrderId;
                    fiberService.OrderDate = serviceInfo.OrderDate;
                    fiberService.OrderStatus = (OrderStatus?)serviceInfo.OrderStatus;
                    fiberService.TotalCost = serviceInfo.TotalCost;
                    fiberService.TotalCostWithVat = serviceInfo.TotalCostWithVat;
                    fiberService.AutoRenewEnabled = serviceInfo.AutoRenewEnabled ?? false;
                    if (serviceInfo.DeviceId != null && serviceInfo.DeviceType != null)
                    {
                        fiberService.PaymentDevice = technoServReadModelInterface.GetCustomerPaymentDevice(UserContext.CompanyID, login, ipAddress, serviceInfo.DeviceId.Value, (DeviceType)serviceInfo.DeviceType.Value);
                    }
                }

                if (fiberService.ServiceStatus == ConnectivityServiceStatus.ActivationSuspended)
                {
                    FiberServiceOperation lastSuspensionOperation = deliveryReadModelInterface
                        .GetFiberServiceOperations(serviceId, null, Business.DTO.Enums.FiberServiceEventType.ActivationSuspended, null, "RequestDateUtc", "DESC", 1, 1)
                        .Operations
                        .FirstOrDefault();

                    if (lastSuspensionOperation != null && FiberServiceOperationConsts.CustomerSupportedResponseReasonCode.Contains(lastSuspensionOperation.RequestReasonCode?.ToUpper()))
                    {
                        fiberService.StatusReasonCode = lastSuspensionOperation.RequestReasonCode;
                    }
                }

                var fiberOrders = technoServReadModelInterface.GetFiberServiceOrders(fiberService.ServiceId, UserContext.UserName, null, $"{fiberService.ServiceId}");
                fiberService.UnpaidAutoRenewOrderId = fiberOrders.Where(s => s.Status == 1 && s.IsAutoRecharged == true)
                        .Select(s => s.IDOrdine)
                        .FirstOrDefault();
                fiberService.UnpaidOrderId = fiberOrders.Where(s => s.Status == 1)
                        .Select(s => s.IDOrdine)
                        .FirstOrDefault();

                if (fiberService.StaticIPv4ServiceStatus != ServiceStatuses.NotActive || fiberService.StaticIPv6ServiceStatus != ServiceStatuses.NotActive)
                {
                    var ipAddresses = deliveryReadModelInterface.GetFiberServiceIpAddresses(service.ServiceId);
                    fiberService.StaticIPv4Address = ipAddresses.SingleOrDefault(ip => ip.AddressType == FiberServiceIpAddressType.Ipv4)?.Address;
                    fiberService.StaticIPv6Address = ipAddresses.SingleOrDefault(ip => ip.AddressType == FiberServiceIpAddressType.Ipv6)?.Address;
                }

                fiberService.HasSddProcessedPayment = fiberOrders.Exists(o => (OrderStatus)o.Status == OrderStatus.SddInProgress);

                fiberService.LastProcessedPaymentWithDifferentDeviceOnUtc = fiberOrders
                    .Where(o => (OrderStatus)o.Status == OrderStatus.SddInProgress && fiberService.PaymentDevice != null &&
                                       (fiberService.PaymentDevice.DeviceType != DeviceType.Sdd || fiberService.PaymentDevice.ID != o.MandateId))
                    .OrderByDescending(o => o.IDOrdine)
                    .Select(o => o.DataOrdine)
                    .FirstOrDefault();
            }

            return fiberService;
        }

        public CustomerConnectivityServiceDetails GetCustomerADSLService(string login, int serviceId, string ipAddress)
        {
            var technorailDal = new ArubaTechnorailDAL();
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            var loginId = technorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(login)
                    .SingleOrDefault();

            var service = technorailDal.ArubaTechnorailContext.USP_Customer_Adsl_GetServiceDetail(serviceId).FirstOrDefault();

            if (service == null || !service.LoginId.HasValue || service.LoginId.Value != loginId)
                throw new UnauthorizedAccessException();

            var serviceDetails = new CustomerConnectivityServiceDetails
            {
                ServiceId = service.ServiceId,
                ServiceStatus = (ConnectivityServiceStatus)service.ServiceStatusId,
                ServiceTypeCode = "ADSL",
                PhoneNumber = service.PhoneNumber,
                ActivationAddress = new CustomerConnectivityActivationAddress
                {
                    City = service.City,
                    Address = service.Address,
                    AddressNumber = service.AddressNumber,
                    ZipCode = service.ZipCode,
                    ProvinceCode = service.ProvinceCode
                },
                ServiceType = ServiceTypes.ADSL,
                ExpireDate = service.ExpiresOnUtc,
                LoginId = service.LoginId ?? 0,
                OrderId = service.OrderId,
                OrderDate = service.OrderDate,
                OrderStatus = (OrderStatus?)service.OrderStatus,
                TotalCost = service.TotalCost,
                TotalCostWithVat = service.TotalCostWithVat,
                AutoRenewEnabled = service.AutoRenewEnabled ?? false,
                AutoRenewFrequency = service.AutoRenewFrequency,
                Duration = service.Duration ?? 0
            };

            if (service.DeviceId != null && service.DeviceType != null)
            {
                serviceDetails.PaymentDevice = technoServReadModelInterface.GetCustomerPaymentDevice(UserContext.CompanyID, login, ipAddress, service.DeviceId.Value, (DeviceType)service.DeviceType.Value);
            }

            return serviceDetails;
        }

        public bool CheckADSLLoginAvailability(int loginId)
        {
            var technorailDal = new ArubaTechnorailDAL();

            return technorailDal.ArubaTechnorailContext.USP_Adsl_CheckLoginAvailability(loginId).Single().Value;
        }

        public FiberPopInCoverageResult GetFiberPopsInCoverage()
        {
            var result = new FiberPopInCoverageResult();

            result.Pops = connectivityReadDal.Context.GetFiberPopsInCoverage().Select(pop => pop).ToList();

            return result;
        }

        private string GetResolvedCityName(int istatNumber, bool stripAccents = false)
        {
            if (istatNumber <= 0) return null;

            string istatCode = istatNumber.ToString().Trim();
            if (istatCode.Length > 10) return null;

            string normalizedIstatCode = istatCode.PadLeft(10, '0');

            FiberIstatCodeCityToResolve resolvedCity = technoCommReadModelInterface.GetFiberIstatCodeCitiesToResolve(istatCode)
                .Where(city => !string.IsNullOrWhiteSpace(city.IstatCode) && city.IstatCode.Length <= normalizedIstatCode.Length && city.IstatCode.Trim().PadLeft(normalizedIstatCode.Length, '0') == normalizedIstatCode)
                .OrderBy(city => city.IsObsolete)
                .FirstOrDefault();

            string resolvedCityName = resolvedCity?.CityName;

            if (resolvedCityName != null && stripAccents)
            {
                resolvedCityName = resolvedCityName
                    .Replace("À", "A'")
                    .Replace("à", "a'")
                    .Replace("È", "E'")
                    .Replace("è", "e'")
                    .Replace("É", "E'")
                    .Replace("é", "e'")
                    .Replace("Ì", "I'")
                    .Replace("ì", "i'")
                    .Replace("Ò", "O'")
                    .Replace("ò", "o'")
                    .Replace("Ù", "U'")
                    .Replace("ù", "u'");
            }

            return resolvedCityName;
        }

        private int GetMissingMonthsToExpirationDate(DateTime expirationDate, DateTime upgradeDate, int renewalTheresold = 1)
        {
            int missingMonths = 0;

            var dayToExpiring = (double)expirationDate.Subtract(DateTime.UtcNow.Date).TotalDays;
            if (dayToExpiring > 0)
            {
                if (dayToExpiring > renewalTheresold)
                {
                    double missingMonthDbl = dayToExpiring / 30;
                    if (missingMonthDbl - ((int)missingMonthDbl) <= 0.5)
                    {
                        missingMonths = (int)missingMonthDbl;
                    }
                    else
                    {
                        missingMonths = (int)missingMonthDbl + 1;
                    }
                }
            }

            return missingMonths;
        }

        private static bool IsFiberCoverageWhiteArea(string areaCode)
        {
            if (string.IsNullOrWhiteSpace(areaCode)) return false;

            return (ConfigurationManager.AppSettings.Get("Fiber.CoverageWhiteAreas") ?? string.Empty)
                .Split(';')
                .Select(entry => entry.Trim())
                .Where(entry => !string.IsNullOrEmpty(entry))
                .Contains(areaCode, StringComparer.InvariantCultureIgnoreCase);
        }
    }
}