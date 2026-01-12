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
    public class OPRequestFiberYoloCyberSecurityDeactivation : OperationBase<DTO.FiberYoloCyberSecurityDeactivationRequest, ReadModel.FiberYoloServiceRequestResult, NullWorkflowOperationValidator<DTO.FiberYoloCyberSecurityDeactivationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPRequestFiberYoloCyberSecurityDeactivation(DTO.FiberYoloCyberSecurityDeactivationRequest parameter) : base(parameter) { }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Yolo.Deactivation.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ModelInterface deliveryModelInterface;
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
            provisioningAgent = new YoloProvisioningAgent(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            fiberServiceId = Parameter.FiberServiceId;

            try
            {
                fiberService = deliveryReadModelInterface.GetFiberService(fiberServiceId);
                yoloService = deliveryReadModelInterface.GetFiberYoloCyberSecurityService(fiberServiceId: fiberServiceId);

                EnsureRequestAllowed();
                SaveRequest();
                NotifyCustomer();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_DEACTIVATION_REQUESTSAVEFAILURE.AddPar("CyberSecurity"), ex);
            }
        }

        private void EnsureRequestAllowed()
        {
            if (fiberService.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_YOLOSERVICE_DEACTIVATION_FIBERNOTACTIVE.AddPar("CyberSecurity"));
            }

            if (yoloService?.ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeDeactivated || yoloService?.ServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivating)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_YOLOSERVICE_DEACTIVATION_ALREADYREQUESTED.AddPar("CyberSecurity"));
            }
            else if (yoloService == null || yoloService.ServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_YOLOSERVICE_DEACTIVATION_ALREADYINACTIVE.AddPar("CyberSecurity"));
            }
        }

        private void SaveRequest()
        {
            int additionalServiceId = yoloService.AdditionalServiceId;
            DateTime deactivationDate = fiberService.GetNextBillingCycleDate().Date;

            try
            {
                deliveryModelInterface.BeginTransaction();

                int workOrderId  = provisioningAgent.StartCyberSecurityDeactivation(fiberServiceId, additionalServiceId, startDate: deactivationDate, requestedOnUtc: processingDateUtc);

                deliveryModelInterface.AddFiberServiceOperation(workOrderId, DTO.Enums.FiberServiceEventType.YoloServiceDeactivationScheduled, new DTO.FiberServiceOperation
                {
                    RequestDateUtc = processingDateUtc,
                    RequestReasonMessage = string.Format(OperationReasonMessage, Parameter.IsCustomerRequest ? UserContext.UserName : Parameter.Operator),
                    ProcessingSessionId = ParentWorkflow.Message.SessionID,
                    ProcessingMessageId = ParentWorkflow.Message.MessageId,
                    ProcessingAttempt = 1,
                    ProcessingManualExecution = true,
                    ProcessingSuccess = true
                });

                int? lastChangeId = deliveryModelInterface.SetFiberServiceAdditionalServiceChanged(yoloService.AdditionalServiceId, yoloService.LastChangeId);
                if (!lastChangeId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_ACTIVATION_STATECHANGED.AddPar("CyberSecurity"));
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private void NotifyCustomer()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberYoloEventToCustomer", new DTO.FiberYoloEventToCustomerNotification
            {
                FiberServiceId = fiberServiceId,
                YoloServiceId = yoloService.AdditionalServiceId,
                EventType = DTO.Enums.FiberServiceEventType.YoloServiceDeactivationScheduled,
                ServiceType = DTO.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus
            });
        }

        public override void Reverse()
        {
        }
    }
}