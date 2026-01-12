using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Schedulers.Helpers
{
    class Olo2oloProvisioningHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.Provisioning.Olo2olo.ApiUrl"];
        private static readonly string ApiToken = ConfigurationManager.AppSettings["Fiber.Provisioning.Olo2olo.ApiToken"];

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.Provisioning.Olo2olo.RequestTimeoutSec"].ToIntNull();

        private static readonly DTO.Enums.FiberServiceEventType[] ProvisioningFailureEventTypes = {
            DTO.Enums.FiberServiceEventType.MigrationCodeAssignFailed
        };

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;
        private readonly RestPayloadSerializer payloadSerializer = new RestPayloadSerializer();

        public Olo2oloProvisioningHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;

            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public Olo2oloProvisioningResult<string> CreateMigrationCode(string corCode, string cosCode)
        {
            var requestBody = new
            {
                cor = corCode,
                cos = cosCode
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/create-migration-code");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            Olo2oloProvisioningResult<string> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool? isValidDataResult = null;
                    string faultMessage = null;

                    Olo2oloApiResult<string> apiResult = ParseResponse(response.Content, data => (string)data);

                    if (response.IsSuccessStatusCode)
                    {
                        isValidDataResult = !string.IsNullOrWhiteSpace(apiResult.Data);
                    }
                    else if (!string.IsNullOrWhiteSpace(apiResult.ErrorMessage))
                    {
                        faultMessage = $"{apiResult.ErrorMessage} ({apiResult.ErrorCode})";
                    }

                    result = new Olo2oloProvisioningResult<string>
                    {
                        IsSuccess = response.IsSuccessStatusCode && isValidDataResult == true,
                        IsValidDataResult = isValidDataResult,
                        FaultMessage = faultMessage,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null,
                        ResultData = apiResult.Data
                    };
                }
            }

            return result;
        }

        private HttpResponseMessage SendRequest(HttpRequestMessage request)
        {
            HttpResponseMessage response;

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (RequestTimeoutSec.HasValue)
                {
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
                }

                if (!string.IsNullOrWhiteSpace(ApiToken))
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ApiToken);
                }

                try
                {
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OLO2OLOPROCESSING_APIREQUESTFAILURE, ex);
                }
            }

            return response;
        }

        public void StoreOperation(Olo2oloProvisioningOperation operation)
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
                    ResponseReasonCode = operation.ProvisioningResult != null && !operation.ProvisioningResult.IsSuccess && string.IsNullOrWhiteSpace(operation.ProvisioningResult.FaultMessage) && operation.ProvisioningResult.IsValidDataResult != false ? $"HTTP{(int)operation.ProvisioningResult.ResponseStatus}" : null,
                    ResponseReasonMessage = operation.ProvisioningResult != null && !operation.ProvisioningResult.IsSuccess && string.IsNullOrWhiteSpace(operation.ProvisioningResult.FaultMessage) && operation.ProvisioningResult.IsValidDataResult != false ? $"HTTP{(int)operation.ProvisioningResult.ResponseStatus} - {operation.ProvisioningResult.ResponseStatus}" : operation.ProvisioningResult?.FaultMessage,
                    ProcessingSessionId = operation.ProvisioningRequest.SessionID,
                    ProcessingMessageId = operation.ProvisioningRequest.MessageId,
                    ProcessingAttempt = 1,
                    ProcessingManualExecution = !operation.IsAutomaticExecution,
                    ProcessingSuccess = operation.IsSuccess,
                    ProcessingDetails = ProcessingErrorUtility.GetDescription(operation.ProvisioningErrorCode, operation.ProvisioningException)
                };

                ReadModel.FiberServiceOperation previousOperation = null;
                if (ProvisioningFailureEventTypes.Contains(operation.EventType))
                {
                    previousOperation = GetPreviousOperation(operation);
                }

                serviceOperationHelper.AddOrMergeOperation(operation.WorkOrderId, operation.EventType, currentOperation, previousOperation);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OLO2OLOPROCESSING_OPERATIONSTOREFAILURE, ex);
            }
        }

        private ReadModel.FiberServiceOperation GetPreviousOperation(Olo2oloProvisioningOperation operation)
        {
            List<ReadModel.FiberServiceOperation> serviceOperations = deliveryReadModelInterface.GetFiberServiceOperations(null, operation.WorkOrderId, null, null, "RequestDateUtc", "DESC").Operations;

            ReadModel.FiberServiceOperation previousOperation = null;
            switch (operation.EventType)
            {
                case DTO.Enums.FiberServiceEventType.MigrationCodeAssignFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.MigrationCodeAssigned || op.EventType == ReadModel.Enums.FiberServiceEventType.MigrationCodeAssignFailed);
                    break;
            }

            return previousOperation;
        }

        private Olo2oloApiResult<TData> ParseResponse<TData>(HttpContent content, Func<JToken, TData> dataParser)
        {
            string responseContent;
            try
            {
                responseContent = content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch
            {
                responseContent = string.Empty;
            }

            var response = new JObject();
            if (!string.IsNullOrWhiteSpace(responseContent))
            {
                try
                {
                    response = JObject.Parse(responseContent);
                }
                catch
                {
                    // do nothing...
                }
            }

            TData parsedData = default(TData);
            try
            {
                parsedData = dataParser(response["data"]);
            }
            catch
            {
                // wrong data format
            }

            return new Olo2oloApiResult<TData>
            {
                RawContent = responseContent,
                Data = parsedData,
                ErrorCode = (string)response["error"],
                ErrorMessage = (string)response["message"]
            };
        }
    }

    class Olo2oloApiResult<TData>
    {
        public string RawContent { get; set; }
        public TData Data { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    class Olo2oloProvisioningResult
    {
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }
        public bool? IsValidDataResult { get; set; }

        public bool IsSuccess { get; set; }
        public string FaultMessage { get; set; }

        public void EnsureSuccess()
        {
            if (IsValidDataResult == false)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OLO2OLOPROCESSING_APIDATARESULTNOTVALID);
            }

            if (!IsSuccess)
            {
                string errorDetails = string.IsNullOrWhiteSpace(FaultMessage) ? $"{ResponseStatus} ({(int)ResponseStatus})" : FaultMessage;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OLO2OLOPROCESSING_APIREQUESTREJECTED.AddPar(errorDetails));
            }
        }
    }

    class Olo2oloProvisioningResult<TData> : Olo2oloProvisioningResult
    {
        public TData ResultData { get; set; }
    }

    class Olo2oloProvisioningOperation
    {
        public int WorkOrderId { get; set; }
        public DTO.Enums.FiberServiceEventType EventType => IsSuccess ? SuccessEventType : FailureEventType;
        public bool IsAutomaticExecution { get; set; }
        public bool? IsEffective { get; set; }
        public bool IsSuccess => ProvisioningErrorCode == null && (IsEffective == false || (IsEffective == true && ProvisioningResult != null && ProvisioningResult.IsSuccess));
        public DateTime ProvisioningDateUtc { get; set; }
        public Olo2oloProvisioningResult ProvisioningResult { get; set; }
        public MessageBrokerRequest ProvisioningRequest { get; set; }
        public MessageCode ProvisioningErrorCode { get; set; }
        public Exception ProvisioningException { get; set; }
        public DTO.Enums.FiberServiceEventType SuccessEventType { get; set; }
        public DTO.Enums.FiberServiceEventType FailureEventType { get; set; }
    }
}