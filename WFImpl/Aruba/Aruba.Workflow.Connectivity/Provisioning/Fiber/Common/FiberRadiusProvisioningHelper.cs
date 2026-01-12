using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Radius = Aruba.Interfaces.Connectivity.Radius;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    class FiberRadiusProvisioningHelper
    {
        private static readonly DTO.Enums.FiberServiceEventType[][] GroupingProvisioningEvents =
        {
            new[] { DTO.Enums.FiberServiceEventType.RadiusUserCreateFailed },
            new[] { DTO.Enums.FiberServiceEventType.RadiusUserDeleted, DTO.Enums.FiberServiceEventType.RadiusUserDeleteFailed },
            new[] { DTO.Enums.FiberServiceEventType.StaticIpv4Activated, DTO.Enums.FiberServiceEventType.StaticIpv4ActivationFailed },
            new[] { DTO.Enums.FiberServiceEventType.StaticIpv6Activated, DTO.Enums.FiberServiceEventType.StaticIpv6ActivationFailed },
            new[] { DTO.Enums.FiberServiceEventType.StaticIpv6Deactivated, DTO.Enums.FiberServiceEventType.StaticIpv6DeactivationFailed },
            new[] { DTO.Enums.FiberServiceEventType.CgnatActivated, DTO.Enums.FiberServiceEventType.CgnatActivationFailed },
            new[] { DTO.Enums.FiberServiceEventType.CgnatDeactivated, DTO.Enums.FiberServiceEventType.CgnatDeactivationFailed }
        };

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;

        public FiberRadiusProvisioningHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;

            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public void StoreOperation(FiberRadiusProvisioningOperation operation)
        {
            try
            {
                var currentOperation = new DTO.FiberServiceOperation
                {
                    RequestDateUtc = operation.ProvisioningDateUtc,
                    RequestSuccess = operation.ProvisioningResult != null,
                    RequestPayload = operation.ProvisioningResult?.RequestPayload,
                    RequestContent = operation.ProvisioningResult?.RequestContent,
                    ResponseSuccess = operation.ProvisioningResult?.IsSuccess ?? false,
                    ResponsePayload = operation.ProvisioningResult?.ResponsePayload,
                    ResponseContent = operation.ProvisioningResult?.ResponseContent,
                    ResponseReasonCode = operation.ProvisioningResult != null && !operation.ProvisioningResult.IsSuccess && string.IsNullOrWhiteSpace(operation.ProvisioningResult.FaultMessage) ? $"HTTP{(int)operation.ProvisioningResult.ResponseStatus}" : null,
                    ResponseReasonMessage = operation.ProvisioningResult != null && !operation.ProvisioningResult.IsSuccess && string.IsNullOrWhiteSpace(operation.ProvisioningResult.FaultMessage) ? $"HTTP{(int)operation.ProvisioningResult.ResponseStatus} - {operation.ProvisioningResult.ResponseStatus}" : operation.ProvisioningResult?.FaultMessage,
                    ProcessingSessionId = operation.ProvisioningRequest.SessionID,
                    ProcessingMessageId = operation.ProvisioningRequest.MessageId,
                    ProcessingAttempt = 1,
                    ProcessingManualExecution = !operation.IsAutomaticExecution,
                    ProcessingSuccess = operation.IsSuccess,
                    ProcessingDetails = ProcessingErrorUtility.GetDescription(operation.ProvisioningErrorCode, operation.ProvisioningException)
                };

                ReadModel.FiberServiceOperation previousOperation = null;
                if (operation.IsAutomaticExecution && GroupingProvisioningEvents.SelectMany(group => group).Contains(operation.EventType))
                {
                    previousOperation = GetPreviousOperation(operation);
                }

                serviceOperationHelper.AddOrMergeOperation(operation.WorkOrderId, operation.EventType, currentOperation, previousOperation);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_OPERATIONSTOREFAILURE, ex);
            }
        }

        private ReadModel.FiberServiceOperation GetPreviousOperation(FiberRadiusProvisioningOperation operation)
        {
            ReadModel.FiberServiceOperation previousOperation = null;

            List<ReadModel.FiberServiceOperation> serviceOperations = deliveryReadModelInterface.GetFiberServiceOperations(null, operation.WorkOrderId, null, null, "RequestDateUtc", "DESC")
                .Operations.Where(op => string.IsNullOrWhiteSpace(op.RequestNotificationId)).ToList();

            IEnumerable<int> eventsInGroup = GroupingProvisioningEvents.Where(group => group.Contains(operation.EventType)).SelectMany(group => group.Select(ev => (int)ev));
            if (eventsInGroup.Any())
            {
                previousOperation = serviceOperations.FirstOrDefault(op => eventsInGroup.Contains((int)op.EventType));
            }

            return previousOperation;
        }
    }

    class FiberRadiusProvisioningOperation
    {
        public int WorkOrderId { get; set; }
        public DTO.Enums.FiberServiceEventType EventType => IsSuccess ? SuccessEventType : FailureEventType;
        public bool IsAutomaticExecution { get; set; }
        public bool? IsEffective { get; set; }
        public bool IsSuccess => ProvisioningErrorCode == null && (IsEffective == false || (IsEffective == true && ProvisioningResult != null && ProvisioningResult.IsSuccess));
        public DateTime ProvisioningDateUtc { get; set; }
        public Radius.ApiResult ProvisioningResult { get; set; }
        public MessageBrokerRequest ProvisioningRequest { get; set; }
        public MessageCode ProvisioningErrorCode { get; set; }
        public Exception ProvisioningException { get; set; }
        public DTO.Enums.FiberServiceEventType SuccessEventType { get; set; }
        public DTO.Enums.FiberServiceEventType FailureEventType { get; set; }
    }
}