using Aruba.Interfaces.Connectivity.Helpers;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aruba.Interfaces.Connectivity.Olo2olo
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.Provisioning.Olo2olo.ApiUrl"];
        private static readonly string ApiToken = ConfigurationManager.AppSettings["Fiber.Provisioning.Olo2olo.ApiToken"];

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.Provisioning.Olo2olo.RequestTimeoutSec"].ToIntNull();

        private readonly RestPayloadSerializer payloadSerializer = new RestPayloadSerializer();

        public ApiResult<string> CreateMigrationCode(string corCode, string cosCode)
        {
            var requestBody = new
            {
                cor = corCode,
                cos = cosCode
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/create-migration-code");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult<string> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool? isValidDataResult = null;
                    string faultMessage = null;

                    ParsedResponse<string> apiResult = ParseResponse(response.Content, data => (string)data);

                    if (response.IsSuccessStatusCode)
                    {
                        isValidDataResult = !string.IsNullOrWhiteSpace(apiResult.Data);
                    }
                    else if (!string.IsNullOrWhiteSpace(apiResult.ErrorMessage))
                    {
                        faultMessage = $"{apiResult.ErrorMessage} ({apiResult.ErrorCode})";
                    }

                    result = new ApiResult<string>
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

        public ApiResult<bool?> CheckMigrationCode(string cowCode, string corCode, string ctrlCode)
        {
            var requestBody = new
            {
                cow = cowCode,
                cor = corCode,
                checksum = ctrlCode
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/migration-code-check");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult<bool?> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool? isValidDataResult = null;
                    bool isValidationError = false;
                    string faultMessage = null;

                    ParsedResponse<bool?> apiResult = ParseResponse(response.Content, data => (bool?)data);

                    if (response.IsSuccessStatusCode)
                    {
                        isValidDataResult = apiResult.Data.HasValue;
                    }
                    else
                    {
                        if (string.Equals(apiResult.ErrorCode, "exception", StringComparison.InvariantCultureIgnoreCase))
                        {
                            // only in case of this action we assume that all of returned generic exceptions are validation errors (not service errors)
                            isValidationError = true;
                        }

                        if (!string.IsNullOrWhiteSpace(apiResult.ErrorMessage))
                        {
                            faultMessage = $"{apiResult.ErrorMessage} ({apiResult.ErrorCode})";
                        }
                    }

                    result = new ApiResult<bool?>
                    {
                        IsSuccess = response.IsSuccessStatusCode && isValidDataResult == true,
                        IsValidDataResult = isValidDataResult,
                        FaultMessage = faultMessage,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
                    };

                    if (result.IsSuccess || isValidationError)
                    {
                        result.ResultData = isValidationError ? false : apiResult.Data;
                    }
                }
            }

            return result;
        }

        public ApiResult<string> CreateMigration(string cowCode, string corCode, string cosCode, List<string> directoryNumbers)
            => CreateMigration(1, null, cowCode, corCode, cosCode, directoryNumbers);

        public ApiResult<string> CancelMigration(string orderCode, string cowCode, string corCode, string cosCode, List<string> directoryNumbers)
            => CreateMigration(4, orderCode, cowCode, corCode, cosCode, directoryNumbers);

        private ApiResult<string> CreateMigration(int requestType, string orderCode, string cowCode, string corCode, string cosCode, List<string> directoryNumbers)
        {
            var requestBody = new JObject
            {
                { "typeRequest", requestType },
                { "cow", cowCode },
                { "cor", corCode },
                { "cos", cosCode },
                { "sendFileNow", "Y" }
            };

            if (!string.IsNullOrWhiteSpace(orderCode))
            {
                requestBody["orderCode"] = orderCode;
            }

            if (directoryNumbers != null)
            {
                for (int i = 0; i < directoryNumbers.Count; i++)
                {
                    requestBody[$"directoryNumber{i + 1}"] = directoryNumbers[i];
                }
            }

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/create-migration");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult<string> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool? isValidDataResult = null;
                    string faultMessage = null;

                    ParsedResponse<string> apiResult = ParseResponse(response.Content, data => (string)data["orderCode"]);

                    if (response.IsSuccessStatusCode)
                    {
                        isValidDataResult = !string.IsNullOrWhiteSpace(apiResult.Data);
                    }
                    else if (!string.IsNullOrWhiteSpace(apiResult.ErrorMessage))
                    {
                        faultMessage = $"{apiResult.ErrorMessage} ({apiResult.ErrorCode})";
                    }

                    result = new ApiResult<string>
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

        public ApiResult<string> GetMigrationsSent(string orderCode)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/migrations-sent/{orderCode}");

            ApiResult<string> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool? isValidDataResult = null;
                    string faultMessage = null;

                    ParsedResponse<string> apiResult = ParseResponse(response.Content, data => data.ToString());

                    if (response.IsSuccessStatusCode)
                    {
                        isValidDataResult = !string.IsNullOrWhiteSpace(apiResult.Data);
                    }
                    else if (!string.IsNullOrWhiteSpace(apiResult.ErrorMessage))
                    {
                        faultMessage = $"{apiResult.ErrorMessage} ({apiResult.ErrorCode})";
                    }

                    result = new ApiResult<string>
                    {
                        IsSuccess = response.IsSuccessStatusCode && isValidDataResult == true,
                        IsValidDataResult = isValidDataResult,
                        FaultMessage = faultMessage,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null,
                        ResultData = apiResult.Data
                    };
                }
            }

            return result;
        }

        public ApiResult<string> GetMigrationsReceived(string orderCode)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/migrations-received/{orderCode}");

            ApiResult<string> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool? isValidDataResult = null;
                    string faultMessage = null;

                    ParsedResponse<string> apiResult = ParseResponse(response.Content, data => data.ToString());

                    if (response.IsSuccessStatusCode)
                    {
                        isValidDataResult = !string.IsNullOrWhiteSpace(apiResult.Data);
                    }
                    else if (!string.IsNullOrWhiteSpace(apiResult.ErrorMessage))
                    {
                        faultMessage = $"{apiResult.ErrorMessage} ({apiResult.ErrorCode})";
                    }

                    result = new ApiResult<string>
                    {
                        IsSuccess = response.IsSuccessStatusCode && isValidDataResult == true,
                        IsValidDataResult = isValidDataResult,
                        FaultMessage = faultMessage,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null,
                        ResultData = apiResult.Data
                    };
                }
            }

            return result;
        }

        public ApiResult<bool> SendManagementError(string orderCode, string errorCode, string note = null)
        {
            var requestBody = new JObject
            {
                { "orderCode", orderCode },
                { "errorCode", errorCode },
                { "note", note }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/send-management-error");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult<bool> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool? isValidDataResult = null;
                    string faultMessage = null;

                    ParsedResponse<bool?> apiResult = ParseResponse(response.Content, data => (bool?)data);

                    if (response.IsSuccessStatusCode)
                    {
                        isValidDataResult = apiResult.Data.HasValue;
                    }
                    else if (!string.IsNullOrWhiteSpace(apiResult.ErrorMessage))
                    {
                        faultMessage = $"{apiResult.ErrorMessage} ({apiResult.ErrorCode})";
                    }

                    result = new ApiResult<bool>
                    {
                        IsSuccess = response.IsSuccessStatusCode && isValidDataResult == true,
                        IsValidDataResult = isValidDataResult,
                        FaultMessage = faultMessage,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null,
                        ResultData = apiResult.Data ?? false
                    };
                }
            }

            return result;
        }

        private HttpResponseMessage SendRequest(HttpRequestMessage request)
        {
            if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }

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

        private ParsedResponse<TData> ParseResponse<TData>(HttpContent content, Func<JToken, TData> dataParser)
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

            return new ParsedResponse<TData>
            {
                RawContent = responseContent,
                Data = parsedData,
                ErrorCode = (string)response["error"],
                ErrorMessage = (string)response["message"]
            };
        }

        private class ParsedResponse<TData>
        {
            public string RawContent { get; set; }
            public TData Data { get; set; }
            public string ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}