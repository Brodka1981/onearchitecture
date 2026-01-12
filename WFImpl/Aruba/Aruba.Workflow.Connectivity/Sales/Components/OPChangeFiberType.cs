using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPChangeFiberType : OperationBase<DTO.ChangeFiberTypeRequest, ReadModel.ChangeFiberTypeResult, NullWorkflowOperationValidator<DTO.ChangeFiberTypeRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPChangeFiberType(DTO.ChangeFiberTypeRequest parameter) : base(parameter) { }

        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("Fiber.Sales.ChangeType.NoteContent") ?? "WFChangeFiberType";

        private static readonly ApplicableConversion[] ApplicableConversions = new[]
        {
            new ApplicableConversion { SourceType = FiberServiceType.Base, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.Base, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022WhiteArea },

            new ApplicableConversion { SourceType = FiberServiceType.Extra, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.Extra, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022WhiteArea },

            new ApplicableConversion { SourceType = FiberServiceType.Fib2022AllIn, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.Fib2022AllIn, AreaCode = "I1G", DestinationType = FiberServiceType.Fib2022 },

            new ApplicableConversion { SourceType = FiberServiceType.Fib2022AllInWhiteArea, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022WhiteArea },

            new ApplicableConversion { SourceType = FiberServiceType.Pro, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.Pro, AreaCode = "I1G", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.Pro, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022WhiteArea },
            new ApplicableConversion { SourceType = FiberServiceType.Pro, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022AllIn },
            new ApplicableConversion { SourceType = FiberServiceType.Pro, AreaCode = "I1G", DestinationType = FiberServiceType.Fib2022AllIn },
            new ApplicableConversion { SourceType = FiberServiceType.Pro, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022AllInWhiteArea },

            new ApplicableConversion { SourceType = FiberServiceType.Pro2024, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.Pro2024, AreaCode = "I1G", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.Pro2024, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022WhiteArea },
            new ApplicableConversion { SourceType = FiberServiceType.Pro2024, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022AllIn },
            new ApplicableConversion { SourceType = FiberServiceType.Pro2024, AreaCode = "I1G", DestinationType = FiberServiceType.Fib2022AllIn },
            new ApplicableConversion { SourceType = FiberServiceType.Pro2024, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022AllInWhiteArea },

            new ApplicableConversion { SourceType = FiberServiceType.ProMiseAll, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseAll, AreaCode = "I1G", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseAll, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022WhiteArea },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseAll, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022AllIn },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseAll, AreaCode = "I1G", DestinationType = FiberServiceType.Fib2022AllIn },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseAll, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022AllInWhiteArea },

            new ApplicableConversion { SourceType = FiberServiceType.ProMiseXl, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseXl, AreaCode = "I1G", DestinationType = FiberServiceType.Fib2022 },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseXl, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022WhiteArea },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseXl, AreaCode = "AB", DestinationType = FiberServiceType.Fib2022AllIn },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseXl, AreaCode = "I1G", DestinationType = FiberServiceType.Fib2022AllIn },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseXl, AreaCode = "CD", DestinationType = FiberServiceType.Fib2022AllInWhiteArea },
            new ApplicableConversion { SourceType = FiberServiceType.ProMiseXl, AreaCode = null, DestinationType = FiberServiceType.Pro2024 },

            new ApplicableConversion { SourceType = FiberServiceType.FttcAll, AreaCode = null, DestinationType = FiberServiceType.Fttc },

            new ApplicableConversion { SourceType = FiberServiceType.FttcPro, AreaCode = null, DestinationType = FiberServiceType.Fttc },
            new ApplicableConversion { SourceType = FiberServiceType.FttcPro, AreaCode = null, DestinationType = FiberServiceType.FttcAll },

            new ApplicableConversion { SourceType = FiberServiceType.Fttc2024Pro, AreaCode = null, DestinationType = FiberServiceType.Fttc },
            new ApplicableConversion { SourceType = FiberServiceType.Fttc2024Pro, AreaCode = null, DestinationType = FiberServiceType.FttcAll }
        };

        private COMM_ReadModelInterface commReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private CatalogResolver catalogResolver;
        private ServiceProvisioningLock provisioningLock;

        private int serviceId;
        private ReadModel.Catalog catalog;
        private ReadModel.FiberService service;
        private List<ReadModel.FiberServiceAdditionalService> additionalServices;
        private List<ReadModel.FiberServiceAppliedDiscount> appliedDiscounts;
        private List<ReadModel.FiberServiceAppliedExtraCost> appliedExtraCosts;
        private ReadModel.FiberServiceMiseVoucherInfo miseVoucherInfo;
        private ReadModel.FiberServiceRouterType defaultRouterType;
        private ReadModel.FiberServiceTypeInfo destinationServiceType;
        private ReadModel.FiberServiceBillingRate currentBillingRate;

        public override void Run()
        {
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            catalogResolver = new CatalogResolver(commReadModelInterface);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            serviceId = Parameter.ServiceId;

            try
            {
                if (!Parameter.IsSimulated)
                {
                    provisioningLock.Set(serviceId);
                }

                service = deliveryReadModelInterface.GetFiberService(serviceId);
                currentBillingRate = deliveryReadModelInterface.GetFiberServiceBillingRates(serviceId).Single();

                List<FiberServiceType> availableServiceTypes = GetAvailableServiceTypes();
                Result = new ReadModel.ChangeFiberTypeResult
                {
                    IsChangeAllowed = availableServiceTypes != null && currentBillingRate.IsStandard,
                    IsServiceActive = availableServiceTypes != null,
                    IsStandardBillingRate = currentBillingRate.IsStandard,
                    AvailableTypes = availableServiceTypes ?? new List<FiberServiceType>()
                };

                if (!Parameter.IsSimulated)
                {
                    SetProcessingContext();
                    EnsureTypeChangePossible(availableServiceTypes);

                    ConversionParameters conversionParameters = GetConversionParameters();
                    ChangeType(conversionParameters);

                    Result.IsVoiceServiceAligned = conversionParameters.CanAlignVoiceService;
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CHANGESERVICETYPE_OPERATIONFAILURE, ex);
            }
            finally
            {
                provisioningLock.Release();
            }
        }

        private List<FiberServiceType> GetAvailableServiceTypes()
        {
            if (service.ConnectivityStatus != ConnectivityServiceStatus.Active && service.ConnectivityStatus != ConnectivityServiceStatus.Suspended) return null;

            return ApplicableConversions
                .Where(conversion => conversion.SourceType == service.FiberServiceType && (string.IsNullOrWhiteSpace(conversion.AreaCode) || string.Equals(conversion.AreaCode, service.AreaCode, StringComparison.InvariantCultureIgnoreCase)))
                .Select(conversion => conversion.DestinationType)
                .ToList();
        }

        private void SetProcessingContext()
        {
            catalog = catalogResolver.GetCatalog();
            additionalServices = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId);
            appliedDiscounts = deliveryReadModelInterface.GetFiberServiceAppliedDiscounts(serviceId).Where(discount => discount.IsCurrent).ToList();
            appliedExtraCosts = deliveryReadModelInterface.GetFiberServiceAppliedExtraCosts(serviceId).Where(extraCost => extraCost.IsCurrent).ToList();
            destinationServiceType = deliveryReadModelInterface.GetFiberServiceTypes().SingleOrDefault(serviceType => serviceType.Type == (FiberServiceType)Parameter.DestinationType);

            if (service.IsMise)
            {
                miseVoucherInfo = deliveryReadModelInterface.GetFiberServiceMiseVoucherInfo(serviceId);
            }
        }

        private ConversionParameters GetConversionParameters()
        {
            var parameters = new ConversionParameters
            {
                ProvisioningProfile = GetNewProvisioningProfile()
            };

            if (service.VoiceAdditionalServiceId.HasValue)
            {
                ReadModel.FiberServiceVoice voiceService = deliveryReadModelInterface.GetFiberServiceVoice(serviceId);

                int newVoiceProfileId = destinationServiceType.InitialVoiceProfileId ?? deliveryReadModelInterface.GetFiberServiceVoiceProfiles().Single(profile => profile.IsDefault).VoiceProfileId;
                if (voiceService.VoiceProfileId != newVoiceProfileId)
                {
                    parameters.VoiceProfileId = newVoiceProfileId;
                    parameters.CanAlignVoiceService = voiceService.VoiceServiceStatus == ServiceStatuses.ActivationNotStarted && voiceService.ProvisioningStatus == null
                        || voiceService.VoiceServiceStatus == ServiceStatuses.Deactivated
                        || voiceService.VoiceServiceStatus == ServiceStatuses.ActivationCanceled && voiceService.ProvisioningStatus != FiberServiceVoiceProvisioningStatus.ManualActivation;
                }
            }

            return parameters;
        }

        private ReadModel.FiberServiceProfile GetNewProvisioningProfile()
        {
            List<ReadModel.FiberServiceProfile> profiles = deliveryReadModelInterface.GetFiberServiceProfiles();

            ReadModel.FiberServiceProfile sourceProfile = profiles.Single(profile => profile.ProfileId == service.ProfileId);

            ReadModel.FiberServiceProfile destinationProfile;
            try
            {
                destinationProfile = profiles.Single(profile => profile.FiberType == (FiberServiceType)Parameter.DestinationType
                    && profile.RadiusProfile == sourceProfile.RadiusProfile
                    && profile.ExtraBandwidthAdditionalServiceType == sourceProfile.ExtraBandwidthAdditionalServiceType);
            }
            catch
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CHANGESERVICETYPE_PROVISIONINGPROFILENOTFOUND);
            }

            return destinationProfile;
        }

        private void ChangeType(ConversionParameters conversionParameters)
        {
            DateTime processingDateUtc = DateTime.UtcNow;
            string operationNote = GetOperationServiceNote();

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceType(serviceId, Parameter.DestinationType);

                deliveryModelInterface.SetFiberServiceProvisioningParameters(serviceId, conversionParameters.ProvisioningProfile.ProfileId, service.Pop, service.Kit, service.Uvlan, service.Svlan, service.Cvlan);

                deliveryModelInterface.SetFiberServicePriceListCode(serviceId, catalog.PriceList.PriceListCode);

                List<ReadModel.FiberServiceAdditionalService> additionalServicesWithPriceListToReset = additionalServices.Where(additionalService => !string.IsNullOrWhiteSpace(additionalService.PriceListCode)).ToList();
                foreach (ReadModel.FiberServiceAdditionalService additionalService in additionalServicesWithPriceListToReset)
                {
                    deliveryModelInterface.SetFiberServiceAdditionalServicePriceListCode(additionalService.AdditionalServiceId, null);
                }

                foreach (ReadModel.FiberServiceAppliedDiscount appliedDiscount in appliedDiscounts)
                {
                    deliveryModelInterface.SetFiberServiceAppliedDiscount(serviceId, appliedDiscount.DiscountCode, appliedDiscount.AppliedDuration, false, appliedDiscount.StartDate, appliedDiscount.EndDate);
                }

                foreach (ReadModel.FiberServiceAppliedExtraCost appliedExtraCost in appliedExtraCosts)
                {
                    deliveryModelInterface.SetFiberServiceAppliedExtraCost(serviceId, appliedExtraCost.ExtraCostTypeId, appliedExtraCost.AppliedDuration, isCurrent: false);
                }

                if (service.IsMise)
                {
                    deliveryModelInterface.SetFiberServiceMiseProcessFinalized(serviceId, null);
                }

                if (service.FiberServiceType == FiberServiceType.Extra && service.RouterTypeCode != null)
                {
                    // Fibra Extra router (no longer available) is the same device as the default OF router
                    deliveryModelInterface.SetFiberServiceRouterType(serviceId, DefaultRouterType.RouterTypeId);
                }

                if (service.FiberServiceType == FiberServiceType.Base || service.FiberServiceType == FiberServiceType.Extra)
                {
                    // these are no longer used by the new service types, so we can clear them
                    deliveryModelInterface.SetFiberServiceSupportType(serviceId, null);
                    deliveryModelInterface.SetFiberServiceActivationBillingType(serviceId, null);
                }

                if (conversionParameters.CanAlignVoiceService == true)
                {
                    deliveryModelInterface.SetFiberServiceVoiceProfileId(service.VoiceAdditionalServiceId.Value, conversionParameters.VoiceProfileId.Value);

                    List<ReadModel.FiberServiceAdditionalService> linkedServices = additionalServices.Where(srv => srv.AdditionalServiceType == FiberServiceAdditionalServiceType.Voice4ChannelExtension
                        && srv.LinkedAdditionalServiceId == service.VoiceAdditionalServiceId.Value && srv.ServiceStatus != ServiceStatuses.Deactivated).ToList();

                    foreach (ReadModel.FiberServiceAdditionalService linkedService in linkedServices)
                    {
                        deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(linkedService.AdditionalServiceId, DTO.Enums.ServiceStatus.Deactivated, deactivatedOnUtc: processingDateUtc);
                        deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillTo(linkedService.AdditionalServiceId, alwaysBillToDate: processingDateUtc.ToLocalTime().Date);
                    }

                    if (conversionParameters.VoiceProfileId == (int)DTO.Enums.FiberServiceVoiceProfileId.Extended4Channels)
                    {
                        int linkedServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(
                            fiberServiceId: serviceId,
                            serviceType: DTO.Enums.FiberServiceAdditionalServiceType.Voice4ChannelExtension,
                            serviceStatus: DTO.Enums.ServiceStatus.Linked,
                            linkedAdditionalServiceId: service.VoiceAdditionalServiceId
                        );

                        deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(linkedServiceId, serviceStatus: DTO.Enums.ServiceStatus.Linked, activatedOnUtc: processingDateUtc);
                        deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillFrom(linkedServiceId, alwaysBillFromDate: processingDateUtc.ToLocalTime().Date);
                    }
                }

                deliveryModelInterface.AddFiberServiceTypeChangeLog(serviceId, (DTO.Enums.FiberServiceType)service.FiberServiceType, Parameter.DestinationType, processingDateUtc, Parameter.Operator);

                deliveryModelInterface.InsertServiceNote(serviceId, operationNote, Parameter.Operator);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private void EnsureTypeChangePossible(List<FiberServiceType> availableServiceTypes)
        {
            if (availableServiceTypes == null || !currentBillingRate.IsStandard) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGESERVICETYPE_SERVICESTATUSNOTALLOWED);

            if (!availableServiceTypes.Contains((FiberServiceType)Parameter.DestinationType) || destinationServiceType == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGESERVICETYPE_DESTINATIONTYPEINVALID);

            if (miseVoucherInfo?.IsMiseProcessFinalized == false) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGESERVICETYPE_MISEFINALIZATIONINPROGRESS);

            List<ServiceProduct> newProducts = GetNewProducts();

            bool allNewProductsInOffer = newProducts.All(serviceProduct => catalog.Products.Any(product => string.Equals(product.ProductCode, serviceProduct.ProductCode, StringComparison.InvariantCultureIgnoreCase)
                && (serviceProduct.IsFixed || product.ProductPricings.Any(pricing => pricing.PricingTypeID == (int)PricingType.FirstPurchase))
                && product.ProductPricings.Any(pricing => pricing.PricingTypeID == (int)PricingType.Renew)));

            if (!allNewProductsInOffer) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGESERVICETYPE_NEWOFFERNOTAPPLICABLE);
        }

        private List<ServiceProduct> GetNewProducts()
        {
            DateTime newOfferStartDate = service.GetNextRenewOrderBillingCycleDate();
            List<ReadModel.FiberServiceAdditionalService> billableAdditionalServices = FiberServiceBillingCycleUtility.GetLikelyBillableAdditionalServices(additionalServices, newOfferStartDate);

            string routerTypeCode = service.RouterTypeCode;
            if (service.FiberServiceType == FiberServiceType.Extra && service.RouterTypeCode != null)
            {
                routerTypeCode = DefaultRouterType.Code;
            }

            List<ServiceProduct> newProducts = new List<ServiceProduct> { new ServiceProduct(destinationServiceType.Code) };

            if (routerTypeCode != null)
            {
                newProducts.Add(new ServiceProduct(routerTypeCode, isFixed: true));
            }

            newProducts.AddRange(billableAdditionalServices.Select(additionalService => new ServiceProduct(additionalService.ProductCode, isFixed: additionalService.IsExtraBandwidth)));

            return newProducts;
        }

        private ReadModel.FiberServiceRouterType DefaultRouterType
        {
            get
            {
                if (defaultRouterType == null)
                {
                    defaultRouterType = deliveryReadModelInterface.GetFiberServiceRouterTypes().Single(routerType => routerType.RouterTypeId == 1);
                }

                return defaultRouterType;
            }
        }

        private string GetOperationServiceNote()
        {
            string customNote = !string.IsNullOrWhiteSpace(Parameter.Note) ? "  " + Parameter.Note : string.Empty;
            return OperationServiceNote + customNote;
        }

        public override void Reverse()
        {
            provisioningLock?.Release();
        }

        class ApplicableConversion
        {
            public FiberServiceType SourceType { get; set; }
            public string AreaCode { get; set; }
            public FiberServiceType DestinationType { get; set; }
        }

        class ConversionParameters
        {
            public ReadModel.FiberServiceProfile ProvisioningProfile { get; set; }
            public int? VoiceProfileId { get; set; }
            public bool? CanAlignVoiceService { get; set; }
        }

        class ServiceProduct
        {
            public ServiceProduct(string productCode, bool isFixed = false)
            {
                ProductCode = productCode;
                IsFixed = isFixed;
            }

            public string ProductCode { get; }
            public bool IsFixed { get; } // a product that cannot be added or removed after the initial fiber order is placed
        }
    }
}