using Aruba.Business.ReadModel;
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

namespace Aruba.Interfaces.Connectivity.Radius
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.ApiUrl"];

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.RequestTimeoutSec"].ToIntNull();

        // UsernamePrefix and UserIdBaseNumber are used to avoid conflicts between DEV and TEST environments since they use the same Radius instance
        private static readonly string UsernamePrefix = (ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.UsernamePrefix"] ?? string.Empty).Trim();
        private static readonly int UserIdBaseNumber = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.UserIdBaseNumber"].ToInt(0);

        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["Fiber.Provisioning.Radius.ServicePassword"];

        private readonly RestPayloadSerializer payloadSerializer = new RestPayloadSerializer();

        public ApiResult2<UserResult> GetUser(string username)
        {
            username = UsernamePrefix + username;

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/user/{username}");
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    return ApiResult2<UserResult>.FromHttpResponse(response);
                }
            }
        }

        public ApiResult CreateUser(string userName, int userId, string userGroup, string ipv6 = null, string ipv4 = null)
        {
            userName = UsernamePrefix + userName;
            userId = UserIdBaseNumber + userId;

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/user");
            var requestContent = new MultipartFormDataContent
            {
                { new StringContent(userId.ToString()), "iduser" },
                { new StringContent(userName), "username" },
                { new StringContent("Cleartext-Password"), "attribute" },
                { new StringContent(":="), "op" },
                { new StringContent(userName), "value" },
                { new StringContent(userGroup), "group" }
            };

            if (!string.IsNullOrWhiteSpace(ipv6))
            {
                requestContent.Add(new StringContent(ipv6), "ipv6");
            }
            if (!string.IsNullOrWhiteSpace(ipv4))
            {
                requestContent.Add(new StringContent(ipv4), "ipv4");
            }

            request.Content = requestContent;
            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            var requestContentData = new
            {
                iduser = userId.ToString(),
                username = userName,
                attribute = "Cleartext-Password",
                op = ":=",
                value = userName,
                group = userGroup,
                ipv4 = ipv4,
                ipv6 = ipv6
            };

            ApiResult result;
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

                    ParsedResponse apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = SerializeContent(requestContentData),
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
                    };
                }
            }

            return result;
        }

        public ApiResult UpdateUserGroup(string userName, string newGroup)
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

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    ParsedResponse apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = SerializeContent(requestContentData),
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
                    };
                }
            }

            return result;
        }

        public ApiResult DeleteUser(string userName)
        {
            userName = UsernamePrefix + userName;

            var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiUrl}/user/{userName}");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    if (!isSuccess && response.StatusCode == HttpStatusCode.NotFound)
                    {
                        // distinguish 404 returned by API from 404 returned by web server
                        isSuccess = IsRadiusResponse(response);
                    }

                    ParsedResponse apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
                    };
                }
            }

            return result;
        }

        public ApiResult EnableStaticIpv4Address(string userName, string ipAddress) => EnableStaticIpAddress(userName, "ipv4", ipAddress);

        public ApiResult DisableStaticIpv4Address(string userName) => DisableStaticIpAddress(userName, "ipv4");

        public ApiResult EnableStaticIpv6Address(string userName, string ipAddress) => EnableStaticIpAddress(userName, "ipv6", ipAddress);

        public ApiResult DisableStaticIpv6Address(string userName) => DisableStaticIpAddress(userName, "ipv6");

        private ApiResult EnableStaticIpAddress(string userName, string ipAddressType, string ipAddress)
        {
            userName = UsernamePrefix + userName;

            var request = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/user/{userName}/{ipAddressType}");
            request.Content = new MultipartFormDataContent
            {
                { new StringContent(ipAddress), ipAddressType }
            };

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            var requestContentData = new JObject();
            requestContentData[ipAddressType] = ipAddress;

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    ParsedResponse apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = SerializeContent(requestContentData),
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
                    };
                }
            }

            return result;
        }

        private ApiResult DisableStaticIpAddress(string userName, string ipAddressType)
        {
            userName = UsernamePrefix + userName;

            var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiUrl}/user/{userName}/{ipAddressType}");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    if (!isSuccess && response.StatusCode == HttpStatusCode.NotFound)
                    {
                        // distinguish 404 returned by API from 404 returned by web server
                        isSuccess = IsRadiusResponse(response);
                    }

                    ParsedResponse apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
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

        public ApiResult2<DefaultDnsResult> GetDefaultDns(string username)
        {
            username = UsernamePrefix + username;

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/default_dns/{username}");
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    return ApiResult2<DefaultDnsResult>.FromHttpResponse(response);
                }
            }
        }

        public ApiResult SetDefaultDns(string userName, string primaryIpv4Address, string secondaryIpv4Address, string primaryIpv6Address, string secondaryIpv6Address)
        {
            userName = UsernamePrefix + userName;

            var request = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/default_dns/{userName}");
            request.Content = new MultipartFormDataContent
            {
                { new StringContent(primaryIpv4Address), "dns_ipv4_primary" },
                { new StringContent(secondaryIpv4Address), "dns_ipv4_secondary" },
                { new StringContent(primaryIpv6Address), "dns_ipv6_primary" },
                { new StringContent(secondaryIpv6Address), "dns_ipv6_secondary" }
            };

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            var requestContentData = new
            {
                dns_ipv4_primary = primaryIpv4Address,
                dns_ipv4_secondary = secondaryIpv4Address,
                dns_ipv6_primary = primaryIpv6Address,
                dns_ipv6_secondary = secondaryIpv6Address
            };

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    ParsedResponse apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = SerializeContent(requestContentData),
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
                    };
                }
            }

            return result;
        }

        public ApiResult ResetDefaultDns(string userName)
        {
            userName = UsernamePrefix + userName;

            var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiUrl}/default_dns/{userName}");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    if (!isSuccess && response.StatusCode == HttpStatusCode.NotFound)
                    {
                        // distinguish 404 returned by API from 404 returned by web server
                        isSuccess = IsRadiusResponse(response);
                    }

                    ParsedResponse apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response),
                        ResponseContent = apiResult.RawContent.Trim().StartsWith("{") ? apiResult.RawContent : null
                    };
                }
            }

            return result;
        }

        private HttpResponseMessage SendRadiusRequest(HttpRequestMessage request)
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

        private static bool IsRadiusResponse(HttpResponseMessage response) => response.Content?.Headers.ContentType?.MediaType?.IndexOf("application/json", StringComparison.InvariantCultureIgnoreCase) > -1;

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

        private ParsedResponse ParseResponse(HttpContent content)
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

            return new ParsedResponse
            {
                RawContent = responseContent,
                ErrorMessage = (string)response["error"]
            };
        }

        private class ParsedResponse
        {
            public string RawContent { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}