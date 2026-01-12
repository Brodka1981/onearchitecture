using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using ReadModelEnums = Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Connectivity
{
    public class OPUpdateFiberRouterDeliveryStatus : OperationBase<DTO.UpdateFiberRouterDeliveryStatusRequest, ReadModel.UpdateFiberRouterDeliveryStatusResult, NullWorkflowOperationValidator<DTO.UpdateFiberRouterDeliveryStatusRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPUpdateFiberRouterDeliveryStatus(DTO.UpdateFiberRouterDeliveryStatusRequest parameter) : base(parameter) { }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.RouterDelivery.StatusUpdate.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberServiceWorkOrder deliveryWorkOrder;
        private StatusUpdateInfo statusUpdateInfo;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            processingDateUtc = DateTime.UtcNow;
            serviceId = Parameter.ServiceId;

            try
            {
                SetProcessingContext();

                PerformUpdate();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_STATUSUPDATE_OPERATIONFAILURE, ex);
            }
        }

        private void SetProcessingContext()
        {
            deliveryWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.RouterDelivery);
            if (deliveryWorkOrder == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERDELIVERY_STATUSUPDATE_DELIVERYNOTPENDING);
            }

            statusUpdateInfo = GetStatusUpdateInfo(Parameter.Status);
            if (!statusUpdateInfo.AllowedSourceWorkOrderStatuses.Contains(deliveryWorkOrder.Status))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERDELIVERY_STATUSUPDATE_OPERATIONNOTALLOWED.AddPar(deliveryWorkOrder.Status));
            }
        }

        private void PerformUpdate()
        {
            int deliveryWorkOrderId = deliveryWorkOrder.WorkOrderId;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateFiberServiceWorkOrder(deliveryWorkOrderId, statusUpdateInfo.TargetWorkOrderStatus, processingDateUtc);

                deliveryModelInterface.AddFiberServiceOperation(deliveryWorkOrderId, statusUpdateInfo.TargetEventType, new DTO.FiberServiceOperation
                {
                    RequestDateUtc = processingDateUtc,
                    RequestReasonMessage = string.Format(OperationReasonMessage, Parameter.Operator),
                    ProcessingSessionId = ParentWorkflow.Message.SessionID,
                    ProcessingMessageId = ParentWorkflow.Message.MessageId,
                    ProcessingAttempt = 1,
                    ProcessingManualExecution = false,
                    ProcessingSuccess = true
                });

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private static StatusUpdateInfo GetStatusUpdateInfo(DTO.Enums.FiberServiceWorkOrderStatus targetStatus)
        {
            switch (targetStatus)
            {
                case DTO.Enums.FiberServiceWorkOrderStatus.RouterDeliveryRequestSent:
                    return new StatusUpdateInfo
                    {
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.RouterDeliveryRequestSent,
                        TargetEventType = DTO.Enums.FiberServiceEventType.RouterDeliveryRequestSent,
                        AllowedSourceWorkOrderStatuses = new[] { ReadModelEnums.FiberServiceWorkOrderStatus.RouterDeliveryAllowed, ReadModelEnums.FiberServiceWorkOrderStatus.RouterDeliveryCanceled }
                    };

                case DTO.Enums.FiberServiceWorkOrderStatus.RouterDeliveryCompleted:
                    return new StatusUpdateInfo
                    {
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.RouterDeliveryCompleted,
                        TargetEventType = DTO.Enums.FiberServiceEventType.RouterDeliveryCompleted,
                        AllowedSourceWorkOrderStatuses = new[] { ReadModelEnums.FiberServiceWorkOrderStatus.RouterDeliveryRequestSent }
                    };

                case DTO.Enums.FiberServiceWorkOrderStatus.RouterDeliveryCanceled:
                    return new StatusUpdateInfo
                    {
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.RouterDeliveryCanceled,
                        TargetEventType = DTO.Enums.FiberServiceEventType.RouterDeliveryCanceled,
                        AllowedSourceWorkOrderStatuses = new[] { ReadModelEnums.FiberServiceWorkOrderStatus.RouterDeliveryAllowed, ReadModelEnums.FiberServiceWorkOrderStatus.RouterDeliveryRequestSent }
                    };

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERDELIVERY_STATUSUPDATE_UNSUPPORTEDTARGETSTATUS.AddPar(targetStatus));
            }
        }

        public override void Reverse()
        {
        }

        class StatusUpdateInfo
        {
            public DTO.Enums.FiberServiceWorkOrderStatus TargetWorkOrderStatus { get; set; }
            public DTO.Enums.FiberServiceEventType TargetEventType { get; set; }
            public ReadModelEnums.FiberServiceWorkOrderStatus[] AllowedSourceWorkOrderStatuses { get; set; }
        }
    }
}