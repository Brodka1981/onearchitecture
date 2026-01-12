using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Connectivity.OtpManager
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.OtpManagerApi.ApiUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.OtpManagerApi.RequestTimeoutSec"].ToIntNull();

        private readonly string authToken;

        public ApiClient(string authToken)
        {
            if (string.IsNullOrEmpty(authToken)) throw new ArgumentNullException(nameof(authToken));

            this.authToken = authToken;
        }

        public ApiResult<SendOtpResult> SendOtp(SendOtpRequest request) => ExecuteApiOperation(client =>
        {
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/authorize")
            {
                Content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json")
            };

            using (httpRequest)
            {
                HttpResponseMessage httpResponse = SendRequest(() => client.SendAsync(httpRequest), endpointDescription: httpRequest.RequestUri.ToString());
                using (httpResponse)
                {
                    return ApiResult<SendOtpResult>.FromHttpResponse(httpResponse);
                }
            }
        });

        public ApiResult<CheckOtpResult> CheckOtp(CheckOtpRequest request) => ExecuteApiOperation(client =>
        {
            var httpRequest = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/authorize/{request.AuthRequestId}")
            {
                Content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json")
            };

            using (httpRequest)
            {
                HttpResponseMessage httpResponse = SendRequest(() => client.SendAsync(httpRequest), endpointDescription: httpRequest.RequestUri.ToString());
                using (httpResponse)
                {
                    return ApiResult<CheckOtpResult>.FromHttpResponse(httpResponse);
                }
            }
        });

        private ApiResult<TData> ExecuteApiOperation<TData>(Func<HttpClient, ApiResult<TData>> operation)
        {
            using (HttpClient client = CreateHttpClient())
            {
                client.DefaultRequestHeaders.Authorization = CreateAuthHeader(authToken);

                ApiResult<TData> result = operation(client);

                return result;
            }
        }

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient();

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (RequestTimeoutSec.HasValue)
            {
                client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
            }

            return client;
        }

        private static AuthenticationHeaderValue CreateAuthHeader(string token) => new AuthenticationHeaderValue("Bearer", token);

        private static HttpResponseMessage SendRequest(Func<Task<HttpResponseMessage>> sendingDelegate, string endpointDescription)
        {
            if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }

            try
            {
                return sendingDelegate().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_OTPMANAGERAPI_REQUESTFAILURE.AddPar(endpointDescription ?? "(unknown)"), ex);
            }
        }
    }
}
