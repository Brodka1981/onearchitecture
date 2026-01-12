using Aruba.Interfaces.Connectivity.Helpers;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aruba.Interfaces.Connectivity.Acs
{
    public class ApiClient : IApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.ApiUrl"];

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.RequestTimeoutSec"].ToIntNull();

        private static readonly string DomainPropertyValue = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.Domain"];
        private static readonly string EnvironmentPropertyValue = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.Environment"];

        // ProvisioningCodePrefix is used to avoid conflicts between DEV, TEST and PROD environments since they use the same ACS service instance
        private static readonly string ProvisioningCodePrefix = (ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.ProvisioningCodePrefix"] ?? string.Empty).Trim();

        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["Fiber.Provisioning.Acs.ServicePassword"];

        private static readonly string VoipRegistrar = ConfigurationManager.AppSettings["Fiber.Voice.Acs.Registrar"];

        private readonly RestPayloadSerializer payloadSerializer = new RestPayloadSerializer();

        public ApiResult CreateConfiguration(string provisioningCode, string profile, string pop, string kit, int svlan, int cvlan, bool isCpePresent, string tenant = null)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var configProperties = new JObject
            {
                { "environment", EnvironmentPropertyValue },
                { "service", "on" },
                { "customerInfo_Kit", kit },
                { "customerInfo_Pop", pop },
                { "customerInfo_Svlan", svlan.ToString() },
                { "customerInfo_Cvlan", cvlan.ToString() },
                { "customerInfo_Profilo", profile },
                { "customerInfo_ArubaCPE", isCpePresent ? "SI" : "NO" }
            };

            if (!string.IsNullOrWhiteSpace(tenant))
            {
                configProperties["customerInfo_Tenant"] = tenant;
            }

            var requestBody = new JObject
            {
                { "multiShot", true },
                { "domain", DomainPropertyValue },
                { "properties", configProperties }
            };

            var request = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult AddVoipConfiguration(string provisioningCode, string virtualNumber, string uri, string password)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var requestBody = new
            {
                multiShot = true,
                domain = DomainPropertyValue,
                add = new
                {
                    customerInfo_voipRegistrar = VoipRegistrar,
                    customerInfo_voipDN = virtualNumber, // es. 0282397585
                    customerInfo_voipURI = $"sip:{uri}@{VoipRegistrar}", // es. sip:5406499793@sip.messagenet.it
                    customerInfo_voipUsername = uri, // es. 5406499793
                    customerInfo_voipPassword = password,
                },
                remove = new object[0]
            };

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult AddVoipConfiguration(string provisioningCode, string domain, string DN, string uri, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var requestBody = new
            {
                multiShot = true,
                domain = DomainPropertyValue,
                add = new
                {
                    customerInfo_voipRegistrar = domain,
                    customerInfo_voipDN = DN, // es. 0282397585
                    customerInfo_voipURI = uri, // es. sip:5406499793@sip.messagenet.it
                    customerInfo_voipUsername = username, // es. 5406499793
                    customerInfo_voipPassword = password,
                },
                remove = new object[0]
            };

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult RemoveVoipConfiguration(string provisioningCode) => RemoveConfigurationProperties(provisioningCode, "customerInfo_voipRegistrar", "customerInfo_voipDN", "customerInfo_voipURI", "customerInfo_voipUsername", "customerInfo_voipPassword");

        public ApiResult DeleteConfiguration(string provisioningCode)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            ApiResult result;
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

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult<ConfigurationResult> GetConfiguration(string provisioningCode)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            ApiResult<ConfigurationResult> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isOperationSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult<ConfigurationResult>
                    {
                        IsSuccess = isOperationSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isOperationSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent,
                        ResultData = isOperationSuccess ? JsonConvert.DeserializeObject<ConfigurationResult>(apiResult.RawContent) : null
                    };
                }
            }

            return result;
        }

        public ApiResult PatchConfiguration(string provisioningCode, string profile, string pop, string kit, int svlan, int cvlan)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var requestBody = new
            {
                multiShot = true,
                domain = DomainPropertyValue,
                add = new
                {
                    //environment = EnvironmentPropertyValue,
                    //service = "on",
                    customerInfo_Kit = kit,
                    customerInfo_Pop = pop,
                    customerInfo_Svlan = svlan.ToString(),
                    customerInfo_Cvlan = cvlan.ToString()//,
                    //customerInfo_Profilo = profile
                },
                remove = new string[0]
            };

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult SetArubaCpe(string provisioningCode, bool isCpePresent)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var requestBody = new
            {
                multiShot = true,
                domain = DomainPropertyValue,
                add = new
                {
                    customerInfo_ArubaCPE = isCpePresent ? "SI" : "NO"
                },
                remove = new string[0]
            };

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult<string[]> GetDevices(string provisioningCode)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/devices?searchCriteria=properties.provisioningCode%20eq%20%27{provisioningCode}%27");

            ApiResult<string[]> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isOperationSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult<string[]>
                    {
                        IsSuccess = isOperationSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isOperationSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };

                    if (isOperationSuccess)
                    {
                        result.ResultData = JsonConvert.DeserializeObject<string[]>(apiResult.RawContent)?.Where(deviceId => !string.IsNullOrWhiteSpace(deviceId)).ToArray();
                    }
                }
            }

            return result;
        }

        public ApiResult<DeviceInfoResult> GetDeviceInfo(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentNullException(nameof(deviceId));

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/devices/{deviceId}");

            ApiResult<DeviceInfoResult> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isOperationSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult<DeviceInfoResult>
                    {
                        IsSuccess = isOperationSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isOperationSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent,
                        ResultData = isOperationSuccess ? JsonConvert.DeserializeObject<DeviceInfoResult>(apiResult.RawContent) : null
                    };
                }
            }

            return result;
        }

        public ApiResult<ServiceStatusResult> CheckServiceStatus(string provisioningCode)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            ApiResult<ServiceStatusResult> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isOperationSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    ConfigurationResult configurationResult = null;
                    bool? isValidDataResult = null;

                    if (isOperationSuccess)
                    {
                        try
                        {
                            configurationResult = JsonConvert.DeserializeObject<ConfigurationResult>(apiResult.RawContent);

                            isValidDataResult = true;
                        }
                        catch
                        {
                            isValidDataResult = false;
                        }
                    }

                    result = new ApiResult<ServiceStatusResult>
                    {
                        IsSuccess = isOperationSuccess && isValidDataResult == true,
                        IsValidDataResult = isValidDataResult,
                        FaultMessage = !isOperationSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };

                    if (isValidDataResult == true)
                    {
                        result.ResultData = new ServiceStatusResult
                        {
                            DeviceId = configurationResult.MatchedDeviceId,
                            IsDevicePresent = !string.IsNullOrWhiteSpace(configurationResult.MatchedDeviceId)
                        };
                    }
                }
            }

            return result;
        }

        public ApiResult ExecuteTemplate(string deviceId, string templateName, string taskName)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentNullException(nameof(deviceId));

            ApiResult result;

            var requestBody = new
            {
                templateName = templateName,
                config = new
                {
                    taskName = taskName,
                    parameters = Array.Empty<string>(),
                    isActive = true
                },
                callback = (object)null
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/tasksFromTemplates/device/{deviceId}");
            var serializedBody = JsonConvert.SerializeObject(requestBody);

            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult DeviceReprovision(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentNullException(nameof(deviceId));

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/sessions/{deviceId}");
            //request.Content = new StringContent("", Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        RequestContent = "",
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult AddToVoiceGroup(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentNullException(nameof(deviceId));

            var requestBody = new
            {
                addGroups = new string[]
                {
                    "root.mt.aruba.properties.VoiceEnable"
                },
            };

            var request = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/devices/{deviceId}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult AddToVoiceGroup(string deviceId, string group)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentNullException(nameof(deviceId));

            var requestBody = new
            {
                addGroups = new string[]
                {
                    group
                },
            };

            var request = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/devices/{deviceId}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult RemoveFromVoiceGroup(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentNullException(nameof(deviceId));

            var requestBody = new
            {
                removeGroups = new string[]
                {
                    "root.mt.aruba.properties.VoiceEnable"
                },
            };

            var request = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/devices/{deviceId}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        private ApiResult RemoveConfigurationProperties(string provisioningCode, params string[] propertiesToRemove)
        {
            if (string.IsNullOrWhiteSpace(provisioningCode)) throw new ArgumentNullException(nameof(provisioningCode));

            provisioningCode = ProvisioningCodePrefix + provisioningCode;

            var requestBody = new
            {
                multiShot = true,
                domain = DomainPropertyValue,
                remove = propertiesToRemove
            };

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{ApiUrl}/propertyServices/provisioningCode/{provisioningCode}");

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool isSuccess = response.IsSuccessStatusCode;

                    FiberAcsApiResult apiResult = ParseResponse(response.Content);

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, serializedBody),
                        RequestContent = serializedBody,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
                    };
                }
            }

            return result;
        }

        public ApiResult DeleteDevice(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentNullException(nameof(deviceId));

            var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiUrl}/devices/{deviceId}");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            ApiResult result;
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

                    result = new ApiResult
                    {
                        IsSuccess = isSuccess,
                        IsValidDataResult = null,
                        FaultMessage = !isSuccess ? apiResult.ErrorMessage : null,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent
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

        private class FiberAcsApiResult
        {
            public string RawContent { get; set; }
            public string ResultMessage { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}