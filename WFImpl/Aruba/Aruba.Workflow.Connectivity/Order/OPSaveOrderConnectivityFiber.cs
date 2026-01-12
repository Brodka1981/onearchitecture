using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Common.ServiceOrder;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSaveOrderConnectivityFiber : OperationBase<DTO.ConnectivityOrder, ReadModel.ConnectivityOrderResult, NullWorkflowOperationValidator<DTO.ConnectivityOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPSaveOrderConnectivityFiber(DTO.ConnectivityOrder parameter) : base(parameter) { }

        private readonly string StopGoDiscountProductCode = ConfigurationManager.AppSettings["Fiber.StopGoDiscountProductCode"];
        private readonly string[] StopGoDiscountProductsExcluded = ConfigurationManager.AppSettings["Fiber.StopGoDiscountItemsExcluded"].Split(';');

        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private COMM_ReadModelInterface commReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private CONNECTIVITY_ReadModelInterface connectivityReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private FiberVoiceProfileResolver fiberVoiceProfileResolver;

        private Lazy<List<ReadModel.FiberServiceDiscountType>> discountTypes;
        private List<ReadModel.FiberServiceExtraCostTypeInfo> extraCostTypes;

        private List<string> nonAccountableProductCodes = new List<string>();
        private List<string> nonDiscountableProductCodes = new List<string>();

        private DateTime processingDateUtc;
        private ServiceOrderVoucherBroker voucherBroker;

        public override void Run()
        {
            Result = new ReadModel.ConnectivityOrderResult();

            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            fiberVoiceProfileResolver = new FiberVoiceProfileResolver(deliveryReadModelInterface);

            processingDateUtc = DateTime.UtcNow;

            discountTypes = new Lazy<List<ReadModel.FiberServiceDiscountType>>(deliveryReadModelInterface.GetFiberServiceDiscountTypes);
            extraCostTypes = deliveryReadModelInterface.GetFiberServiceExtraCostTypes();

            nonAccountableProductCodes.AddRange(extraCostTypes.Where(costType => !costType.IsAccountable && !string.IsNullOrWhiteSpace(costType.ProductCode)).Select(costType => costType.ProductCode));
            nonDiscountableProductCodes.AddRange(extraCostTypes.Where(costType => costType.Type == ReadModel.Enums.FiberServiceExtraCostType.FiberProMiseVat || costType.Type == ReadModel.Enums.FiberServiceExtraCostType.FiberProXlMiseVat).Select(costType => costType.ProductCode));

            deliveryModelInterface.BeginTransaction();
            technoCommModelInterface.BeginTransaction();

            ServiceOrderResult creationResult;
            bool isRenewal = Parameter.ServiceId.HasValue;
            if (!isRenewal)
            {
                creationResult = CreateFirstPurchaseOrder();
            }
            else
            {
                creationResult = CreateRenewAsIsOrder(Parameter.ServiceId.Value);
            }

            deliveryModelInterface.AddServiceOrdersToProcess(creationResult.ToServiceOrderToProcess());

            Result.ConnectivityType = ReadModel.Enums.ConnectivityType.Fiber;
            Result.OrderId = creationResult.OrderId;
            Result.ServiceId = creationResult.ServiceId;
            Result.OrderDate = processingDateUtc.ToLocalTime();
            Result.EInvoicingOrderQueueItemId = creationResult.EInvoicingOrderQueueItemId;

            Exception technorailTxCommitError = null;
            try
            {
                technoCommModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                technorailTxCommitError = ex;
            }

            // we were experiencing quite frequent Technorail transaction commit timeouts in production during renewals, which had to be verified manually each time (to see if the order was really created, and if yes then to cancel it)
            // so now if we encounter such error we are performing an additional check to see if the transaction was committed or not
            // as a check we are querying the existing CodiciMigrazioneConnettivita table to see if an entry for the currently generated order is present there (an entry is added to this table during every renewal)
            if (technorailTxCommitError != null)
            {
                if (!isRenewal) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_TECHNORAILTX_UNKNOWNSTATE.AddPar("no automatic verification performed"), technorailTxCommitError);

                bool isTechnorailTxCommitted;
                try
                {
                    isTechnorailTxCommitted = technoCommReadModelInterface.GetCodiciMigrazioneConnettivita(creationResult.OrderId) != null;
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_TECHNORAILTX_UNKNOWNSTATE.AddPar("automatic verification failed"), new AggregateException(technorailTxCommitError, ex));
                }

                if (!isTechnorailTxCommitted) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_TECHNORAILTX_NOTCOMMITTED, technorailTxCommitError);
            }

            deliveryModelInterface.CommitTransaction();
        }

        private ServiceOrderResult CreateFirstPurchaseOrder()
        {
            List<ReadModel.FiberServiceTypeInfo> fiberServiceTypes = deliveryReadModelInterface.GetFiberServiceTypes();
            List<ReadModel.FiberServiceAdditionalServiceTypeInfo> additionalServiceTypes = deliveryReadModelInterface.GetFiberServiceAdditionalServiceTypes();
            List<ReadModel.FiberServiceRouterType> routerTypes = deliveryReadModelInterface.GetFiberServiceRouterTypes();
            List<ReadModel.Enums.FiberServiceCustomerFlag> customerFlags = deliveryReadModelInterface.GetFiberServiceCustomerFlags(customerId: Parameter.CustomerId);
            ReadModel.ConnectivityAddressCoverageData installationAddressData = connectivityReadModelInterface.GetAddressCoverageData((ReadModel.Enums.FiberServiceConnectionType)Parameter.ConnectionType, Parameter.ActivationInfo.ActivationEgonAddressNumberId, Parameter.ActivationInfo.ActivationBuildingId);

            ReadModel.FiberServiceTypeInfo fiberServiceType = fiberServiceTypes.Single(type => type.Code == Parameter.ProductCode);
            ReadModel.FiberServiceAdditionalServiceTypeInfo voiceServiceType = additionalServiceTypes.Single(type => type.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.Voice);

            // adjust order parameters
            ReadModel.Enums.FiberServiceOrderCustomerType orderCustomerType = ReadModel.Enums.FiberServiceOrderCustomerType.Customer;
            if (customerFlags.Contains(ReadModel.Enums.FiberServiceCustomerFlag.PianetaFibraPurchaseAccount) || Parameter.OrderSource == FiberServiceOrderSource.PianetaFibraApi)
            {
                orderCustomerType = ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra;
            }

            // adjust order contents
            if (installationAddressData.Provider == ReadModel.Enums.FiberServiceProvider.Fastweb && installationAddressData.Technology == ReadModel.Enums.FiberServiceTechnology.Ftth && Parameter.RouterProductCode == "FIBER_ROUTER_FRITZ_7530")
            {
                // Fastweb requested us to order this specific router instead of the standard one when router delivery is needed for FTTH activations (SWALSD-2804)
                Parameter.RouterProductCode = "FIBER_ROUTER_FRITZ_5530";
            }

            // extend order contents
            if (Parameter.AdditionalServiceProductCodes.Contains(voiceServiceType.ProductCode) && fiberServiceType.InitialVoiceProfileId == (int)FiberServiceVoiceProfileId.Extended4Channels)
            {
                Parameter.AdditionalServiceProductCodes.Add(additionalServiceTypes.Single(type => type.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.Voice4ChannelExtension).ProductCode);
            }

            ReadModel.FiberServiceIdentityDocumentSelfVerification identityDocumentSelfVerification = null;
            if (orderCustomerType != ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra && !customerFlags.Contains(ReadModel.Enums.FiberServiceCustomerFlag.IdentityDocumentSelfVerificationDisabled))
            {
                identityDocumentSelfVerification = deliveryReadModelInterface.GetFiberServiceIdentityDocumentSelfVerification(Parameter.PurchaseSessionId, Parameter.LoginId);

                if (identityDocumentSelfVerification == null || string.IsNullOrWhiteSpace(Parameter.IdentityDocumentSelfVerificationId) || identityDocumentSelfVerification.VerificationId != Parameter.IdentityDocumentSelfVerificationId || !identityDocumentSelfVerification.IsVerified)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_IDENTITY_DOCUMENTNOTVERIFIED);
                }
            }

            // init utils
            var catalogResolver = new CatalogResolver(commReadModelInterface);
            var orderFactory = FiberOrderFactory.Create(commReadModelInterface)
                .SetSalesArea(orderCustomerType, technoCommReadModelInterface)
                .SetCustomer(Parameter.CustomerId, technoCustReadModelInterface);

            if (string.IsNullOrWhiteSpace(Parameter.PriceListCode))
            {
                // if price list is not explicitly specified (in UT scenario) then get it from the current catalog data
                Parameter.PriceListCode = catalogResolver.GetCatalog().PriceList.PriceListCode;
            }

            // gather service/order items
            List<ServiceOrderItem> serviceOrderItems = ServiceOrderContents.FromConnectivityOrder(Parameter).ToFirstPurchaseItems(catalogResolver.GetCatalog);
            foreach (ServiceOrderItem orderItem in serviceOrderItems)
            {
                orderItem.SetArticleId(commReadModelInterface); // get and cache article ID
            }

            // gather service/order discounts
            ServiceOrderDiscountMatcher discountMatcher = ServiceOrderDiscountMatchingContext.FromConnectivityOrder(Parameter).GetMatcher(commReadModelInterface);

            bool isPromoApplicable = Parameter.OrderSource == FiberServiceOrderSource.ArubaCart && !Parameter.IsServiceReactivationAttempt;
            if (!isPromoApplicable)
            {
                discountMatcher.DisableFirstPurchasePromotions(discountTypes.Value);
            }

            var serviceOrderContentsValidator = new ServiceOrderContentsValidator(serviceOrderItems);
            serviceOrderContentsValidator.ValidateBundlingDiscounts(discountMatcher, discountTypes.Value);

            List<DiscountToApply> regularDiscountsToApply = discountMatcher.GetFirstPurchaseDiscounts(serviceOrderItems);
            List<DiscountToApply> allDiscountsToApply = new List<DiscountToApply>(regularDiscountsToApply);

            PurchaseReferral purchaseReferral = null;
            string normalizedVoucherCode = null;
            if (!string.IsNullOrWhiteSpace(Parameter.VoucherCode))
            {
                List<ReadModel.FiberServiceDiscountVoucherCampaign> fiberVoucherCampaigns = deliveryReadModelInterface.GetFiberServiceDiscountVoucherCampaigns();

                // check if passed voucher code is a referral code
                ReadModel.FiberServiceDiscountVoucherCampaign referralCampaign = fiberVoucherCampaigns.FirstOrDefault(campaign => campaign.IsReferral && !string.IsNullOrWhiteSpace(campaign.VoucherCodePrefix) && !string.IsNullOrWhiteSpace(campaign.DiscountContext)
                    && Parameter.VoucherCode.Trim().StartsWith(campaign.VoucherCodePrefix, StringComparison.InvariantCultureIgnoreCase));

                if (referralCampaign != null)
                {
                    ReadModel.FiberServiceReferralReferrer referringService = deliveryReadModelInterface.GetFiberServiceReferralReferrer(Parameter.VoucherCode.Trim());
                    if (referringService != null)
                    {
                        List<DiscountToApply> referralDiscountsToApply = discountMatcher.GetFirstPurchaseVoucherDiscounts(referralCampaign.DiscountContext, serviceOrderItems, regularDiscountsToApply);
                        if (referralDiscountsToApply.Count > 0)
                        {
                            allDiscountsToApply.AddRange(referralDiscountsToApply);
                            normalizedVoucherCode = referringService.ReferralCode;

                            int referralCampaignId;
                            try
                            {
                                referralCampaignId = discountTypes.Value.Single(discountType => discountType.DiscountCode == referralDiscountsToApply[0].DiscountCode).CampaignId.Value;
                            }
                            catch (Exception ex)
                            {
                                // this should not happen, but let's handle it with a descriptive error to ease potential debugging
                                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_REFERRAL_CAMPAIGNNOTFOUND.AddPar(referralDiscountsToApply[0].DiscountCode), ex);
                            }

                            purchaseReferral = new PurchaseReferral
                            {
                                ReferringServiceId = referringService.ServiceId,
                                ReferralCampaignId = referralCampaignId
                            };
                        }
                    }
                }
                else if (referralCampaign == null)
                {
                    // if it's not a referral code then check if it's a generic voucher
                    var broker = new ServiceOrderVoucherBroker(UserContext, deliveryReadModelInterface);
                    var voucher = new ServiceOrderVoucher(Parameter.VoucherCode)
                    {
                        UserContext = UserContext,
                        SalesAreaId = orderFactory.SalesAreaId,
                        OrderDuration = Parameter.Duration,
                        DiscountsToApply = regularDiscountsToApply,
                        ServiceOrderItems = serviceOrderItems
                    };

                    broker.Apply(voucher);

                    List<DiscountToApply> voucherDiscountsToApply = discountMatcher.GetFirstPurchaseVoucherDiscounts(broker.DiscountContext, serviceOrderItems, regularDiscountsToApply);
                    if (voucherDiscountsToApply.Count > 0)
                    {
                        allDiscountsToApply.AddRange(voucherDiscountsToApply);
                        normalizedVoucherCode = broker.NormalizedVoucherCode;
                        voucherBroker = broker;
                    }
                }
            }

            List<OrderDiscountToApply> orderDiscountsToApply = GetOrderDiscountsToApply(allDiscountsToApply);

            // gather new service data

            DTO.ConnectivityContactData contactData = Parameter.ContactData;
            DTO.ConnectivityActivationInfo activationInfo = Parameter.ActivationInfo;

            bool isMigration = activationInfo.ActivationType == FiberServiceActivationType.Migration;

            ReadModel.LoginInfo loginInfo = technoCustReadModelInterface.GetLoginByLoginId(Parameter.LoginId);
            DateTime initialActivationAppointmentDay = ActivationAppointmentDateUtility.GetInitialDate(isMigration, installationAddressData);
            ReadModel.FiberServiceRouterType routerType = Parameter.RouterProductCode != null ? routerTypes.Single(type => type.Code == Parameter.RouterProductCode && (int)type.Provider == (int)Parameter.Provider) : null;

            List<ReadModel.FiberServiceAdditionalServiceTypeInfo> additionalServicesInOrder = additionalServiceTypes.Where(type => Parameter.AdditionalServiceProductCodes.Contains(type.ProductCode)).ToList();
            List<ReadModel.FiberServiceExtraCostTypeInfo> extraCostsInOrder = extraCostTypes.Where(type => Parameter.OneTimeExtraCostProductCodes.Contains(type.ProductCode) || Parameter.RecurringExtraCostProductCodes.Contains(type.ProductCode)).ToList();

            ReadModel.Enums.FiberServiceConnectionTypeVariant? connectionTypeVariant = installationAddressData.ConnectionTypeVariant;
            if (connectionTypeVariant == ReadModel.Enums.FiberServiceConnectionTypeVariant.XgsponOfFtth && !additionalServicesInOrder.Any(srv => srv.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.Download10GUpload2500))
            {
                connectionTypeVariant = null;
            }

            ReadModel.FiberServiceProfile provisioningProfile = null;
            try
            {
                var provisioningProfileResolver = new FiberProvisioningProfileResolver(deliveryReadModelInterface);

                provisioningProfile = provisioningProfileResolver.GetProfile(
                    fiberType: fiberServiceType.Type,
                    connectionType: (ReadModel.Enums.FiberServiceConnectionType)Parameter.ConnectionType,
                    connectionTypeVariant: connectionTypeVariant,
                    areaCode: installationAddressData.AreaCode,
                    extraBandwidthType: additionalServicesInOrder.SingleOrDefault(srv => srv.IsExtraBandwidth)?.Type
                );
            }
            catch
            {
                // we don't care if this fails - this is only a pre-assignment to make the service-profile relation available as soon as possible
                // the real assignment takes place when the activation is started
            }

            // insert new empty order

            ReadModel.FiberServiceBillingRate defaultBillingRate = deliveryReadModelInterface.GetFiberServiceBillingRates().Single(rate => rate.IsStandard);

            DTO.ArubaOrder order = orderFactory.CreateOrderDto(orderDate: processingDateUtc.ToLocalTime(), ipAddress: ClientIP, vatRateCode: defaultBillingRate.OrderVatRateCode);
            int orderId = InsertOrder(order);

            // insert new service data

            int serviceId = deliveryModelInterface.CreateFiberService(new DTO.FiberService
            {
                CompanyId = UserContext.CompanyID,
                ProvisioningType = ProvisioningType.Fiber,
                ClassOfService = ClassOfService.Fiber,
                PriceListCode = Parameter.PriceListCode,
                OrderID = orderId,
                CustomerID = Parameter.CustomerId,
                LoginID = loginInfo.IDLogin,
                Login = loginInfo.Login,
                CreatedOnUtc = processingDateUtc,
                ConnectivityStatus = fiberServiceType.IsMise ? ConnectivityServiceStatus.WaitingForIdentityDocument : ConnectivityServiceStatus.WaitingForPayment,
                InternalStatus = ServiceStatus.NotActive,
                ContactFirstName = contactData.FirstName,
                ContactLastName = contactData.LastName,
                ContactPhoneNumber = contactData.PhoneNumber,
                ContactPhoneCountryCode = contactData.PhoneCountryCode,
                ActivationBuildingId = activationInfo.ActivationBuildingId,
                ActivationEgonAddressNumberId = activationInfo.ActivationEgonAddressNumberId,
                ActivationCity = activationInfo.ActivationCity,
                ActivationAddress = activationInfo.ActivationAddress,
                ActivationAddressNumber = activationInfo.ActivationAddressNumber,
                ActivationProvinceCode = activationInfo.ActivationProvinceCode,
                ActivationZipCode = activationInfo.ActivationZipCode,
                ActivationIstatCode = activationInfo.ActivationIstatCode,
                ActivationAppointmentDate = initialActivationAppointmentDay,
                ActivationAppointmentStatus = ActivationAppointmentDateUtility.GetInitialStatus(isMigration),
                ActivationType = activationInfo.ActivationType,
                Duration = Parameter.Duration,
                FiberServiceTypeCode = Parameter.ProductCode,
                AreaCode = installationAddressData.AreaCode,
                POP = installationAddressData.Pop,
                RouterTypeCode = Parameter.RouterProductCode,
                SupportTypeCode = Parameter.SupportProductCode,
                ActivationBillingTypeCode = null,
                ConnectionType = Parameter.ConnectionType,
                ConnectionTypeVariant = (FiberServiceConnectionTypeVariant?)connectionTypeVariant,
                EstimatedDownloadMbps = installationAddressData.EstimatedDownloadMbps,
                EstimatedUploadMbps = installationAddressData.EstimatedUploadMbps
            });

            if (identityDocumentSelfVerification != null)
            {
                deliveryModelInterface.CreateFiberServiceIdentityDocument(new DTO.FiberServiceIdentityDocument
                {
                    FiberServiceId = serviceId,
                    LoginId = loginInfo.IDLogin,
                    Login = loginInfo.Login,

                    DocumentType = (FiberServiceIdentityDocumentType)identityDocumentSelfVerification.DocumentType,
                    DocumentNumber = identityDocumentSelfVerification.DocumentNumber,
                    IssueDate = identityDocumentSelfVerification.IssueDate,
                    ExpirationDate = identityDocumentSelfVerification.ExpirationDate,
                    FirstName = identityDocumentSelfVerification.FirstName,
                    LastName = identityDocumentSelfVerification.LastName,

                    SelfVerifyOnUtc = identityDocumentSelfVerification.VerifiedOnUtc.Value,
                    SelfVerifyPhoneNumber = identityDocumentSelfVerification.PhoneNumber
                });
            }

            if (orderCustomerType == ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra)
            {
                deliveryModelInterface.SetFiberServiceOrderCustomerType(serviceId, (int)ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra);
                deliveryModelInterface.SetFiberServiceAutoSuspension(serviceId, false);
                deliveryModelInterface.SetFiberServiceAutoDeactivation(serviceId, false);
            }

            int orderAdditionalInfoId = deliveryModelInterface.CreateFiberServiceOrderAdditionalInfo(new DTO.FiberServiceOrderAdditionalInfo
            {
                OrderId = orderId,
                CreatedOnUtc = processingDateUtc,
                IsPaid = false
            });
            deliveryModelInterface.SetFiberServiceFirstOrderAdditionalInfoId(serviceId, orderAdditionalInfoId);

            if (activationInfo.FiberServiceVoucherType != null)
            {
                deliveryModelInterface.CreateFiberServiceVoucher(serviceId, null, DateTime.UtcNow, DateTime.UtcNow, (FiberServiceVoucherType)activationInfo.FiberServiceVoucherType);
            }

            if (purchaseReferral != null)
            {
                deliveryModelInterface.AddFiberServiceReferral(serviceId, purchaseReferral.ReferringServiceId, purchaseReferral.ReferralCampaignId, Parameter.PriceListCode);
            }

            if (fiberServiceType.IsMise)
            {
                deliveryModelInterface.SetFiberServiceActivationOrderConfirmed(serviceId, processingDateUtc);
            }

            if (provisioningProfile != null)
            {
                try
                {
                    deliveryModelInterface.SetFiberServiceProvisioningParameters(serviceId, provisioningProfile.ProfileId, installationAddressData.Pop, null, null, null, null);
                }
                catch
                {
                    // we don't care if this fails - this is only a pre-assignment to make the service-profile relation available as soon as possible
                    // the real assignment takes place when the activation is started
                }
            }

            if (isMigration)
            {
                var migrationData = new DTO.FiberServiceMigration
                {
                    ServiceId = serviceId,
                    OrderId = orderId,
                    CowCode = activationInfo.MigrationCodeCow,
                    CorCode = activationInfo.MigrationCodeCor,
                    CosCode = activationInfo.MigrationCodeCos,
                    MigrationCodeChecksum = activationInfo.MigrationCodeChecksum,
                    DirectoryNumbers = activationInfo.MigrationLinePhoneNumbers
                };

                deliveryModelInterface.CreateFiberServiceMigration(FiberServiceMigrationType.IncomingOlo2oloPhase, migrationData, processingDateUtc);
            }

            if (routerType != null && routerType.OFDeviceType == null)
            {
                deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    OrderCodeOLO = $"Router_{serviceId}A",
                    Type = FiberServiceWorkOrderType.RouterDelivery,
                    FiberServiceId = serviceId,
                    OrderId = orderId,
                    StartDateUtc = processingDateUtc,
                    Status = FiberServiceWorkOrderStatus.RouterDeliveryNotAllowed
                });
            }

            if (!additionalServicesInOrder.Any(srv => srv.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.StaticIpv4Address) && connectionTypeVariant != ReadModel.Enums.FiberServiceConnectionTypeVariant.XgsponOfFtth)
            {
                deliveryModelInterface.SetFiberServiceCgnatEnabled(serviceId, true);
            }

            List<ReadModel.FiberServiceAdditionalServiceTypeInfo> additionalServicesToCreate = additionalServiceTypes.Where(type => Parameter.AdditionalServiceProductCodes.Contains(type.ProductCode)
                || type.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.StaticIpv6Address).ToList(); // static IPv6 is always included for free (doesn't need to be selected by customer and later billed)

            foreach (ReadModel.FiberServiceAdditionalServiceTypeInfo additionalServiceToCreate in additionalServicesToCreate)
            {
                int? additionalServiceId = null;
                switch (additionalServiceToCreate.Type)
                {
                    case ReadModel.Enums.FiberServiceAdditionalServiceType.StaticIpv4Address:
                        additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(serviceId, FiberServiceAdditionalServiceType.StaticIpv4Address, ServiceStatus.ToBeActivated);
                        deliveryModelInterface.SetFiberServiceStaticIpv4AdditionalService(serviceId, additionalServiceId);
                        break;

                    case ReadModel.Enums.FiberServiceAdditionalServiceType.StaticIpv6Address:
                        additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(serviceId, FiberServiceAdditionalServiceType.StaticIpv6Address, ServiceStatus.ToBeActivated);
                        deliveryModelInterface.SetFiberServiceStaticIpv6AdditionalService(serviceId, additionalServiceId);
                        break;

                    case ReadModel.Enums.FiberServiceAdditionalServiceType.Voice:
                        var voiceStatus = ServiceStatus.ProvisioningReady;
                        var voiceRequestedFrom = ReadModel.Enums.TypologyRequestedFrom.Carrello;

                        if (fiberServiceType.IsVoiceIncluded && activationInfo.VoiceActivationType == FiberServiceVoiceActivationType.NewActivation)
                        {
                            voiceStatus = ServiceStatus.ActivationNotStarted;
                            voiceRequestedFrom = ReadModel.Enums.TypologyRequestedFrom.CustomerArea;
                        }

                        int voiceProfileId = fiberServiceType.InitialVoiceProfileId ?? fiberVoiceProfileResolver.GetDefault().VoiceProfileId;
                        additionalServiceId = deliveryModelInterface.CreateFiberServiceVoice(serviceId, voiceStatus, processingDateUtc,
                            activationInfo.VoiceActivationType.Value, voiceProfileId,
                            activationInfo.VoiceMigrationPhoneNumber, activationInfo.VoiceMigrationCode, voiceRequestedFrom);

                        deliveryModelInterface.SetFiberServiceVoiceAdditionalService(serviceId, additionalServiceId);

                        if (voiceStatus == ServiceStatus.ProvisioningReady)
                        {
                            deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(serviceId, FiberServiceVoiceProvisioningStatus.Waiting);
                        }

                        if (additionalServicesToCreate.Any(srv => srv.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.Voice4ChannelExtension))
                        {
                            DateTime linkCreationDate = processingDateUtc.ToLocalTime().Date;

                            int linkedServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(
                                fiberServiceId: serviceId,
                                serviceType: FiberServiceAdditionalServiceType.Voice4ChannelExtension,
                                serviceStatus: ServiceStatus.Linked,
                                linkedAdditionalServiceId: additionalServiceId
                            );

                            deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(linkedServiceId, serviceStatus: ServiceStatus.Linked, activatedOnUtc: linkCreationDate);
                            deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillFrom(linkedServiceId, alwaysBillFromDate: linkCreationDate);
                        }

                        break;

                    case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                        additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(serviceId, FiberServiceAdditionalServiceType.YoloCyberSecurityPlus, ServiceStatus.ToBeActivated, instanceIndex: 1);
                        deliveryModelInterface.CreateFiberYoloCyberSecurityService(additionalServiceId.Value, Parameter.YoloCyberSecurity);
                        break;

                    case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                        additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(serviceId, FiberServiceAdditionalServiceType.YoloHomeAssistance, ServiceStatus.ToBeActivated, instanceIndex: 1);
                        deliveryModelInterface.CreateFiberYoloHomeAssistanceService(additionalServiceId.Value, Parameter.YoloHomeAssistance);
                        break;

                    case ReadModel.Enums.FiberServiceAdditionalServiceType.Voice4ChannelExtension:
                        // it's handled in the voice case
                        break;

                    default:
                        if (additionalServiceToCreate.IsExtraBandwidth)
                        {
                            additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(serviceId, (FiberServiceAdditionalServiceType)additionalServiceToCreate.Type, ServiceStatus.ToBeActivated);
                        }
                        break;
                }

                if (additionalServiceId.HasValue && additionalServiceToCreate.ProductCode != null) // only services related to a commercial product need to be billed
                {
                    deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(additionalServiceId.Value, processingDateUtc.ToLocalTime().Date);
                    deliveryModelInterface.SetFiberServiceAdditionalServiceLastBilling(additionalServiceId.Value, processingDateUtc.ToLocalTime().Date);
                }
            }

            foreach (ReadModel.FiberServiceExtraCostTypeInfo extraCostToInclude in extraCostsInOrder)
            {
                switch (extraCostToInclude.Type)
                {
                    case ReadModel.Enums.FiberServiceExtraCostType.XboxGamePassUltimate3M:
                        deliveryModelInterface.CreateFiberXboxGamePassVoucher(serviceId, orderId, requestedOnUtc: processingDateUtc, voucherStatus: FiberXboxGamePassVoucherStatus.WaitingForParentService);
                        break;
                }
            }

            foreach (string extraCostProductCode in Parameter.RecurringExtraCostProductCodes)
            {
                ReadModel.FiberServiceExtraCostTypeInfo extraCostToTrack = extraCostTypes
                    .Where(type => type.ProductCode == extraCostProductCode && (string.IsNullOrWhiteSpace(type.ParentProductCode) || type.ParentProductCode == Parameter.ProductCode))
                    .OrderByDescending(type => !string.IsNullOrWhiteSpace(type.ParentProductCode))
                    .First();

                deliveryModelInterface.AddFiberServiceAppliedExtraCost(serviceId, extraCostToTrack.ExtraCostTypeId, Parameter.Duration);  // NOTE: for now we have only 1 month billing cycles, so it's safe, but if in the future we would need to introduce longer billing cycles, then this must be changed as it can happen that the end of extra cost period will not align with billing cycle
            }

            foreach (DiscountToApply discount in allDiscountsToApply)
            {
                deliveryModelInterface.AddFiberServiceAppliedDiscount(serviceId, discount.DiscountCode, discount.Duration, voucherCode: discount.IsVoucher ? normalizedVoucherCode : null);
            }

            // insert order items

            foreach (ServiceOrderItem orderItem in serviceOrderItems)
            {
                int duration = orderItem.IsOneTime ? 0 : Parameter.Duration;
                decimal baseCost = orderItem.IsOneTime ? orderItem.Price : orderItem.Price * Parameter.Duration;
                decimal inlineDiscountAmount = allDiscountsToApply.Where(discount => discount.DiscountProductCode == null && discount.ProductCode == orderItem.Product.ProductCode && discount.IsOneTime == orderItem.IsOneTime).Sum(discount => discount.Amount);
                decimal cost = Math.Max(baseCost - inlineDiscountAmount, 0);

                DTO.ArubaOrderItem orderItemToInsert = orderFactory.CreateOrderItemDto(orderId, serviceId, orderItem.ArticleId, cost, duration, 1, false);

                if (nonAccountableProductCodes.Contains(orderItem.Product.ProductCode))
                {
                    orderItemToInsert.InvoiceClosedFlag = true;
                }

                int insertedOrderItemId = InsertOrderItem(orderItemToInsert);
                voucherBroker?.Voucher.SetOrderItemId(orderItem, insertedOrderItemId);
            }

            foreach (OrderDiscountToApply discount in orderDiscountsToApply)
            {
                DTO.ArubaOrderItem orderItemToInsert = orderFactory.CreateOrderItemDto(orderId, serviceId, discount.ProductCode, -discount.Amount, 0, 1, false);
                InsertOrderItem(orderItemToInsert);
            }

            if (voucherBroker != null)
            {
                voucherBroker.Voucher.SetOrderId(orderId);
                voucherBroker.RegisterUsage();
            }

            int eInvoicingOrderQueueItemId = deliveryModelInterface.AddFiberServiceEInvoicingOrderQueueItem(orderId, serviceId,
                invoiceCustomerType: (int?)Parameter.CustomerInvoiceIdentity?.CustomerType, invoicePec: Parameter.CustomerInvoiceIdentity?.InvoicePec, sdiCode: Parameter.CustomerInvoiceIdentity?.SdiCode);

            return new ServiceOrderResult
            {
                OrderId = orderId,
                ServiceId = serviceId,
                EInvoicingOrderQueueItemId = eInvoicingOrderQueueItemId
            };
        }

        private ServiceOrderResult CreateRenewAsIsOrder(int serviceId)
        {
            // gather renewed service data

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
            List<ReadModel.FiberServiceAdditionalService> additionalServices = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId);
            List<ReadModel.FiberServiceAppliedDiscount> appliedDiscounts = deliveryReadModelInterface.GetFiberServiceAppliedDiscounts(serviceId).Where(discount => discount.IsCurrent).ToList();
            List<ReadModel.FiberServiceAppliedExtraCost> appliedExtraCosts = deliveryReadModelInterface.GetFiberServiceAppliedExtraCosts(serviceId).Where(extraCost => extraCost.IsCurrent).ToList();
            List<ReadModel.FiberServiceReferral> serviceReferralsToApply = deliveryReadModelInterface.GetFiberServiceReferrals(referrerServiceId: serviceId).Where(referral => referral.IsEffective && !referral.IsFinalized).ToList();

            DateTime currentlyBilledCycleStartDate = service.GetCurrentlyBilledCycleStartDate();
            List<ReadModel.FiberServiceAdditionalService> additionalServicesToBill = FiberServiceBillingCycleUtility.GetBillableAdditionalServices(additionalServices, currentlyBilledCycleStartDate);
            List<ReadModel.FiberServiceAppliedExtraCost> extraCostsToBill = FiberServiceBillingCycleUtility.GetBillableExtraCosts(appliedExtraCosts);

            // init utils
            var catalogResolver = new CatalogResolver(commReadModelInterface);
            var orderFactory = FiberOrderFactory.ForService(serviceId, commReadModelInterface)
                .SetSalesArea(service.FiberServiceOrderCustomerTypeId, technoCommReadModelInterface)
                .SetCustomer(service.CustomerID, technoCustReadModelInterface);

            // gather service/order items
            List<ServiceOrderItem> serviceOrderItems = ServiceOrderContents.FromService(service, additionalServicesToBill, extraCostsToBill).ToRenewItems(catalogResolver.GetCatalog);

            // gather service/order discounts
            ServiceOrderDiscountMatcher discountMatcher = ServiceOrderDiscountMatchingContext.FromService(service, appliedDiscounts).GetMatcher(commReadModelInterface);

            List<DiscountToApply> allDiscountsToApply = discountMatcher.GetRenewDiscounts(serviceOrderItems);
            List<OrderDiscountToApply> orderDiscountsToApply = GetOrderDiscountsToApply(allDiscountsToApply);

            // Stop&Go discount
            var allStopGo = deliveryReadModelInterface.GetStopGoSummary(serviceId, true).HistoryStopGo;
            var currentBillingCycleStopGo = allStopGo.FirstOrDefault(sg =>
                (sg.Status == ReadModel.Enums.StopGoRowStatus.IsDone || sg.Status == ReadModel.Enums.StopGoRowStatus.IsDoneInThePast)
                && !sg.IsDeleted
                && !sg.BilledDate.HasValue
                && sg.StopDate < processingDateUtc.ToLocalTime()
            );

            decimal stopGoDiscount = 0;
            if (currentBillingCycleStopGo != null)
            {
                decimal orderTotalValue = Math.Max(serviceOrderItems.Sum(item => item.Price * service.Duration) - allDiscountsToApply.Sum(discount => discount.Amount), 0);

                foreach (ServiceOrderItem item in serviceOrderItems)
                {
                    if (StopGoDiscountProductsExcluded.Contains(item.Product.ProductCode)) continue;

                    decimal discountAmount = allDiscountsToApply.Where(discount => discount.ProductCode == item.Product.ProductCode).Sum(discount => discount.UnitaryAmount);
                    decimal itemDiscountedPrice = Math.Max(item.Price - discountAmount, 0);

                    stopGoDiscount += itemDiscountedPrice;
                }

                if (stopGoDiscount > orderTotalValue) // Shouldn't be...
                    stopGoDiscount = orderTotalValue;
            }

            ServiceOrderReferralDiscount referralDiscount = null;
            if (serviceReferralsToApply.Count > 0)
            {
                referralDiscount = ServiceOrderReferralDiscount.Get(catalogResolver, discountTypes.Value, service, baseReferral: serviceReferralsToApply.OrderBy(referral => referral.EffectiveOnUtc).First());

                if (referralDiscount != null)
                {
                    decimal nonDiscountableOrderAmount = serviceOrderItems.Where(item => nonDiscountableProductCodes.Contains(item.Product.ProductCode)).Sum(item => item.Price * service.Duration);
                    decimal discountableOrderAmount = serviceOrderItems.Sum(item => item.Price * service.Duration) - nonDiscountableOrderAmount - allDiscountsToApply.Sum(discount => discount.Amount) - stopGoDiscount;

                    referralDiscount.ApplyReferrals(serviceReferralsToApply, discountableOrderAmount, isFullDiscountAllowed: true);
                }
            }

            // insert renew order & order items

            DTO.ArubaOrder order = orderFactory.CreateOrderDto(orderDate: processingDateUtc.ToLocalTime(), ipAddress: ClientIP, vatRateCode: service.OrderVatRateCode);
            int orderId = InsertOrder(order);

            foreach (ServiceOrderItem orderItem in serviceOrderItems)
            {
                decimal baseCost = orderItem.Price * service.Duration;
                decimal inlineDiscountAmount = allDiscountsToApply.Where(discount => discount.DiscountProductCode == null && discount.ProductCode == orderItem.Product.ProductCode).Sum(discount => discount.Amount);
                decimal cost = Math.Max(baseCost - inlineDiscountAmount, 0);

                DTO.ArubaOrderItem orderItemToInsert = orderFactory.CreateOrderItemDto(orderId, serviceId, orderItem.Product.ProductCode, cost, service.Duration, 1, true);

                if (nonAccountableProductCodes.Contains(orderItem.Product.ProductCode))
                {
                    orderItemToInsert.InvoiceClosedFlag = true;
                }

                InsertOrderItem(orderItemToInsert);
            }

            foreach (OrderDiscountToApply orderDiscount in orderDiscountsToApply)
            {
                DTO.ArubaOrderItem orderItemToInsert = orderFactory.CreateOrderItemDto(orderId, serviceId, orderDiscount.ProductCode, -orderDiscount.Amount, 0, 1, true);
                InsertOrderItem(orderItemToInsert);
            }

            if (stopGoDiscount > 0)
            {
                DTO.ArubaOrderItem orderItemToInsert = orderFactory.CreateOrderItemDto(orderId, serviceId, StopGoDiscountProductCode, -stopGoDiscount, 0, 1, true);
                InsertOrderItem(orderItemToInsert);
            }

            if (referralDiscount?.AppliedAmount > 0)
            {
                DTO.ArubaOrderItem orderItemToInsert = orderFactory.CreateOrderItemDto(orderId, serviceId, referralDiscount.DiscountProductCode, price: -referralDiscount.AppliedAmount, duration: 0, quantity: 1, isRenew: true);
                InsertOrderItem(orderItemToInsert);
            }

            technoCommModelInterface.SetConnectivityOrderMigrationCode(orderId, service.MigrationCode);

            bool isVoiceSummaryNeeded = service.VoiceAdditionalServiceId.HasValue;
            technoCommModelInterface.UpdateElaborataFromRegistroChiamate(orderId, elaborata: !isVoiceSummaryNeeded, numeroTentativiElaborazioni: 0);

            // update renewed service data

            deliveryModelInterface.SetFiberServicePendingRenewOrderId(serviceId, orderId);

            foreach (ReadModel.FiberServiceAdditionalService additionalServiceToBill in additionalServicesToBill)
            {
                if (!additionalServiceToBill.FirstBilledOnUtc.HasValue && additionalServiceToBill.LinkedAdditionalServiceId.HasValue)
                {
                    deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(additionalServiceToBill.AdditionalServiceId, currentlyBilledCycleStartDate);
                }

                deliveryModelInterface.SetFiberServiceAdditionalServiceLastBilling(additionalServiceToBill.AdditionalServiceId, currentlyBilledCycleStartDate);
            }

            foreach (ReadModel.FiberServiceAppliedExtraCost extraCostToBill in extraCostsToBill)
            {
                int appliedDuration = (extraCostToBill.AppliedDuration ?? 0) + service.Duration; // NOTE: for now we have only 1 month billing cycles, so it's safe, but if in the future we would need to introduce longer billing cycles, then this must be changed as it can happen that the end of extra cost period will not align with billing cycle

                deliveryModelInterface.SetFiberServiceAppliedExtraCost(serviceId, extraCostToBill.ExtraCostTypeId, appliedDuration, isCurrent: true);
            }

            if (stopGoDiscount > 0)
            {
                deliveryModelInterface.UpdateStopGoWithBilledDateAndDiscount(currentBillingCycleStopGo.Id, processingDateUtc, stopGoDiscount, orderId);
            }

            foreach (DiscountToApply discountToApply in allDiscountsToApply)
            {
                ReadModel.FiberServiceAppliedDiscount appliedDiscount = appliedDiscounts.SingleOrDefault(discount => discount.DiscountCode == (discountToApply.DiscountContext ?? discountToApply.DiscountCode));

                string appliedDiscountCode = appliedDiscount?.DiscountCode ?? discountToApply.DiscountCode;
                int appliedDuration = discountToApply.Duration ?? 0;
                int? totalAppliedDuration = (appliedDiscount?.AppliedDuration ?? 0) + appliedDuration;
                DateTime discountStartDate = appliedDiscount?.StartDate ?? currentlyBilledCycleStartDate;
                int? remainingApplyDuration = discountToApply.RecurringApplicabilityDuration.HasValue ? (int?)(discountToApply.RecurringApplicabilityDuration.Value - totalAppliedDuration.Value) : null;
                DateTime? discountEndDate = FiberServiceBillingCycleUtility.GetAppliedDiscountEndDate(currentlyBilledCycleStartDate.AddMonths(appliedDuration), remainingApplyDuration, service.Duration);

                if (totalAppliedDuration == 0)
                {
                    totalAppliedDuration = null;
                }

                if (appliedDiscount != null)
                {
                    deliveryModelInterface.SetFiberServiceAppliedDiscount(serviceId, appliedDiscountCode, totalAppliedDuration, true, discountStartDate, discountEndDate);
                }
                else
                {
                    deliveryModelInterface.AddFiberServiceAppliedDiscount(serviceId, appliedDiscountCode, totalAppliedDuration, true, discountStartDate, discountEndDate);
                }
            }

            if (referralDiscount?.AppliedAmount > 0)
            {
                referralDiscount.UpdateReferralsBalance(deliveryModelInterface, processingDateUtc);
            }

            if (Parameter.RenewJobId.HasValue && !deliveryModelInterface.SetFiberServiceRenewJobOrderId(Parameter.RenewJobId.Value, orderId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_JOBNOTVALID);
            }

            int eInvoicingOrderQueueItemId = deliveryModelInterface.AddFiberServiceEInvoicingOrderQueueItem(orderId, serviceId, isRenew: true);

            return new ServiceOrderResult
            {
                OrderId = orderId,
                ServiceId = serviceId,
                EInvoicingOrderQueueItemId = eInvoicingOrderQueueItemId
            };
        }

        private List<OrderDiscountToApply> GetOrderDiscountsToApply(List<DiscountToApply> discountsToApply)
        {
            return discountsToApply
                .Where(discount => discount.DiscountProductCode != null)
                .GroupBy(discount => new { DiscountProductCode = discount.DiscountProductCode, IsVoucher = discount.IsVoucher })
                .Select(groupedDiscounts => new OrderDiscountToApply
                {
                    ProductCode = groupedDiscounts.Key.DiscountProductCode,
                    Amount = groupedDiscounts.Sum(discount => discount.Amount)
                })
                .ToList();
        }

        private int InsertOrder(DTO.ArubaOrder order)
        {
            DTO.TransationResult orderSaveResult = technoCommModelInterface.InsertOrder(order);
            if (orderSaveResult.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar(orderSaveResult.DescErrore));
            }

            return orderSaveResult.ReturnValue;
        }

        private int InsertOrderItem(DTO.ArubaOrderItem orderItem)
        {
            DTO.TransationResult orderItemSaveResult = technoCommModelInterface.InsertItem(orderItem);
            if (orderItemSaveResult.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar(orderItemSaveResult.DescErrore));
            }

            return orderItemSaveResult.ReturnValue;
        }

        public override void Reverse()
        {
            var reverseErrors = new List<WorkflowOperationException>();

            try
            {
                technoCommModelInterface?.RollbackTransaction();
            }
            catch (Exception ex)
            {
                reverseErrors.Add(new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_REVERSE_ROLLBACKFAILURE.AddPar("Technorail"), ex));
            }

            try
            {
                deliveryModelInterface?.RollbackTransaction();
            }
            catch (Exception ex)
            {
                reverseErrors.Add(new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_REVERSE_ROLLBACKFAILURE.AddPar("ArubaDelivery"), ex));
            }

            try
            {
                voucherBroker?.RevertUsage();
            }
            catch (WorkflowOperationException ex)
            {
                reverseErrors.Add(ex);
            }

            if (reverseErrors.Count > 0)
            {
                string details = string.Join(", ", reverseErrors.Select(error => $"{error.MessageCode.Code} ({error.Message})"));
                List<Exception> exceptions = reverseErrors.Where(error => error.SystemException != null).Select(error => error.SystemException).ToList();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_REVERSEFAILURE.AddPar(details), new AggregateException(exceptions));
            }
        }

        class OrderDiscountToApply
        {
            public string ProductCode { get; set; }
            public decimal Amount { get; set; }
        }

        class PurchaseReferral
        {
            public int ReferringServiceId { get; set; }
            public int ReferralCampaignId { get; set; }
        }

        class ServiceOrderResult
        {
            public int OrderId { get; set; }
            public int ServiceId { get; set; }
            public int EInvoicingOrderQueueItemId { get; set; }

            public DTO.ServiceOrderToProcess ToServiceOrderToProcess() => new DTO.ServiceOrderToProcess
            {
                OrderId = OrderId,
                ServiceId = ServiceId
            };
        }
    }
}