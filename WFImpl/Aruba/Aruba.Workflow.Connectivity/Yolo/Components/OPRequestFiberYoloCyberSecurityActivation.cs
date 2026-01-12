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
    public class OPRequestFiberYoloCyberSecurityActivation : OperationBase<DTO.FiberYoloCyberSecurityActivationRequest, ReadModel.FiberYoloServiceRequestResult, NullWorkflowOperationValidator<DTO.FiberYoloCyberSecurityActivationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPRequestFiberYoloCyberSecurityActivation(DTO.FiberYoloCyberSecurityActivationRequest parameter) : base(parameter) { }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Yolo.Activation.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ModelInterface deliveryModelInterface;
        private CatalogResolver catalogResolver;
        private YoloProvisioningAgent provisioningAgent;

        private DateTime processingDateUtc;
        private int fiberServiceId;
        private ReadModel.FiberService fiberService;
        private ReadModel.FiberYoloCyberSecurityService yoloService;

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
                yoloService = deliveryReadModelInterface.GetFiberYoloCyberSecurityService(fiberServiceId: fiberServiceId);

                EnsureRequestAllowed();
                SaveRequest();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_ACTIVATION_REQUESTSAVEFAILURE.AddPar("CyberSecurity"), ex);
            }
        }

        private void EnsureRequestAllowed()
        {
            if (fiberService.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_YOLOSERVICE_ACTIVATION_FIBERNOTACTIVE.AddPar("CyberSecurity"));
            }

            if (yoloService?.ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated || yoloService?.ServiceStatus == ReadModel.Enums.ServiceStatuses.Activating)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_YOLOSERVICE_ACTIVATION_ALREADYREQUESTED.AddPar("CyberSecurity"));
            }
            else if (yoloService != null && yoloService.ServiceStatus != ReadModel.Enums.ServiceStatuses.Deactivated)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_YOLOSERVICE_ACTIVATION_ALREADYACTIVE.AddPar("CyberSecurity"));
            }
        }

        private void SaveRequest()
        {
            ReadModel.Catalog catalog = catalogResolver.GetCatalog();
            DateTime activationDate = fiberService.GetNextBillingCycleDate().Date;

            var serviceOrder = new DTO.FiberYoloCyberSecurityOrder
            {
                SerialNumber1 = Parameter.SerialNumber1.Trim(),
                SerialNumber2 = Parameter.SerialNumber2?.Trim()
            };

            try
            {
                deliveryModelInterface.BeginTransaction();

                int additionalServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(fiberServiceId, DTO.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus, DTO.Enums.ServiceStatus.ToBeActivated, instanceIndex: (yoloService?.InstanceIndex ?? 0) + 1);
                deliveryModelInterface.CreateFiberYoloCyberSecurityService(additionalServiceId, serviceOrder);

                deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(additionalServiceId, firstBilledOnUtc: activationDate);
                if (fiberService.PriceListCode != catalog.PriceList.PriceListCode)
                {
                    deliveryModelInterface.SetFiberServiceAdditionalServicePriceListCode(additionalServiceId, catalog.PriceList.PriceListCode);
                }

                int workOrderId = provisioningAgent.StartCyberSecurityActivation(fiberServiceId, additionalServiceId, startDate: activationDate, requestedOnUtc: processingDateUtc);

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
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_ACTIVATION_STATECHANGED.AddPar("CyberSecurity"));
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