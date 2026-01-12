using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RadiusLog = Aruba.Interfaces.Connectivity.RadiusLog;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    class FiberRadiusLogProvisioningHelper
    {
        private static readonly DTO.Enums.FiberServiceEventType[] ProvisioningEventTypes = {
            DTO.Enums.FiberServiceEventType.RadiusUserChecked,
            DTO.Enums.FiberServiceEventType.RadiusUserCheckFailed
        };

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;

        public FiberRadiusLogProvisioningHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;

            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public void StoreOperation(FiberRadiusLogProvisioningOperation operation)
        {
            string responseContent = operation.ProvisioningResult?.ResponseContent ?? string.Empty;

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
                    ResponseContent = responseContent.Trim().StartsWith("{") || responseContent.Trim().StartsWith("[") ? responseContent : null,
                    ResponseReasonCode = operation.ProvisioningResult != null && !operation.ProvisioningResult.IsSuccess ? $"HTTP{(int)operation.ProvisioningResult.ResponseStatus}" : null,
                    ResponseReasonMessage = operation.ProvisioningResult != null && !operation.ProvisioningResult.IsSuccess ? $"HTTP{(int)operation.ProvisioningResult.ResponseStatus} - {operation.ProvisioningResult.ResponseStatus}" : null,
                    ProcessingSessionId = operation.ProvisioningRequest.SessionID,
                    ProcessingMessageId = operation.ProvisioningRequest.MessageId,
                    ProcessingAttempt = 1,
                    ProcessingManualExecution = !operation.IsAutomaticExecution,
                    ProcessingSuccess = operation.IsSuccess,
                    ProcessingDetails = ProcessingErrorUtility.GetDescription(operation.ProvisioningErrorCode, operation.ProvisioningException)
                };

                ReadModel.FiberServiceOperation previousOperation = null;
                if (ProvisioningEventTypes.Contains(operation.EventType))
                {
                    previousOperation = GetPreviousOperation(operation);
                }

                serviceOperationHelper.AddOrMergeOperation(operation.WorkOrderId, operation.EventType, currentOperation, previousOperation);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSLOGPROCESSING_OPERATIONSTOREFAILURE, ex);
            }
        }

        private ReadModel.FiberServiceOperation GetPreviousOperation(FiberRadiusLogProvisioningOperation operation)
        {
            List<ReadModel.FiberServiceOperation> serviceOperations = deliveryReadModelInterface.GetFiberServiceOperations(null, operation.WorkOrderId, null, null, "RequestDateUtc", "DESC").Operations;

            ReadModel.FiberServiceOperation previousOperation = null;
            switch (operation.EventType)
            {
                case DTO.Enums.FiberServiceEventType.RadiusUserChecked:
                case DTO.Enums.FiberServiceEventType.RadiusUserCheckFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.RadiusUserChecked || op.EventType == ReadModel.Enums.FiberServiceEventType.RadiusUserCheckFailed);
                    break;
            }

            return previousOperation;
        }
    }

    class FiberRadiusLogProvisioningOperation
    {
        public int WorkOrderId { get; set; }
        public DTO.Enums.FiberServiceEventType EventType => IsSuccess ? SuccessEventType : FailureEventType;
        public bool IsAutomaticExecution { get; set; }
        public bool? IsEffective { get; set; }
        public bool IsSuccess => ProvisioningErrorCode == null && (IsEffective == false || (IsEffective == true && ProvisioningResult != null && ProvisioningResult.IsSuccess));
        public DateTime ProvisioningDateUtc { get; set; }
        public RadiusLog.ApiResult ProvisioningResult { get; set; }
        public MessageBrokerRequest ProvisioningRequest { get; set; }
        public MessageCode ProvisioningErrorCode { get; set; }
        public Exception ProvisioningException { get; set; }
        public DTO.Enums.FiberServiceEventType SuccessEventType { get; set; }
        public DTO.Enums.FiberServiceEventType FailureEventType { get; set; }
    }
}