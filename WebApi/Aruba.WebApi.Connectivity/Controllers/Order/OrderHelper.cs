using Aruba.Interfaces.Common;
using Aruba.Interfaces.Connectivity;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers
{
    public class OrderHelper
    {
        private static readonly string RootProductCode_ADSL = ConfigurationManager.AppSettings["ADSL.RootProductCategoryCode"];
        private static readonly string RootProductCode_Fiber = ConfigurationManager.AppSettings["Fiber.RootProductCategoryCode"];
        private static readonly string CurrentPriceListCode = ConfigurationManager.AppSettings["Connectivity.Catalog.PriceListCode"]; // null means that the latest pricelist will be used

        private readonly UserContext userContext;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private ReadModel.Catalog connectivityCatalog;
        private DTO.Enums.FiberServiceOrderSource orderSource;
        private int ownerLoginId;
        private int ownerCustomerId;

        private OrderHelper(UserContext userContext)
        {
            this.userContext = userContext;
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);
        }

        private void InitializeCatalog()
        {
            var commReadModelInterface = new COMM_ReadModelInterface(userContext);
            connectivityCatalog = commReadModelInterface.GetCatalog(null, "Aruba", "CONNECTIVITY", false, null, CurrentPriceListCode);
        }

        public static OrderHelper ForArubaCart(UserContext userContext)
        {
            var helper = new OrderHelper(userContext)
            {
                orderSource = DTO.Enums.FiberServiceOrderSource.ArubaCart,
                ownerCustomerId = userContext.IDAnagraficaTechnorail.Value,
                ownerLoginId = userContext.IDLoginTechnorail.Value
            };

            helper.InitializeCatalog();

            return helper;
        }

        public static OrderHelper ForPianetaFibraApi(UserContext userContext)
        {
            var helper = new OrderHelper(userContext)
            {
                orderSource = DTO.Enums.FiberServiceOrderSource.PianetaFibraApi
            };

            helper.SetOwnerData(ConfigurationManager.AppSettings.Get("PianetaFibra.ApiOrderLogin"));
            helper.InitializeCatalog();

            return helper;
        }

        public void AdjustPianetaFibraApiOrder(DTO.CustomerOrder customerOrder)
        {
            if (orderSource != DTO.Enums.FiberServiceOrderSource.PianetaFibraApi) return;

            customerOrder.Order.CustomerCode = ownerCustomerId.ToString();
            customerOrder.Order.ContractSignatures = GetLegalContracts(customerOrder.Order).Select(contract => new DTO.LegalContractSignature
            {
                ContractCode = contract.ContractCode,
                Version = contract.Version,
                IsSigned = true
            }).ToList();
        }

        public DTO.ConnectivityOrder MapCustomerOrderToConnectivityOrder(DTO.CustomerOrder order)
        {
            var result = new DTO.ConnectivityOrder
            {
                ServiceId = null,
                CustomerInvoiceIdentity = order.CustomerInvoiceIdentity,
                SelectedPayment = order.SelectedPayment,
                CustomerId = ownerCustomerId,
                LoginId = ownerLoginId,
                ActivationInfo = new DTO.ConnectivityActivationInfo(),
                ContactData = new DTO.ConnectivityContactData(),
                ContractSignatures = order.Order.ContractSignatures,
                AdditionalServiceProductCodes = new List<string>(),
                OneTimeExtraCostProductCodes = new List<string>(),
                RecurringExtraCostProductCodes = new List<string>(),
                ConnectionType = DTO.Enums.FiberServiceConnectionType.Unknown,
                Provider = DTO.Enums.FiberServiceProvider.Unknown,
                Technology = DTO.Enums.FiberServiceTechnology.Unknown,
                PriceListCode = connectivityCatalog.PriceList.PriceListCode,
                VoucherCode = order.Order.VoucherCode,
                OrderSource = orderSource
            };

            DTO.OrderElement rootElement = order.Order.OrderElements.Single(element => element.ParentElementNumber == null);
            ReadModel.BaseCatalogProduct rootProduct = GetCatalogProduct(rootElement.ProductCode);

            if (rootProduct == null || string.IsNullOrWhiteSpace(rootProduct.CategoryCode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_ROOTPRODUCTINVALID.AddPar(rootElement.ProductCode));
            }

            result.ProductCode = rootElement.ProductCode;
            result.Duration = rootElement.Periods;

            //ADSL
            if (rootProduct.CategoryCode == RootProductCode_ADSL)
            {
                result.ConnectivityType = DTO.Enums.ConnectivityType.ADSL;
            }
            //FIBER
            else if (rootProduct.CategoryCode == RootProductCode_Fiber)
            {
                result.ConnectivityType = DTO.Enums.ConnectivityType.Fiber;
                MapFiberOrderElements(order.Order.OrderElements, rootElement, result);
                MapFiberProvisioningParameters(rootElement, result);
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_ROOTPRODUCTINVALID.AddPar(rootElement.ProductCode));
            }

            DTO.ConnectivityActivationInfo activationInfo = result.ActivationInfo;
            if (activationInfo.ActivationType == DTO.Enums.FiberServiceActivationType.Migration)
            {
                if (string.IsNullOrWhiteSpace(activationInfo.MigrationCode))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_MIGRATIONCODENOTVALID.AddPar("code not specified"));
                }

                ReadModel.FiberServiceMigrationCodeInfoResult codeInfo = GetFiberMigrationCodeInfo(activationInfo.MigrationCode);

                if (!codeInfo.IsValid)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_MIGRATIONCODENOTVALID.AddPar(codeInfo.ValidationDetails ?? string.Empty));
                }
                if (codeInfo.Provider == ReadModel.Enums.FiberServiceProvider.Unknown || codeInfo.Provider != (ReadModel.Enums.FiberServiceProvider)result.Provider || codeInfo.Provider != ReadModel.Enums.FiberServiceProvider.OpenFiber)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_MIGRATIONCODENONMIGRABLE);
                }

                activationInfo.MigrationCodeCow = codeInfo.CowCode;
                activationInfo.MigrationCodeCor = codeInfo.CorCode;
                activationInfo.MigrationCodeCos = codeInfo.CosCode;
                activationInfo.MigrationCodeChecksum = codeInfo.Checksum;

                result.ActivationExtraProductCode = null; // no extra activation cost in case of migration
            }

            return result;
        }

        private void MapFiberOrderElements(List<DTO.OrderElement> orderElements, DTO.OrderElement rootElement, DTO.ConnectivityOrder order)
        {
            List<ReadModel.FiberServiceAdditionalServiceTypeInfo> additionalServiceTypes = deliveryReadModelInterface.GetFiberServiceAdditionalServiceTypes();
            List<ReadModel.FiberServiceExtraCostTypeInfo> recurringExtraCostTypes = deliveryReadModelInterface.GetFiberServiceExtraCostTypes().Where(type => type.ApplyDuration != 0).ToList();

            foreach (DTO.OrderElement orderElement in orderElements)
            {
                ReadModel.BaseCatalogProduct catalogProduct = GetCatalogProduct(orderElement.ProductCode);

                string elementCategoryCode = catalogProduct?.CategoryCode;
                if (string.IsNullOrWhiteSpace(elementCategoryCode)) continue;

                switch (elementCategoryCode)
                {
                    case "FIBER_ROUTER":
                        order.RouterProductCode = orderElement.ProductCode;
                        break;

                    case "FIBER":
                        // root product, ignore
                        break;

                    case "FIBER_VOUCHER":
                        MapFiberExtraCost(catalogProduct, order);
                        break;

                    default:
                        if (GetFiberAddonType(catalogProduct) == "FIXED")
                        {
                            MapFiberExtraCost(catalogProduct, order, recurringExtraCostTypes);
                        }
                        else
                        {
                            ReadModel.FiberServiceAdditionalServiceTypeInfo additionalServiceType = additionalServiceTypes.SingleOrDefault(type => type.ProductCode == orderElement.ProductCode);

                            if (additionalServiceType != null)
                            {
                                order.AdditionalServiceProductCodes.Add(additionalServiceType.ProductCode);

                                switch (additionalServiceType.Type)
                                {
                                    case ReadModel.Enums.FiberServiceAdditionalServiceType.Voice:
                                        MapVoiceProvisioningParameters(orderElement, order);
                                        break;

                                    case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                                        order.YoloCyberSecurity = new DTO.FiberYoloCyberSecurityOrder();
                                        MapYoloCyberSecurityProvisioningParameters(rootElement.ProvisioningParameters, order.YoloCyberSecurity);
                                        break;

                                    case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                                        order.YoloHomeAssistance = new DTO.FiberYoloHomeAssistanceOrder();
                                        MapYoloHomeAssistanceProvisioningParameters(rootElement.ProvisioningParameters, order.YoloHomeAssistance);
                                        break;
                                }
                            }
                        }
                        break;
                }
            }
        }

        private void MapFiberExtraCost(ReadModel.BaseCatalogProduct product, DTO.ConnectivityOrder order, List<ReadModel.FiberServiceExtraCostTypeInfo> recurringExtraCostTypes = null)
        {
            bool isActivationCost = product.ProductPricings.Any(pricing => pricing.PricingTypeID == (int)ReadModel.Enums.PricingType.Activation);
            bool isFirstPurchaseCost = product.ProductPricings.Any(pricing => pricing.PricingTypeID == (int)ReadModel.Enums.PricingType.FirstPurchase);
            bool isRenewCost = product.ProductPricings.Any(pricing => pricing.PricingTypeID == (int)ReadModel.Enums.PricingType.Renew);

            if (isActivationCost && !order.OneTimeExtraCostProductCodes.Contains(product.ProductCode))
            {
                order.OneTimeExtraCostProductCodes.Add(product.ProductCode);
            }

            if (isFirstPurchaseCost && isRenewCost && recurringExtraCostTypes?.Any(type => type.ProductCode == product.ProductCode) == true && !order.RecurringExtraCostProductCodes.Contains(product.ProductCode))
            {
                order.RecurringExtraCostProductCodes.Add(product.ProductCode);
            }
        }

        private void MapFiberProvisioningParameters(DTO.OrderElement orderElement, DTO.ConnectivityOrder order)
        {
            List<ReadModel.FiberServiceConnectionTypeInfo> connectionTypes = deliveryReadModelInterface.GetFiberServiceConnectionTypes();
            DTO.ConnectivityActivationInfo activationInfo = order.ActivationInfo;
            DTO.ConnectivityContactData contactData = order.ContactData;

            foreach (DTO.OrderElementProvisioningParameter parameter in orderElement.ProvisioningParameters.Where(pp => !string.IsNullOrWhiteSpace(pp.ParameterValue)))
            {
                switch (parameter.ParameterName)
                {
                    case "ActivationEgonAddressNumberId":
                        long egonAddressNumberId;
                        if (long.TryParse(parameter.ParameterValue, out egonAddressNumberId))
                        {
                            activationInfo.ActivationEgonAddressNumberId = egonAddressNumberId;
                        }
                        break;

                    case "ActivationBuildingId":
                        activationInfo.ActivationBuildingId = parameter.ParameterValue;
                        break;

                    case "ConnectionType":
                        DTO.Enums.FiberServiceConnectionType connectionType;
                        if (Enum.TryParse(parameter.ParameterValue, out connectionType) && Enum.IsDefined(typeof(DTO.Enums.FiberServiceConnectionType), connectionType))
                        {
                            order.ConnectionType = connectionType;

                            ReadModel.FiberServiceConnectionTypeInfo connectionTypeInfo = connectionTypes.SingleOrDefault(connType => (int)connType.Type == (int)connectionType);
                            if (connectionTypeInfo != null)
                            {
                                order.Provider = (DTO.Enums.FiberServiceProvider)connectionTypeInfo.Provider;
                                order.Technology = (DTO.Enums.FiberServiceTechnology)connectionTypeInfo.Technology;
                            }
                        }
                        break;

                    case "ActivationCity":
                        activationInfo.ActivationCity = parameter.ParameterValue;
                        break;

                    case "ActivationAddress":
                        activationInfo.ActivationAddress = parameter.ParameterValue;
                        break;

                    case "ActivationAddressNumber":
                        activationInfo.ActivationAddressNumber = parameter.ParameterValue;
                        break;

                    case "ActivationProvinceCode":
                        activationInfo.ActivationProvinceCode = parameter.ParameterValue;
                        break;

                    case "ActivationZipCode":
                        activationInfo.ActivationZipCode = parameter.ParameterValue;
                        break;

                    case "ActivationIstatCode":
                        activationInfo.ActivationIstatCode = parameter.ParameterValue;
                        break;

                    case "MigrationCode":
                        activationInfo.MigrationCode = parameter.ParameterValue;
                        break;

                    case "MigrationLinePhoneNumbers":
                        activationInfo.MigrationLinePhoneNumbers = !string.IsNullOrWhiteSpace(parameter.ParameterValue)
                            ? parameter.ParameterValue.Split(';').Take(10).Select(entry => entry.Trim()).Where(entry => !string.IsNullOrWhiteSpace(entry)).ToList()
                            : null;
                        break;

                    case "ContactFirstName":
                        contactData.FirstName = parameter.ParameterValue;
                        break;

                    case "ContactLastName":
                        contactData.LastName = parameter.ParameterValue;
                        break;

                    case "ContactPhoneNumber":
                        contactData.PhoneNumber = parameter.ParameterValue?.Trim().Replace(" ", "");
                        break;

                    case "ContactPhoneCountryCode":
                        contactData.PhoneCountryCode = parameter.ParameterValue;
                        break;

                    case "ActivationType":
                        DTO.Enums.FiberServiceActivationType activationType;
                        if (Enum.TryParse(parameter.ParameterValue, out activationType) && Enum.IsDefined(typeof(DTO.Enums.FiberServiceActivationType), activationType))
                        {
                            activationInfo.ActivationType = activationType;
                        }
                        break;

                    case "VoucherTypeSelected":
                        DTO.Enums.FiberServiceVoucherType fiberServiceVoucherType;
                        if (Enum.TryParse(parameter.ParameterValue, out fiberServiceVoucherType) && Enum.IsDefined(typeof(DTO.Enums.FiberServiceVoucherType), fiberServiceVoucherType))
                        {
                            activationInfo.FiberServiceVoucherType = fiberServiceVoucherType;
                        }
                        break;

                    case "IsInternalOrder":
                        bool isInternalOrder;
                        if (bool.TryParse(parameter.ParameterValue, out isInternalOrder))
                        {
                            order.IsInternal = isInternalOrder;
                        }
                        break;

                    case "IsServiceReactivationAttempt":
                        bool isServiceReactivationAttempt;
                        if (bool.TryParse(parameter.ParameterValue, out isServiceReactivationAttempt))
                        {
                            order.IsServiceReactivationAttempt = isServiceReactivationAttempt;
                        }
                        break;

                    case "PurchaseSessionId":
                        order.PurchaseSessionId = parameter.ParameterValue;
                        break;

                    case "IdentityDocumentSelfVerificationId":
                        order.IdentityDocumentSelfVerificationId = parameter.ParameterValue;
                        break;
                }
            }

            if (activationInfo.ActivationType == DTO.Enums.FiberServiceActivationType.Unknown)
            {
                activationInfo.ActivationType = DTO.Enums.FiberServiceActivationType.NewActivation;
            }

            switch (order.Provider)
            {
                case DTO.Enums.FiberServiceProvider.OpenFiber:
                    activationInfo.ActivationEgonAddressNumberId = null;
                    break;

                case DTO.Enums.FiberServiceProvider.Fastweb:
                    activationInfo.ActivationBuildingId = activationInfo.ActivationEgonAddressNumberId?.ToString();
                    break;
            }
        }

        private void MapVoiceProvisioningParameters(DTO.OrderElement orderElement, DTO.ConnectivityOrder order)
        {
            DTO.ConnectivityActivationInfo activationInfo = order.ActivationInfo;

            foreach (DTO.OrderElementProvisioningParameter parameter in orderElement.ProvisioningParameters.Where(pp => !string.IsNullOrWhiteSpace(pp.ParameterValue)))
            {
                switch (parameter.ParameterName)
                {
                    case "VoiceActivationType":
                        DTO.Enums.FiberServiceVoiceActivationType voiceActivationType;
                        if (Enum.TryParse(parameter.ParameterValue, out voiceActivationType) && Enum.IsDefined(typeof(DTO.Enums.FiberServiceVoiceActivationType), voiceActivationType))
                        {
                            activationInfo.VoiceActivationType = voiceActivationType;
                        }
                        break;

                    case "VoiceMigrationPhoneNumber":
                        activationInfo.VoiceMigrationPhoneNumber = parameter.ParameterValue?.Trim();
                        break;

                    case "VoiceMigrationCode":
                        activationInfo.VoiceMigrationCode = parameter.ParameterValue;
                        break;
                }
            }

            if (!activationInfo.VoiceActivationType.HasValue)
            {
                activationInfo.VoiceActivationType = DTO.Enums.FiberServiceVoiceActivationType.NewActivation;
            }

            if (activationInfo.VoiceActivationType == DTO.Enums.FiberServiceVoiceActivationType.NewActivation)
            {
                activationInfo.VoiceMigrationPhoneNumber = null;
            }
        }

        private void MapYoloHomeAssistanceProvisioningParameters(List<DTO.OrderElementProvisioningParameter> provisioningParameters, DTO.FiberYoloHomeAssistanceOrder order)
        {
            foreach (DTO.OrderElementProvisioningParameter parameter in provisioningParameters.Where(pp => !string.IsNullOrWhiteSpace(pp.ParameterValue)))
            {
                switch (parameter.ParameterName)
                {
                    case "YoloHomeAssistance-EgonAddressId":
                        long egonAddressId;
                        if (long.TryParse(parameter.ParameterValue, out egonAddressId))
                        {
                            order.EgonAddressId = egonAddressId;
                        }
                        break;

                    case "YoloHomeAssistance-ProvinceCode":
                        order.ProvinceCode = parameter.ParameterValue;
                        break;

                    case "YoloHomeAssistance-ZipCode":
                        order.ZipCode = parameter.ParameterValue;
                        break;

                    case "YoloHomeAssistance-CityName":
                        order.CityName = parameter.ParameterValue;
                        break;

                    case "YoloHomeAssistance-AddressName":
                        order.AddressName = parameter.ParameterValue;
                        break;

                    case "YoloHomeAssistance-AddressNumber":
                        order.AddressNumber = parameter.ParameterValue;
                        break;

                    case "YoloHomeAssistance-AddressNumberExtension":
                        order.AddressNumberExtension = parameter.ParameterValue;
                        break;
                }
            }
        }

        private void MapYoloCyberSecurityProvisioningParameters(List<DTO.OrderElementProvisioningParameter> provisioningParameters, DTO.FiberYoloCyberSecurityOrder order)
        {
            foreach (DTO.OrderElementProvisioningParameter parameter in provisioningParameters.Where(pp => !string.IsNullOrWhiteSpace(pp.ParameterValue)))
            {
                switch (parameter.ParameterName)
                {
                    case "YoloCyberSecurity-SerialNumber1":
                        order.SerialNumber1 = parameter.ParameterValue?.Trim();
                        break;

                    case "YoloCyberSecurity-SerialNumber2":
                        order.SerialNumber2 = parameter.ParameterValue?.Trim();
                        break;
                }
            }
        }

        private ReadModel.FiberServiceMigrationCodeInfoResult GetFiberMigrationCodeInfo(string migrationCode)
        {
            ReadModel.FiberServiceMigrationCodeInfoResult result;
            try
            {
                var infoUtility = new FiberMigrationCodeInfoUtility();
                result = infoUtility.GetCodeInfo(migrationCode);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_MIGRATIONCODECHECKFAILURE, ex);
            }

            return result;
        }

        private List<ReadModel.LegalContract> GetLegalContracts(DTO.Order order)
        {
            List<string> productsInOrder = order?.OrderElements?.Select(element => element.ProductCode).ToList();
            if (productsInOrder?.Count == 0) return new List<ReadModel.LegalContract>();

            var leglReadModelInterface = new LEGL_ReadModelInterface(userContext);
            return leglReadModelInterface.GetLegalContractsForProducts(order.CompanyCode, productsInOrder);
        }

        private void SetOwnerData(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_OWNERNOTSPECIFIED);
            }

            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(userContext);

            int? loginId = technoCustReadModelInterface.GetIDLoginByLogin(login);
            if (!loginId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_OWNERDATAINCOMPLETE.AddPar(login, "IDLogin"));
            }

            ReadModel.LoginInfo loginInfo = technoCustReadModelInterface.GetLoginByLoginId(loginId.Value);
            if (loginInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_OWNERDATAINCOMPLETE.AddPar(login, "Login data"));
            }

            if (!loginInfo.IDAnagrafica.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_OWNERDATAINCOMPLETE.AddPar(login, "IDAnagrafica"));
            }

            ownerCustomerId = loginInfo.IDAnagrafica.Value;
            ownerLoginId = loginInfo.IDLogin;
        }

        public ReadModel.BaseCatalogProduct GetCatalogProduct(string productCode)
        {
            if (string.IsNullOrWhiteSpace(productCode)) return null;

            return connectivityCatalog.Products.SingleOrDefault(product => product.ProductCode == productCode);
        }

        public List<ReadModel.CatalogRuleInfo> GetRequiredAddonRules(ReadModel.BaseCatalogProduct rootProduct)
        {
            return connectivityCatalog.CatalogRules
                .Where(rule => rule.RuleTypeID == 2 && rule.MinQuantity > 0
                    && (rule.ProductBCode == rootProduct.ProductCode || string.IsNullOrWhiteSpace(rule.ProductBCode) && rule.CategoryBCode == rootProduct.CategoryCode)
                    && (!string.IsNullOrWhiteSpace(rule.ProductACode) || !string.IsNullOrWhiteSpace(rule.CategoryACode))).ToList();
        }

        public static bool IsProductAvailableForProvider(ReadModel.BaseCatalogProduct product, DTO.Enums.FiberServiceProvider provider)
        {
            string productProviderCode = product.ProductFeatures?.FirstOrDefault(feature => feature.ProductFeatureCode == "FIBER_PROVIDER")?.Value?.Trim();

            if (string.IsNullOrWhiteSpace(productProviderCode))
            {
                productProviderCode = null;
            }

            return productProviderCode == null || productProviderCode == MapCatalogProviderCode(provider);
        }

        public static bool IsProductAvailableForTechnology(ReadModel.BaseCatalogProduct product, DTO.Enums.FiberServiceTechnology technology)
        {
            string productTechnologyCode = product.ProductFeatures?.FirstOrDefault(feature => feature.ProductFeatureCode == "FIBER_TECHNOLOGY")?.Value?.Trim();

            if (string.IsNullOrWhiteSpace(productTechnologyCode))
            {
                productTechnologyCode = null;
            }

            return productTechnologyCode == null || productTechnologyCode == MapCatalogTechnologyCode(technology);
        }

        public static bool IsProductAvailableForCoverage(ReadModel.BaseCatalogProduct product, ReadModel.ConnectivityAddressCoverageData coverageData)
        {
            string[] areaCodes = product.ProductFeatures?.FirstOrDefault(feature => feature.ProductFeatureCode == "FIBER_CLUSTERAREA")?.Value?
                .Split(';')
                .Select(value => value.Trim())
                .Where(value => !string.IsNullOrEmpty(value))
                .ToArray();

            if (areaCodes == null || areaCodes.Length == 0)
            {
                // fallback to the legacy feature
                string areaCode = product.ProductFeatures?.FirstOrDefault(feature => feature.ProductFeatureCode == "AVAILABILITY_AREA")?.Value?.Trim();
                if (!string.IsNullOrWhiteSpace(areaCode))
                {
                    areaCodes = new[] { areaCode };
                }
            }

            if (areaCodes?.Length > 0 && !areaCodes.Contains(coverageData.AreaCode)) return false;

            string technologyVariantCode = product.ProductFeatures?.FirstOrDefault(feature => feature.ProductFeatureCode == "FIBER_TECHNOLOGY_VARIANT")?.Value?.Trim();
            if (!string.IsNullOrWhiteSpace(technologyVariantCode) && technologyVariantCode != MapCatalogTechnologyVariantCode(coverageData, isClustered: false)) return false;

            string[] clusteredTechnologyVariantCodes = product.ProductFeatures?.FirstOrDefault(feature => feature.ProductFeatureCode == "FIBER_TECHNOLOGY_VARIANT_CLUSTERED")?.Value?
                .Split(';')
                .Select(value => value.Trim())
                .Where(value => !string.IsNullOrEmpty(value))
                .ToArray();

            if (clusteredTechnologyVariantCodes?.Length > 0 && !clusteredTechnologyVariantCodes.Contains(MapCatalogTechnologyVariantCode(coverageData, isClustered: true))) return false;

            return true;
        }

        public static bool IsProductCharacteristicPresent(ReadModel.BaseCatalogProduct product, string flag)
        {
            return product.ProductFeatures?.FirstOrDefault(feature => feature.ProductFeatureCode == "FIBER_CHARACTERISTICS")?.Value?
                .Split(';')
                .Select(value => value.Trim())
                .Where(value => !string.IsNullOrEmpty(value))
                .Contains(flag, StringComparer.InvariantCultureIgnoreCase) ?? false;
        }

        public static string GetFiberAddonType(ReadModel.BaseCatalogProduct product) => product.ProductFeatures?.FirstOrDefault(feature => feature.ProductFeatureCode == "FIBER_ADDON_TYPE")?.Value?.Trim();

        private static string MapCatalogProviderCode(DTO.Enums.FiberServiceProvider provider)
        {
            switch (provider)
            {
                case DTO.Enums.FiberServiceProvider.OpenFiber:
                    return "OF";

                case DTO.Enums.FiberServiceProvider.Fastweb:
                    return "FW";

                default:
                    return "UNKNOWN";
            }
        }

        private static string MapCatalogTechnologyCode(DTO.Enums.FiberServiceTechnology technology) => technology.ToString().ToUpperInvariant();

        private static string MapCatalogTechnologyVariantCode(ReadModel.ConnectivityAddressCoverageData coverageData, bool isClustered = false)
        {
            switch (coverageData.ConnectionTypeVariant)
            {
                case ReadModel.Enums.FiberServiceConnectionTypeVariant.VdslFwFtts:
                    return "FW_FTTS_VDSL";

                case ReadModel.Enums.FiberServiceConnectionTypeVariant.VdslFwVula:
                    return "FW_VULA_VDSL";

                case ReadModel.Enums.FiberServiceConnectionTypeVariant.EnhancedVdslFwFtts:
                    return "FW_FTTS_EVDSL";

                case ReadModel.Enums.FiberServiceConnectionTypeVariant.EnhancedVdslFwVula:
                    return "FW_VULA_EVDSL";

                case ReadModel.Enums.FiberServiceConnectionTypeVariant.XgsponOfFtth:
                    return isClustered ? $"OF_FTTH_{coverageData.AreaCode.ToUpperInvariant()}_XGSPON" : "OF_FTTH_XGSPON";
            }

            switch (coverageData.ConnectionType)
            {
                case ReadModel.Enums.FiberServiceConnectionType.OpenFiberFtth:
                    return $"OF_FTTH_{coverageData.AreaCode.ToUpperInvariant()}";

                case ReadModel.Enums.FiberServiceConnectionType.FastwebFtthGpon:
                case ReadModel.Enums.FiberServiceConnectionType.FastwebFtthVulaTi:
                    return "FW_FTTH";
            }

            return null;
        }
    }
}