using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Text;

namespace Aruba.Interfaces.Connectivity.Epay
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.EpayApi.ApiUrl"];
        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["Fiber.EpayApi.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["Fiber.EpayApi.ServicePassword"];
        private static readonly string TerminalId = ConfigurationManager.AppSettings["Fiber.EpayApi.TerminalId"];
        private static readonly int RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.EpayApi.RequestTimeoutSec"].ToInt(20);

        public ApiResult<SaleResponse> Sale(SaleRequest requestBody)
        {
            SetAutorization(requestBody, hideValues: true);
            string logBody = JsonConvert.SerializeObject(requestBody);
            SetAutorization(requestBody);

            var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
            {
                Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json")
            };

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    return ApiResult<SaleResponse>.FromHttpResponse(response, requestContent: logBody);
                }
            }
        }

        public ApiResult<ApiResponse> Cancel(CancelationRequest requestBody)
        {
            SetAutorization(requestBody, hideValues: true);
            string logBody = JsonConvert.SerializeObject(requestBody);
            SetAutorization(requestBody);

            var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
            {
                Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json")
            };

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    return ApiResult<ApiResponse>.FromHttpResponse(response, requestContent: logBody);
                }
            }
        }

        private static HttpClient CreateHttpClient()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (httpRequestMessage, cert, certChain, policyErrors) => policyErrors == SslPolicyErrors.None
            };

            var client = new HttpClient(handler, disposeHandler: true);

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec);

            return client;
        }

        private static HttpResponseMessage SendRequest(HttpRequestMessage request)
        {
            if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }

            using (HttpClient client = CreateHttpClient())
            {
                try
                {
                    return client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (HttpRequestException ex) when (IsConnectionProblem(ex.InnerException as WebException))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EPAYAPI_CONNECTIONFAILED, ex);
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EPAYAPI_REQUESTNOTCOMPLETED, ex);
                }
            }
        }

        private static void SetAutorization(ApiRequest requestBody, bool hideValues = false)
        {
            string placeholder = hideValues ? "[hidden]" : null;

            requestBody.Authorization = new ApiRequest.AuthCredentials
            {
                Username = placeholder ?? ServiceUsername,
                Password = placeholder ?? ServicePassword
            };

            requestBody.TerminalId = placeholder ?? TerminalId;
        }

        private static bool IsConnectionProblem(WebException webException)
        {
            WebExceptionStatus[] statuses = new[]
            {
                WebExceptionStatus.NameResolutionFailure,
                WebExceptionStatus.ConnectFailure,
                WebExceptionStatus.SendFailure,
                WebExceptionStatus.TrustFailure,
                WebExceptionStatus.SecureChannelFailure
            };

            return webException != null && statuses.Contains(webException.Status);
        }
    }
}