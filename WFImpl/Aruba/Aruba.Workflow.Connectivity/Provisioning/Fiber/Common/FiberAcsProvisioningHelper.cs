using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using ACS = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    class FiberAcsProvisioningHelper
    {
        private static readonly DTO.Enums.FiberServiceEventType[] ProvisioningEventTypes = {
            DTO.Enums.FiberServiceEventType.AcsConfigurationCreateFailed,
            DTO.Enums.FiberServiceEventType.AcsConfigurationDeleteFailed,
            DTO.Enums.FiberServiceEventType.AcsConfigurationChecked,
            DTO.Enums.FiberServiceEventType.AcsConfigurationCheckFailed
        };

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;

        public FiberAcsProvisioningHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;

            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public void StoreOperation(FiberAcsProvisioningOperation operation)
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
                if (ProvisioningEventTypes.Contains(operation.EventType))
                {
                    previousOperation = GetPreviousOperation(operation);
                }

                serviceOperationHelper.AddOrMergeOperation(operation.WorkOrderId, operation.EventType, currentOperation, previousOperation);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_OPERATIONSTOREFAILURE, ex);
            }
        }

        private ReadModel.FiberServiceOperation GetPreviousOperation(FiberAcsProvisioningOperation operation)
        {
            List<ReadModel.FiberServiceOperation> serviceOperations = deliveryReadModelInterface.GetFiberServiceOperations(null, operation.WorkOrderId, null, null, "RequestDateUtc", "DESC")
                .Operations.Where(op => string.IsNullOrWhiteSpace(op.RequestNotificationId)).ToList();

            ReadModel.FiberServiceOperation previousOperation = null;
            switch (operation.EventType)
            {
                case DTO.Enums.FiberServiceEventType.AcsConfigurationCreateFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationCreated || op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationCreateFailed);
                    break;

                case DTO.Enums.FiberServiceEventType.AcsConfigurationDeleteFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationDeleted || op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationDeleteFailed);
                    break;

                case DTO.Enums.FiberServiceEventType.AcsConfigurationChecked:
                case DTO.Enums.FiberServiceEventType.AcsConfigurationCheckFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationChecked || op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationCheckFailed);
                    break;
            }

            return previousOperation;
        }
    }

    class FiberAcsProvisioningOperation
    {
        public int WorkOrderId { get; set; }
        public DTO.Enums.FiberServiceEventType EventType => IsSuccess ? SuccessEventType : FailureEventType;
        public bool IsAutomaticExecution { get; set; }
        public bool? IsEffective { get; set; }
        public bool IsSuccess => ProvisioningErrorCode == null && (IsEffective == false || (IsEffective == true && ProvisioningResult != null && ProvisioningResult.IsSuccess));
        public DateTime ProvisioningDateUtc { get; set; }
        public ACS.ApiResult ProvisioningResult { get; set; }
        public MessageBrokerRequest ProvisioningRequest { get; set; }
        public MessageCode ProvisioningErrorCode { get; set; }
        public Exception ProvisioningException { get; set; }
        public DTO.Enums.FiberServiceEventType SuccessEventType { get; set; }
        public DTO.Enums.FiberServiceEventType FailureEventType { get; set; }
    }
}