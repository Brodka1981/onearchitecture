using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using DTO = Aruba.Business.DTO;
using MessageNet = Aruba.Interfaces.Connectivity.MessageNet;
using ReadModel = Aruba.Business.ReadModel;
using ACS = Aruba.Interfaces.Connectivity.Acs;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common
{
    public class FiberVoiceProvisioningHelper
    {
        private readonly string networkShareLocation = ConfigurationManager.AppSettings["CustomerDocumentPath"];

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private readonly ServiceOperationHelper serviceOperationHelper;

        public FiberVoiceProvisioningHelper(DELIVERY_ModelInterface deliveryModelInterface, DELIVERY_ReadModelInterface deliveryReadModelInterface)
        {
            this.deliveryModelInterface = deliveryModelInterface;
            this.deliveryReadModelInterface = deliveryReadModelInterface;

            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public int GetOrCreateVoiceWorkOrder(DTO.FiberServiceWorkOrder workOrder)
        {
            var existingWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(workOrder.FiberServiceId.Value, workOrder.Type);
            if (existingWorkOrder != null)
                return existingWorkOrder.WorkOrderId;

            var workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(workOrder);
            return workOrderId;
        }

        #region Operation

        public ReadModel.FiberServiceOperation GetLatestOperation(int workOrderId, params ReadModel.Enums.FiberServiceEventType[] eventTypes)
        {
            var previousOperations = deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId, null, null, "RequestDateUtc", "DESC").Operations;
            return previousOperations.FirstOrDefault(op => eventTypes.Contains(op.EventType));
        }

        public DTO.FiberServiceOperation AppendWorkOrderOperation(int workOrderId, IList<ReadModel.Enums.FiberServiceEventType> appendToEventTypes, DTO.Enums.FiberServiceEventType eventType, DTO.FiberServiceOperation operation)
        {
            ReadModel.FiberServiceOperation previousOperation = null;

            if (appendToEventTypes != null && appendToEventTypes.Any())
            {
                previousOperation = GetLatestOperation(workOrderId, appendToEventTypes.ToArray());
            }

            serviceOperationHelper.AddOrMergeOperation(workOrderId, eventType, operation, previousOperation);

            return operation;
        }

        public DTO.FiberServiceOperation AddOperationResult(IWorkflowBase parentWorkflow, int workOrderId, MessageNet.ApiResult result,
            DTO.Enums.FiberServiceEventType successEventType, DTO.Enums.FiberServiceEventType errorEventType,
            Exception exception = null, string details = null)
        {
            var eventType = result.IsSuccess ? successEventType : errorEventType;
            return AddOperationResult(parentWorkflow, workOrderId, result, result.IsSuccess, eventType, exception, details);
        }

        public DTO.FiberServiceOperation AddOperationResult(IWorkflowBase parentWorkflow, int workOrderId, MessageNet.ApiResult result,
            bool isSuccess, DTO.Enums.FiberServiceEventType eventType, Exception exception = null, string details = null)
        {
            try
            {
                var exceptionString = exception == null ? string.Empty : $"{Environment.NewLine}{exception?.ToString()}";

                var responseReason = string.Empty;
                var operation = new DTO.FiberServiceOperation
                {
                    RequestDateUtc = DateTime.UtcNow,
                    RequestNotificationId = Guid.NewGuid().ToString(), //$"Order{rechargeOrder.OrderId}",
                    RequestNotificationDateUtc = DateTime.UtcNow,

                    RequestSuccess = true,
                    RequestPayload = result?.RequestRawMasked,
                    RequestContent = result?.RequestRawMasked,

                    ResponseSuccess = isSuccess,
                    ResponseReasonCode = string.Empty,
                    ResponseReasonMessage = responseReason,
                    ResponsePayload = (result?.ResponseRaw ?? string.Empty) + exceptionString,
                    ResponseContent = result?.ResponseContentPretty,

                    ProcessingSessionId = parentWorkflow.Message.SessionID,
                    ProcessingMessageId = parentWorkflow.Message.MessageId,
                    ProcessingManualExecution = false,
                    ProcessingAttempt = 1,
                    ProcessingSuccess = result.IsSuccess,
                    ProcessingDetails = details
                };

                var previousOperation = GetLatestOperation(workOrderId, (ReadModel.Enums.FiberServiceEventType)eventType);
                serviceOperationHelper.AddOrMergeOperation(workOrderId, eventType, operation, previousOperation);

                return operation;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONSTOREFAILURE, ex);
            }
        }

        public DTO.FiberServiceOperation AddOperationResult(IWorkflowBase parentWorkflow, int workOrderId, ACS.ApiResult result,
            DTO.Enums.FiberServiceEventType successEventType, DTO.Enums.FiberServiceEventType errorEventType,
            Exception exception = null, string details = null)
        {
            var eventType = result.IsSuccess ? successEventType : errorEventType;
            return AddOperationResult(parentWorkflow, workOrderId, result, result.IsSuccess, eventType, exception, details);
        }

        public DTO.FiberServiceOperation AddOperationResult(IWorkflowBase parentWorkflow, int workOrderId, ACS.ApiResult result,
            bool isSuccess, DTO.Enums.FiberServiceEventType eventType, Exception exception = null, string details = null)
        {
            try
            {
                var exceptionString = exception == null ? string.Empty : $"{Environment.NewLine}{exception?.ToString()}";

                var responseReason = string.Empty;
                var operation = new DTO.FiberServiceOperation
                {
                    RequestDateUtc = DateTime.UtcNow,
                    RequestNotificationId = Guid.NewGuid().ToString(), //$"Order{rechargeOrder.OrderId}",
                    RequestNotificationDateUtc = DateTime.UtcNow,

                    RequestSuccess = true,
                    RequestPayload = result?.RequestPayload,
                    RequestContent = result?.RequestContent,

                    ResponseSuccess = isSuccess,
                    ResponseReasonCode = string.Empty,
                    ResponseReasonMessage = responseReason,
                    ResponsePayload = (result?.ResponsePayload ?? string.Empty) + exceptionString,
                    ResponseContent = result?.ResponseContent,

                    ProcessingSessionId = parentWorkflow.Message.SessionID,
                    ProcessingMessageId = parentWorkflow.Message.MessageId,
                    ProcessingManualExecution = false,
                    ProcessingAttempt = 1,
                    ProcessingSuccess = result.IsSuccess,
                    ProcessingDetails = details
                };

                var previousOperation = GetLatestOperation(workOrderId, (ReadModel.Enums.FiberServiceEventType)eventType);
                serviceOperationHelper.AddOrMergeOperation(workOrderId, eventType, operation, previousOperation);

                return operation;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONSTOREFAILURE, ex);
            }
        }

        public DTO.FiberServiceOperation AddOperation(IWorkflowBase parentWorkflow, int workOrderId, string content, bool isSuccess,
            DTO.Enums.FiberServiceEventType eventType, Exception exception = null, string details = null)
        {
            try
            {
                var exceptionString = exception == null ? string.Empty : $"{Environment.NewLine}{exception?.ToString()}";

                var responseReason = string.Empty;
                var operation = new DTO.FiberServiceOperation
                {
                    RequestDateUtc = DateTime.UtcNow,
                    RequestNotificationId = Guid.NewGuid().ToString(), //$"Order{rechargeOrder.OrderId}",
                    RequestNotificationDateUtc = DateTime.UtcNow,

                    RequestSuccess = true,
                    RequestPayload = content,
                    RequestContent = content,

                    ResponseSuccess = isSuccess,
                    ResponseReasonCode = string.Empty,
                    ResponseReasonMessage = responseReason,
                    ResponsePayload = exceptionString,
                    ResponseContent = string.Empty,

                    ProcessingSessionId = parentWorkflow.Message.SessionID,
                    ProcessingMessageId = parentWorkflow.Message.MessageId,
                    ProcessingManualExecution = false,
                    ProcessingAttempt = 1,
                    ProcessingSuccess = isSuccess,
                    ProcessingDetails = details
                };

                var previousOperation = GetLatestOperation(workOrderId, (ReadModel.Enums.FiberServiceEventType)eventType);
                serviceOperationHelper.AddOrMergeOperation(workOrderId, eventType, operation, previousOperation);

                return operation;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONSTOREFAILURE, ex);
            }
        }

        #endregion

        public DateTime GetScheduledDeactivationDay(ReadModel.FiberService service, int voiceAdditionalServiceId)
        {
            if (service.DeactivationRequestedOnUtc.HasValue)
                return service.DeactivationRequestedOnUtc.Value.Date;

            var voiceAdditionalService = deliveryReadModelInterface.GetFiberServiceAdditionalServices(service.ServiceID)
                .Single(srv => srv.AdditionalServiceId == voiceAdditionalServiceId);

            DateTime nextBillingCycleDate = service.GetNextBillingCycleDate().Date;
            DateTime initialRenewDate = voiceAdditionalService.FirstBilledOnUtc.Value.ToLocalTime().Date;

            return nextBillingCycleDate < initialRenewDate ? initialRenewDate : nextBillingCycleDate;
        }

        public void ResetVoiceDocuments(int serviceId, string operatorName, ReadModel.FiberServiceVoice fiberServiceVoice)
        {
            var fiberServiceVoiceModules = deliveryReadModelInterface.GetFiberServiceVoiceModules(serviceId)
                .Where(x => x.MessageNetDocumentId == null);
            var customerDocumentFiles = fiberServiceVoice.ServiceCustomerDocumentId.HasValue
                ? deliveryReadModelInterface.GetCustomerDocumentFilesDetail(fiberServiceVoice.ServiceCustomerDocumentId.Value,null)
                : new List<ReadModel.CustomerDocumentFileDetail>();

            foreach (var fiberServiceVoiceModule in fiberServiceVoiceModules)
            {
                deliveryModelInterface.SetFiberServiceVoiceModuleMessageNetDocumentId(fiberServiceVoiceModule.ModuleId, "XXX_DISCARDED_XXX");

                if (fiberServiceVoice.ServiceCustomerDocumentId.HasValue)
                {
                    deliveryModelInterface.UpdateCustomerDocumentFileStatus(fiberServiceVoiceModule.FileId,
                        fiberServiceVoice.ServiceCustomerDocumentId.Value,
                        DTO.Enums.CustomerDocumentFileStatus.Deleted,
                        operatorName, DateTime.UtcNow);
                }

                var customerDocumentFile = customerDocumentFiles.FirstOrDefault(x => x.CustomerDocumentFileId == fiberServiceVoiceModule.FileId);
                if (customerDocumentFile != null)
                {
                    var filePath = Path.Combine(networkShareLocation, customerDocumentFile.RepositoryFileName);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }
            }
        }
        
    }
}
