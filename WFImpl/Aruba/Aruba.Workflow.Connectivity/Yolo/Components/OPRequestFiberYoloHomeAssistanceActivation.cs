using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Yolo;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPRequestFiberYoloHomeAssistanceActivation : OperationBase<DTO.FiberYoloHomeAssistanceActivationRequest, ReadModel.FiberYoloServiceRequestResult, NullWorkflowOperationValidator<DTO.FiberYoloHomeAssistanceActivationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPRequestFiberYoloHomeAssistanceActivation(DTO.FiberYoloHomeAssistanceActivationRequest parameter) : base(parameter) { }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Yolo.Activation.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ModelInterface deliveryModelInterface;
        private CatalogResolver catalogResolver;
        private YoloProvisioningAgent provisioningAgent;

        private DateTime processingDateUtc;
        private int fiberServiceId;
        private ReadModel.FiberService fiberService;
        private ReadModel.FiberYoloHomeAssistanceService yoloService;

        public override void Run()
        {
            Result = new ReadModel.FiberYoloServiceRequestResult();

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            catalogResolver = new CatalogResolver(new COMM_ReadModelInterface(UserContext));
            provisioningAgent = new YoloProvisioningAgent(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            fiberServiceId = Parameter.FiberServiceId;

            try
            {
                fiberService = deliveryReadModelInterface.GetFiberService(fiberServiceId);
                yoloService = deliveryReadModelInterface.GetFiberYoloHomeAssistanceService(fiberServiceId: fiberServiceId);

                EnsureRequestAllowed();
                SaveRequest();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_ACTIVATION_REQUESTSAVEFAILURE.AddPar("HomeAssistance"), ex);
            }
        }

        private void EnsureRequestAllowed()
        {
            if (fiberService.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_YOLOSERVICE_ACTIVATION_FIBERNOTACTIVE.AddPar("HomeAssistance"));
            }

            if (yoloService?.ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated || yoloService?.ServiceStatus == ReadModel.Enums.ServiceStatuses.Activating)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_YOLOSERVICE_ACTIVATION_ALREADYREQUESTED.AddPar("HomeAssistance"));
            }
            else if (yoloService != null && yoloService.ServiceStatus != ReadModel.Enums.ServiceStatuses.Deactivated)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_YOLOSERVICE_ACTIVATION_ALREADYACTIVE.AddPar("HomeAssistance"));
            }
        }

        private void SaveRequest()
        {
            ReadModel.Catalog catalog = catalogResolver.GetCatalog();
            DateTime activationDate = fiberService.GetNextBillingCycleDate().Date;

            var serviceOrder = new DTO.FiberYoloHomeAssistanceOrder
            {
                EgonAddressId = Parameter.EgonAddressId,
                ProvinceCode = Parameter.ProvinceCode,
                ZipCode = Parameter.ZipCode,
                CityName = Parameter.CityName,
                AddressName = Parameter.AddressName,
                AddressNumber = Parameter.AddressNumber,
                AddressNumberExtension = Parameter.AddressNumberExtension
            };

            try
            {
                deliveryModelInterface.BeginTransaction();

                int additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(fiberServiceId, DTO.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance, DTO.Enums.ServiceStatus.ToBeActivated, instanceIndex: (yoloService?.InstanceIndex ?? 0) + 1);
                deliveryModelInterface.CreateFiberYoloHomeAssistanceService(additionalServiceId, serviceOrder);

                deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(additionalServiceId, firstBilledOnUtc: activationDate);
                if (fiberService.PriceListCode != catalog.PriceList.PriceListCode)
                {
                    deliveryModelInterface.SetFiberServiceAdditionalServicePriceListCode(additionalServiceId, catalog.PriceList.PriceListCode);
                }

                int workOrderId = provisioningAgent.StartHomeAssistanceActivation(fiberServiceId, additionalServiceId, startDate: activationDate, requestedOnUtc: processingDateUtc);

                deliveryModelInterface.AddFiberServiceOperation(workOrderId, DTO.Enums.FiberServiceEventType.YoloServiceActivationScheduled, new DTO.FiberServiceOperation
                {
                    RequestDateUtc = processingDateUtc,
                    RequestReasonMessage = string.Format(OperationReasonMessage, UserContext.UserName),
                    ProcessingSessionId = ParentWorkflow.Message.SessionID,
                    ProcessingMessageId = ParentWorkflow.Message.MessageId,
                    ProcessingAttempt = 1,
                    ProcessingManualExecution = true,
                    ProcessingSuccess = true
                });

                if (yoloService != null)
                {
                    int? lastChangeId = deliveryModelInterface.SetFiberServiceAdditionalServiceChanged(yoloService.AdditionalServiceId, yoloService.LastChangeId);
                    if (!lastChangeId.HasValue)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_ACTIVATION_STATECHANGED.AddPar("HomeAssistance"));
                    }
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        public override void Reverse()
        {
        }
    }
}