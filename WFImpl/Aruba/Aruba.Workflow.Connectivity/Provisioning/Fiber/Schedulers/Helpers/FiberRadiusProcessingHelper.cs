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
    class FiberRadiusProvisioningHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.ApiUrl"];
        private static readonly string LogApiUrl = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.Log.ApiUrl"];

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.RequestTimeoutSec"].ToIntNull();

        // UsernamePrefix and UserIdBaseNumber are used to avoid conflicts between DEV and TEST environments since they use the same Radius instance
        private static readonly string UsernamePrefix = (ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.UsernamePrefix"] ?? string.Empty).Trim();
        private static readonly int UserIdBaseNumber = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.UserIdBaseNumber"].ToInt(0);

        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.ServicePassword"];

        private static readonly string LogServiceUsername = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.Log.ServiceUsername"];
        private static readonly string LogServicePassword = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.Log.ServicePassword"];

        private static readonly DTO.Enums.FiberServiceEventType[] ProvisioningFailureEventTypes = {
            DTO.Enums.FiberServiceEventType.RadiusUserCreateFailed,
            DTO.Enums.FiberServiceEventType.RadiusUserDeleteFailed,
            DTO.Enums.FiberServiceEventType.RadiusUserGroupUpdateFailed
        };

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;
        private readonly RestPayloadSerializer payloadSerializer = new RestPayloadSerializer();

        public FiberRadiusProvisioningHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;

            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public FiberRadiusProvisioningResult CreateUser(string userName, int userId, string userGroup)
        {
            userName = UsernamePrefix + userName;
            userId = UserIdBaseNumber + userId;

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/user");
            request.Content = new MultipartFormDataContent
            {
                { new StringContent(userId.ToString()), "iduser" },
                { new StringContent(userName), "username" },
                { new StringContent("Cleartext-Password"), "attribute" },
                { new StringContent(":="), "op" },
                { new StringContent(userName), "value" },
                { new StringContent(userGroup), "group" }
            };

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            var requestContentData = new
            {
                iduser = userId.ToString(),
                username = userName,
                attribute = "Cleartext-Password",
                op = ":=",
                value = userName,
                group = userGroup
            };

            FiberRadiusProvisioningResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    if (!isSuccess && response.StatusCode == HttpStatusCode.BadRequest)
                    {
                        int? existingUserId = GetExistingUserId(userName);

                        isSuccess = existingUserId.HasValue && existingUserId.Value == userId;
                    }

                    result = new FiberRadiusProvisioningResult
                    {
                        IsSuccess = isSuccess,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = SerializeContent(requestContentData),
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = string.Empty
                    };
                }
            }

            return result;
        }

        public FiberRadiusProvisioningResult UpdateUserGroup(string userName, string newGroup)
        {
            userName = UsernamePrefix + userName;

            var request = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/user/{userName}/group");
            request.Content = new MultipartFormDataContent
            {
                { new StringContent(newGroup), "group" }
            };

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            var requestContentData = new
            {
                group = newGroup
            };

            FiberRadiusProvisioningResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    result = new FiberRadiusProvisioningResult
                    {
                        IsSuccess = response.IsSuccessStatusCode,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = SerializeContent(requestContentData),
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = string.Empty
                    };
                }
            }

            return result;
        }

        public FiberRadiusProvisioningResult DeleteUser(string userName)
        {
            userName = UsernamePrefix + userName;

            var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiUrl}/user/{userName}");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            FiberRadiusProvisioningResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    if (!isSuccess && response.StatusCode == HttpStatusCode.NotFound)
                    {
                        // distinguish 404 returned by API from 404 returned by web server
                        isSuccess = response.Content?.Headers.ContentType?.MediaType?.IndexOf("application/json", StringComparison.InvariantCultureIgnoreCase) > -1;
                    }

                    result = new FiberRadiusProvisioningResult
                    {
                        IsSuccess = isSuccess,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = string.Empty
                    };
                }
            }

            return result;
        }

        public FiberRadiusCheckServiceStatusResult CheckServiceStatus(string userName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, LogApiUrl);

            string provisioningCode = UsernamePrefix + userName;
            string serializedBody = $@"
{{
    ""query"": {{
        ""bool"": {{
            ""filter"": [
                {{
                    ""match_phrase"": {{
                        ""Acct-Status-Type"": ""START""
                    }}
                }},
                {{
                    ""match_phrase"": {{
                        ""Calling-Station-Id"": ""{provisioningCode}""
                    }}
                }}
            ]
        }}
    }},
    ""size"": 1,
    ""_source"": ""false"",
    ""docvalue_fields"": [
        {{
            ""field"": ""@timestamp"",
            ""format"": ""date_time""
        }}
    ]
}}";
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            FiberRadiusCheckServiceStatusResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusLogRequest(request);
                using (response)
                {
                    bool isOperationSuccess = response.IsSuccessStatusCode;

                    string responseContent;
                    try
                    {
                        responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    }
                    catch
                    {
                        responseContent = string.Empty;
                    }

                    bool? verificationResult = null;
                    if (isOperationSuccess && !string.IsNullOrWhiteSpace(responseContent))
                    {
                        try
                        {
                            JObject content = JObject.Parse(responseContent);
                            if (content.ContainsKey("hits"))
                            {
                                JObject hitsNode = JObject.Parse(content["hits"].ToString());
                                if (hitsNode.ContainsKey("total"))
                                {
                                    JObject totalNode = JObject.Parse(hitsNode["total"].ToString());

                                    verificationResult = (totalNode.ContainsKey("value") ? (int)totalNode["value"] : 0) > 0;
                                }
                            }
                        }
                        catch
                        {
                            verificationResult = false;
                        }
                    }

                    result = new FiberRadiusCheckServiceStatusResult
                    {
                        IsSuccess = verificationResult,
                        OperationResult = new FiberRadiusProvisioningResult
                        {
                            IsSuccess = isOperationSuccess,
                            ResponseStatus = response.StatusCode,
                            RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                            RequestContent = requestContentPayload,
                            ResponsePayload = payloadSerializer.SerializeResponse(response, responseContent),
                            ResponseContent = responseContent.Trim().StartsWith("{") || responseContent.Trim().StartsWith("[") ? responseContent : null
                        }
                    };
                }
            }

            return result;
        }

        private int? GetExistingUserId(string userName)
        {
            int? userId = null;

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/user/{userName}");

            using (request)
            {
                HttpResponseMessage response;
                try
                {
                    response = SendRadiusRequest(request);
                }
                catch
                {
                    response = null;
                }

                if (response != null)
                {
                    using (response)
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            try
                            {
                                string responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                                JObject userData = JObject.Parse(responseContent);
                                userId = (int?)userData["id"];
                            }
                            catch
                            {
                                userId = null;
                            }
                        }
                    }
                }
            }

            return userId;
        }

        private HttpResponseMessage SendRadiusRequest(HttpRequestMessage request)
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
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_RADIUSREQUESTFAILURE.AddPar(request.Method), ex);
                }
            }

            return response;
        }

        private HttpResponseMessage SendRadiusLogRequest(HttpRequestMessage request)
        {
            HttpResponseMessage response;

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrWhiteSpace(LogServiceUsername) && !string.IsNullOrWhiteSpace(LogServicePassword))
                {
                    byte[] byteArray = Encoding.ASCII.GetBytes($"{LogServiceUsername}:{LogServicePassword}");
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                }

                try
                {
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_RADIUSLOGREQUESTFAILURE.AddPar(request.Method), ex);
                }
            }

            return response;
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
                if (ProvisioningFailureEventTypes.Contains(operation.EventType))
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
            List<ReadModel.FiberServiceOperation> serviceOperations = deliveryReadModelInterface.GetFiberServiceOperations(null, operation.WorkOrderId, null, null, "RequestDateUtc", "DESC").Operations;

            ReadModel.FiberServiceOperation previousOperation = null;
            switch (operation.EventType)
            {
                case DTO.Enums.FiberServiceEventType.RadiusUserCreateFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.RadiusUserCreated || op.EventType == ReadModel.Enums.FiberServiceEventType.RadiusUserCreateFailed);
                    break;
                case DTO.Enums.FiberServiceEventType.RadiusUserDeleteFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.RadiusUserDeleted || op.EventType == ReadModel.Enums.FiberServiceEventType.RadiusUserDeleteFailed);
                    break;
                case DTO.Enums.FiberServiceEventType.RadiusUserGroupUpdateFailed:
                    previousOperation = serviceOperations.FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.RadiusUserGroupUpdated || op.EventType == ReadModel.Enums.FiberServiceEventType.RadiusUserGroupUpdateFailed);
                    break;
            }

            return previousOperation;
        }

        private static string SerializeContent(object content)
        {
            if (content == null) return null;

            string result;
            try
            {
                result = JsonConvert.SerializeObject(content);
            }
            catch
            {
                result = null;
            }

            return result;
        }
    }

    class FiberRadiusProvisioningResult
    {
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }

        public bool IsSuccess { get; set; }

        public void EnsureSuccess()
        {
            if (!IsSuccess)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_RADIUSRESPONSENOTVALID.AddPar($"{ResponseStatus} ({(int)ResponseStatus})"));
            }
        }
    }

    class FiberRadiusCheckServiceStatusResult
    {
        public bool? IsSuccess { get; set; }
        public FiberRadiusProvisioningResult OperationResult { get; set; }
    }

    class FiberRadiusProvisioningOperation
    {
        public int WorkOrderId { get; set; }
        public DTO.Enums.FiberServiceEventType EventType => IsSuccess ? SuccessEventType : FailureEventType;
        public bool IsAutomaticExecution { get; set; }
        public bool? IsEffective { get; set; }
        public bool IsSuccess => ProvisioningErrorCode == null && (IsEffective == false || (IsEffective == true && ProvisioningResult != null && ProvisioningResult.IsSuccess));
        public DateTime ProvisioningDateUtc { get; set; }
        public FiberRadiusProvisioningResult ProvisioningResult { get; set; }
        public MessageBrokerRequest ProvisioningRequest { get; set; }
        public MessageCode ProvisioningErrorCode { get; set; }
        public Exception ProvisioningException { get; set; }
        public DTO.Enums.FiberServiceEventType SuccessEventType { get; set; }
        public DTO.Enums.FiberServiceEventType FailureEventType { get; set; }
    }
}