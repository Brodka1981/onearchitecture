using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.PacPal.Components
{
    public class OPCreateFiberPacPalService : OperationBase<DTO.CreateFiberPacPalServiceRequest, ReadModel.CreateFiberPacPalServiceResult, NullWorkflowOperationValidator<DTO.CreateFiberPacPalServiceRequest>>
    {
        public override bool CanReverse => false;
        public override bool CanRetry => false;

        public OPCreateFiberPacPalService(DTO.CreateFiberPacPalServiceRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private COMM_ReadModelInterface commReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;

        private ReadModel.Catalog catalog;
        private OwnerData ownerData;
        private FiberOrderFactory orderFactory;

        private ReadModel.FiberServiceTypeInfo pacPalFiberType;
        private ReadModel.FiberServiceProfile activationProfile;
        private string activationPop;
        private ReadModel.FiberServiceKit activationKit;
        private ReadModel.FiberProvinceInfo activationProvince;

        private DateTime processingDateUtc;

        private static readonly string OwnerLogin = ConfigurationManager.AppSettings.Get("Fiber.PacPal.OwnerLogin");
        private const string ValueNotAvailable = "N/A";

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            processingDateUtc = DateTime.UtcNow;

            try
            {
                SetProcessingContext();

                Result = CreateService();

                FinalizeProcessing();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_OPERATIONFAILURE, ex.ToString());
            }
        }

        private void SetProcessingContext()
        {
            var catalogResolver = new CatalogResolver(commReadModelInterface);
            catalog = catalogResolver.GetCatalog();

            ownerData = GetOwnerData(OwnerLogin);

            orderFactory = FiberOrderFactory.Create(commReadModelInterface)
                .SetSalesArea(ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra, technoCommReadModelInterface)
                .SetCustomer(ownerData.CustomerId, technoCustReadModelInterface);

            pacPalFiberType = deliveryReadModelInterface.GetFiberServiceTypes().Single(serviceType => serviceType.Type == ReadModel.Enums.FiberServiceType.PacPal);

            activationPop = Parameter.Pop.Trim().ToUpperInvariant();

            activationProfile = deliveryReadModelInterface.GetFiberServiceProfiles().SingleOrDefault(profile => profile.ProfileId == Parameter.ProfileId && profile.ConnectionType == ReadModel.Enums.FiberServiceConnectionType.OpenFiberPacPal);
            if (activationProfile == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_PROFILENOTFOUND);
            }

            if (!string.IsNullOrWhiteSpace(Parameter.Kit))
            {
                activationKit = deliveryReadModelInterface.GetFiberServiceKits().SingleOrDefault(kit => kit.Kit == Parameter.Kit.Trim() && kit.IsPacPalEnabled);
            }

            if (activationKit == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_KITNOTFOUND);
            }

            if (!string.IsNullOrWhiteSpace(Parameter.ProvinceCode))
            {
                activationProvince = technoCommReadModelInterface.GetFiberProvinces(provinceCode: Parameter.ProvinceCode.Trim(), isObsolete: false).SingleOrDefault();
            }

            if (activationProvince == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_PROVINCENOTFOUND);
            }
        }

        private ReadModel.CreateFiberPacPalServiceResult CreateService()
        {
            DTO.ArubaOrder order = orderFactory.CreateOrderDto(orderDate: processingDateUtc.ToLocalTime(), ipAddress: ClientIP);
            int orderId = orderFactory.InsertOrder(order, technoCommModelInterface);

            int serviceId;
            try
            {
                deliveryModelInterface.BeginTransaction();

                serviceId = InsertService(orderId);
                FakeServiceActivation(serviceId, orderId);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_SERVICENOTCREATED.AddPar(orderId), ex.ToString());
            }

            return new ReadModel.CreateFiberPacPalServiceResult
            {
                OrderId = orderId,
                ServiceId = serviceId
            };
        }

        private void FinalizeProcessing()
        {
            try
            {
                DTO.ArubaOrderItem orderItem = orderFactory.CreatePacPalOrderItemDto(Result.OrderId, Result.ServiceId, pacPalFiberType);
                orderFactory.InsertOrderItem(orderItem, technoCommModelInterface);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_FINALIZATIONINCOMPLETE.AddPar("inserting order item"), ex.ToString());
            }

            try
            {
                deliveryModelInterface.AddServiceOrdersToProcess(new DTO.ServiceOrderToProcess { OrderId = Result.OrderId, ServiceId = Result.ServiceId });
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_FINALIZATIONINCOMPLETE.AddPar("enqueueing service order to process"), ex.ToString());
            }
        }

        private int InsertService(int orderId)
        {
            int serviceId = deliveryModelInterface.CreateFiberService(new DTO.FiberService
            {
                CompanyId = UserContext.CompanyID,
                ProvisioningType = ProvisioningType.Fiber,
                ClassOfService = ClassOfService.Fiber,
                PriceListCode = catalog.PriceList.PriceListCode,
                OrderID = orderId,
                CustomerID = ownerData.CustomerId,
                LoginID = ownerData.LoginId,
                Login = ownerData.Login,
                CreatedOnUtc = processingDateUtc,
                ConnectivityStatus = ConnectivityServiceStatus.Activating,
                InternalStatus = ServiceStatus.Activating,
                ContactFirstName = ownerData.FirstName ?? ValueNotAvailable,
                ContactLastName = ownerData.LastName ?? ValueNotAvailable,
                ContactPhoneNumber = ownerData.PhoneNumber ?? ValueNotAvailable,
                ContactPhoneCountryCode = "IT",
                ActivationBuildingId = ValueNotAvailable,
                ActivationEgonAddressNumberId = null,
                ActivationCity = ValueNotAvailable,
                ActivationAddress = ValueNotAvailable,
                ActivationAddressNumber = ValueNotAvailable,
                ActivationProvinceCode = activationProvince.ProvinceCode.ToUpperInvariant(),
                ActivationZipCode = ValueNotAvailable,
                ActivationIstatCode = ValueNotAvailable,
                ActivationAppointmentDate = DateTime.Today,
                ActivationAppointmentStatus = FiberServiceActivationAppointmentStatus.DeliveryConfirmed,
                ActivationType = FiberServiceActivationType.NewActivation,
                Duration = 1,
                FiberServiceTypeCode = pacPalFiberType.Code,
                AreaCode = "AB",
                POP = activationPop,
                RouterTypeCode = null,
                SupportTypeCode = null,
                ActivationBillingTypeCode = null,
                ConnectionType = FiberServiceConnectionType.OpenFiberPacPal,
                ConnectionTypeVariant = null,
                EstimatedDownloadMbps = null,
                EstimatedUploadMbps = null
            });

            int ipv6additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(serviceId, FiberServiceAdditionalServiceType.StaticIpv6Address, ServiceStatus.ToBeActivated);
            deliveryModelInterface.SetFiberServiceStaticIpv6AdditionalService(serviceId, ipv6additionalServiceId);

            switch (Parameter.Ipv4AddressMode)
            {
                case FiberServiceIpv4AddressMode.PublicStatic:
                    int ipv4additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(serviceId, FiberServiceAdditionalServiceType.StaticIpv4Address, ServiceStatus.ToBeActivated);
                    deliveryModelInterface.SetFiberServiceStaticIpv4AdditionalService(serviceId, ipv4additionalServiceId);
                    break;

                case FiberServiceIpv4AddressMode.Cgnat:
                    deliveryModelInterface.SetFiberServiceCgnatEnabled(serviceId, true);
                    break;
            }

            deliveryModelInterface.SetFiberServiceOrderCustomerType(serviceId, (int)ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra);

            deliveryModelInterface.SetFiberServiceAutoSuspension(serviceId, false);
            deliveryModelInterface.SetFiberServiceAutoDeactivation(serviceId, false);

            return serviceId;
        }

        private void FakeServiceActivation(int serviceId, int orderId)
        {
            string uniqueId = $"PACPAL_{orderId}";
            string remoteId = Parameter.RemoteId.Trim();

            deliveryModelInterface.SetFiberServiceActivationOrderConfirmed(serviceId, processingDateUtc);
            deliveryModelInterface.SetFiberServiceActivationRequested(serviceId, processingDateUtc);

            deliveryModelInterface.SetFiberServiceOFServiceId(serviceId, remoteId);
            deliveryModelInterface.SetFiberServiceOFResourceId(serviceId, uniqueId);
            deliveryModelInterface.SetFiberServiceCosCode(serviceId, ValueNotAvailable);
            deliveryModelInterface.SetFiberServiceMigrationCode(serviceId, uniqueId);

            deliveryModelInterface.SetFiberServiceProvisioningParameters(
                serviceId: serviceId,
                profileId: activationProfile.ProfileId,
                pop: activationPop,
                kit: activationKit.Kit,
                uvlan: null,
                svlan: Parameter.Svlan,
                cvlan: Parameter.Cvlan
            );

            int activationWorkOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                OrderCodeOLO = uniqueId,
                Type = FiberServiceWorkOrderType.Activation,
                FiberServiceId = serviceId,
                OrderId = orderId,
                StartDateUtc = processingDateUtc,
                UpdateDateUtc = processingDateUtc,
                EndDateUtc = processingDateUtc,
                CompletionDateUtc = processingDateUtc.ToLocalTime().Date,
                Status = FiberServiceWorkOrderStatus.ActivationCompleted
            });

            deliveryModelInterface.SetFiberServiceActivationWorkOrderId(serviceId, activationWorkOrderId);

            deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(activationWorkOrderId, remoteId);

            deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(activationWorkOrderId, false);
            deliveryModelInterface.SetFiberServiceWorkOrderAcsProcessed(activationWorkOrderId, false);
        }

        private OwnerData GetOwnerData(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_OWNERNOTSPECIFIED);
            }

            int? loginId = technoCustReadModelInterface.GetIDLoginByLogin(login);
            if (!loginId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_OWNERDATAINCOMPLETE.AddPar(login, "IDLogin"));
            }

            ReadModel.LoginInfo loginInfo = technoCustReadModelInterface.GetLoginByLoginId(loginId.Value);
            if (loginInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_OWNERDATAINCOMPLETE.AddPar(login, "Login data"));
            }

            if (!loginInfo.IDAnagrafica.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_OWNERDATAINCOMPLETE.AddPar(login, "IDAnagrafica"));
            }

            ReadModel.Anagrafica customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(loginInfo.IDAnagrafica.Value);
            if (customer == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PACPAL_CREATE_OWNERDATAINCOMPLETE.AddPar(login, "Anagrafica data"));
            }

            var data = new OwnerData
            {
                CustomerId = loginInfo.IDAnagrafica.Value,
                LoginId = loginId.Value,
                Login = loginInfo.Login,
                FirstName = customer.Nome,
                LastName = customer.CognomeRs,
                PhoneNumber = customer.Cell
            };

            if (string.IsNullOrWhiteSpace(data.LastName))
            {
                data.LastName = null;
            }

            if (string.IsNullOrWhiteSpace(data.FirstName))
            {
                data.FirstName = data.LastName;
            }

            if (string.IsNullOrWhiteSpace(data.PhoneNumber))
            {
                data.PhoneNumber = null;
            }

            return data;
        }

        public override void Reverse()
        {
        }

        class OwnerData
        {
            public int LoginId { get; set; }
            public int CustomerId { get; set; }
            public string Login { get; set; }

            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string PhoneNumber { get; set; }
        }
    }
}
