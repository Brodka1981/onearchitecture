using Aruba.Interfaces.Connectivity.Helpers;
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
    class FiberAcsProvisioningHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.ApiUrl"];

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.RequestTimeoutSec"].ToIntNull();

        private static readonly string DomainPropertyValue = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.Domain"];
        private static readonly string EnvironmentPropertyValue = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.Environment"];

        // ProvisioningCodePrefix is used to avoid conflicts between DEV, TEST and PROD environments since they use the same ACS service instance
        private static readonly string ProvisioningCodePrefix = (ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.ProvisioningCodePrefix"] ?? string.Empty).Trim();

        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.ServicePassword"];

        private static readonly DTO.Enums.FiberServiceEventType[] ProvisioningFailureEventTypes = {
            DTO.Enums.FiberServiceEventType.AcsConfigurationCreateFailed,
            DTO.Enums.FiberServiceEventType.AcsConfigurationDeleteFailed
        };

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;
        private readonly RestPayloadSerializer payloadSerializer = new RestPayloadSerializer();

        public FiberAcsProvisioningHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;

            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public FiberAcsProvisioningResult CreateConfiguration(string provisioningCode, string profile, string pop, string kit, int svlan, int cvlan)
        {
            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var requestBody = new
            {
                multiShot = true,
                domain = DomainPropertyValue,
                properties = new
                {
                    environment = EnvironmentPropertyValue,
                    service = "on",
                    customerInfo_Kit = kit,
                    customerInfo_Pop = pop,
                    customerInfo_Svlan = svlan.ToString(),
                    customerInfo_Cvlan = cvlan.ToString(),
                    customerInfo_Profilo = profile
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            FiberAcsProvisioningResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new FiberAcsProvisioningResult
                    {
                        IsSuccess = isSuccess,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
                    };
                }
            }

            return result;
        }

        public FiberAcsProvisioningResult DeleteConfiguration(string provisioningCode)
        {
            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            FiberAcsProvisioningResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    if (!isSuccess && response.StatusCode == HttpStatusCode.NotFound)
                    {
                        // distinguish 404 returned by API from 404 returned by web server
                        isSuccess = !string.IsNullOrWhiteSpace(apiResult.ErrorMessage);
                    }

                    result = new FiberAcsProvisioningResult
                    {
                        IsSuccess = isSuccess,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
                    };
                }
            }

            return result;
        }

        public FiberAcsCheckServiceStatusResult CheckServiceStatus(string provisioningCode)
        {
            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/devices?searchCriteria=properties.provisioningCode%20eq%20%27{provisioningCode}%27");

            FiberAcsCheckServiceStatusResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isOperationSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    bool? verificationResult = null;
                    if (isOperationSuccess && !string.IsNullOrWhiteSpace(apiResult.RawContent))
                    {
                        try
                        {
                            JArray content = JArray.Parse(apiResult.RawContent);
                            verificationResult = (content?.Count ?? 0) > 0;
                        }
                        catch
                        {
                            verificationResult = false;
                        }
                    }

                    result = new FiberAcsCheckServiceStatusResult
                    {
                        IsSuccess = verificationResult,
                        OperationResult = new FiberAcsProvisioningResult
                        {
                            IsSuccess = isOperationSuccess,
                            FaultMessage = !isOperationSuccess ? apiResult.ErrorMessage : null,
                            ResponseStatus = response.StatusCode,
                            RequestPayload = payloadSerializer.SerializeRequest(request),
                            RequestContent = string.Empty,
                            ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                            ResponseContent = apiResult.RawContent.Trim().StartsWith("{") || apiResult.RawContent.Trim().StartsWith("[") ? apiResult.RawContent : null
                        }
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

                if (!string.IsNullOrWhiteSpace(ServiceUsername) && !string.IsNullOrWhiteSpace(ServicePassword))
                {
                    byte[] byteArray = Encoding.ASCII.GetBytes($"{ServiceUsername}:{ServicePassword}");
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                }

                try
                {
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_ACSREQUESTFAILURE.AddPar(request.Method), ex);
                }
            }

            return response;
        }

        public void StoreOperation(FiberAcsProvisioningOperation operation)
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
                if (ProvisioningFailureEventTypes.Contains(operation.EventType))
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
            List<ReadModel.FiberServiceOperation> serviceOperations = deliveryReadModelInterface.GetFiberServiceOperations(null, operation.WorkOrderId, null, null, "RequestDateUtc", "DESC").Operations;

            ReadModel.FiberServiceOperation previousOperation = null;
            switch (operation.EventType)
            {
                case DTO.Enums.FiberServiceEventType.AcsConfigurationCreateFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationCreated || op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationCreateFailed);
                    break;
                case DTO.Enums.FiberServiceEventType.AcsConfigurationDeleteFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationDeleted || op.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationDeleteFailed);
                    break;
            }

            return previousOperation;
        }

        private FiberAcsApiResult ParseResponse(HttpContent content)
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

            return new FiberAcsApiResult
            {
                RawContent = responseContent,
                ErrorMessage = (string)response["error"],
                ResultMessage = (string)response["result"]
            };
        }
    }

    class FiberAcsApiResult
    {
        public string RawContent { get; set; }
        public string ResultMessage { get; set; }
        public string ErrorMessage { get; set; }
    }

    class FiberAcsProvisioningResult
    {
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }

        public bool IsSuccess { get; set; }
        public string FaultMessage { get; set; }

        public void EnsureSuccess()
        {
            if (!IsSuccess)
            {
                string errorDetails = string.IsNullOrWhiteSpace(FaultMessage) ? $"{ResponseStatus} ({(int)ResponseStatus})" : FaultMessage;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_ACSREQUESTREJECTED.AddPar(errorDetails));
            }
        }
    }

    class FiberAcsCheckServiceStatusResult
    {
        public bool? IsSuccess { get; set; }
        public FiberAcsProvisioningResult OperationResult { get; set; }
    }

    class FiberAcsProvisioningOperation
    {
        public int WorkOrderId { get; set; }
        public DTO.Enums.FiberServiceEventType EventType => IsSuccess ? SuccessEventType : FailureEventType;
        public bool IsAutomaticExecution { get; set; }
        public bool? IsEffective { get; set; }
        public bool IsSuccess => ProvisioningErrorCode == null && (IsEffective == false || (IsEffective == true && ProvisioningResult != null && ProvisioningResult.IsSuccess));
        public DateTime ProvisioningDateUtc { get; set; }
        public FiberAcsProvisioningResult ProvisioningResult { get; set; }
        public MessageBrokerRequest ProvisioningRequest { get; set; }
        public MessageCode ProvisioningErrorCode { get; set; }
        public Exception ProvisioningException { get; set; }
        public DTO.Enums.FiberServiceEventType SuccessEventType { get; set; }
        public DTO.Enums.FiberServiceEventType FailureEventType { get; set; }
    }
}