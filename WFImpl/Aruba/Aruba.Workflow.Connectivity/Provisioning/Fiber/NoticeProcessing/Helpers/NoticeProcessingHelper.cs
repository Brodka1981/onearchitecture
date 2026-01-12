using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Newtonsoft.Json;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers
{
    abstract class NoticeProcessingHelper<TOperationResult>
    {
        protected readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        protected readonly DELIVERY_ModelInterface deliveryModelInterface;

        public NoticeProcessingHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
            this.deliveryModelInterface = deliveryModelInterface;
        }

        protected abstract TOperationResult CreateOperationResult(NoticeProcessingResult processingResult, string notificationId);
        protected abstract NoticeProcessingResult CreateFailedProcessingResult(MessageCode messageCode, Exception processingException);

        public NoticeProcessingResult GetErrorResult(Exception error)
        {
            NoticeProcessingResult processingResult = null;

            if (error is NoticeProcessingException)
            {
                processingResult = ((NoticeProcessingException)error).ProcessingResult;
            }
            else if (error is WorkflowOperationException)
            {
                WorkflowOperationException wex = (WorkflowOperationException)error;
                processingResult = CreateFailedProcessingResult(wex.MessageCode, wex.SystemException);
            }
            else
            {
                processingResult = CreateFailedProcessingResult(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PROCESSINGFAILURE, error);
            }

            return processingResult;
        }

        public int? StoreOperation(NoticeProcessingOperation processingOperation)
        {
            if (!processingOperation.WorkOrderId.HasValue) return null;
            if (processingOperation.ProcessingResult == null) throw new ArgumentNullException(nameof(processingOperation.ProcessingResult));

            NoticeProcessingResult processingResult = processingOperation.ProcessingResult;

            try
            {
                string requestPayload = processingOperation.NotificationPayload is string
                    ? processingOperation.NotificationPayload.ToString()
                    : SerializePayload(processingOperation.NotificationPayload);

                string responsePayload = SerializePayload(CreateOperationResult(processingResult, processingOperation.NotificationId));

                var operation = new DTO.FiberServiceOperation
                {
                    RequestDateUtc = processingOperation.ProcessingDateUtc,
                    RequestNotificationId = processingOperation.NotificationId,
                    RequestNotificationDateUtc = processingOperation.NotificationDateUtc,
                    RequestSuccess = true,
                    RequestReasonCode = processingOperation.NotificationReasonCode,
                    RequestReasonMessage = processingOperation.NotificationReasonMessage,
                    RequestPayload = requestPayload,
                    RequestContent = requestPayload,
                    ResponseSuccess = processingResult.IsSuccess,
                    ResponseReasonCode = processingResult.ResultReasonCode,
                    ResponseReasonMessage = processingResult.ResultReasonMessage,
                    ResponsePayload = responsePayload,
                    ResponseContent = responsePayload,
                    ProcessingSessionId = processingOperation.ProcessingRequest.SessionID,
                    ProcessingMessageId = processingOperation.ProcessingRequest.MessageId,
                    ProcessingManualExecution = false,
                    ProcessingAttempt = 1,
                    ProcessingSuccess = processingResult.IsSuccess,
                    ProcessingDetails = processingResult.IsSuccess ? null : ProcessingErrorUtility.GetDescription(processingResult.MessageCode, processingResult.ProcessingException)
                };

                return deliveryModelInterface.AddFiberServiceOperation(processingOperation.WorkOrderId.Value, processingOperation.EventType, operation);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_OPERATIONSTOREFAILURE, ex);
            }
        }

        public TOperationResult StoreAndGetResult(NoticeProcessingOperation operation)
        {
            if (operation.ProcessingResult == null) throw new ArgumentNullException(nameof(operation.ProcessingResult));

            NoticeProcessingResult processingResult = operation.ProcessingResult;

            if (!processingResult.IsStored)
            {
                StoreOperation(operation);
            }

            return CreateOperationResult(processingResult, operation.NotificationId);
        }

        private static string SerializePayload(object payload)
        {
            if (payload == null) return null;

            string result;
            try
            {
                result = JsonConvert.SerializeObject(payload);
            }
            catch
            {
                result = null;
            }

            return result;
        }
    }

    class NoticeProcessingResult
    {
        public static readonly NoticeProcessingResult Success = new NoticeProcessingResult();
        public static readonly NoticeProcessingResult SuccessAndStored = new NoticeProcessingResult { IsStored = true };

        public bool IsSuccess => MessageCode == null;
        public MessageCode MessageCode { get; }
        public Exception ProcessingException { get; }
        public string ResultReasonCode { get; }
        public string ResultReasonMessage { get; }
        public bool IsStored { get; private set; }

        private NoticeProcessingResult() { }

        public NoticeProcessingResult(MessageCode messageCode, string resultReasonMessage, string resultReasonCode, Exception processingException = null)
        {
            if (messageCode == null) throw new ArgumentNullException(nameof(messageCode));
            if (string.IsNullOrWhiteSpace(resultReasonCode)) throw new ArgumentNullException(nameof(resultReasonCode));
            if (string.IsNullOrWhiteSpace(resultReasonMessage)) throw new ArgumentNullException(nameof(resultReasonMessage));

            MessageCode = messageCode;
            ProcessingException = processingException;
            ResultReasonCode = resultReasonCode;
            ResultReasonMessage = resultReasonMessage;
        }

        public void EnsureSuccess()
        {
            if (!IsSuccess)
            {
                throw new WorkflowOperationException(MessageCode, ProcessingException);
            }
        }
    }

    abstract class NoticeProcessingException : ApplicationException
    {
        public NoticeProcessingResult ProcessingResult { get; }

        protected NoticeProcessingException(MessageCode messageCode, string resultReasonMessage, string resultReasonCode)
            : base("An error has occured while processing notice. See ProcessingResult for details.")
        {
            ProcessingResult = new NoticeProcessingResult(messageCode, resultReasonMessage, resultReasonCode);
        }
    }

    class NoticeProcessingOperation
    {
        public int? WorkOrderId { get; set; }
        public DTO.Enums.FiberServiceEventType EventType { get; set; }
        public DateTime ProcessingDateUtc { get; set; }
        public string NotificationId { get; set; }
        public DateTime NotificationDateUtc { get; set; }
        public string NotificationReasonCode { get; set; }
        public string NotificationReasonMessage { get; set; }
        public object NotificationPayload { get; set; }
        public NoticeProcessingResult ProcessingResult { get; set; }
        public MessageBrokerRequest ProcessingRequest { get; set; }
    }
}