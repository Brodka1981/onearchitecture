using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Connectivity.Eolo
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.EoloApi.ApiUrl"];
        private static readonly string SubscriptionKey = ConfigurationManager.AppSettings["Fiber.EoloApi.SubscriptionKey"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.EoloApi.RequestTimeoutSec"].ToIntNull();

        private readonly ApiTokenStore authTokenStore;

        public ApiClient()
        {
            authTokenStore = new ApiTokenStore(GetToken);
        }

        public ApiResult<GenericCoverageResult> CheckGenericCoverage(GenericCoverageRequest requestBody) => ExecuteApiOperation(client =>
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/wholesaleApi/coverage/generic")
            {
                Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json")
            };

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<GenericCoverageResult>.FromHttpResponse(response);
                }
            }
        });

        public ApiResult<TokenResult> GetToken(string username, string password) => ExecuteApiOperation(client =>
        {
            var requestBody = new
            {
                username,
                password
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/token")
            {
                Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json")
            };

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<TokenResult>.FromHttpResponse(response);
                }
            }
        }, isAuthRequired: false);

        private ApiResult<TData> ExecuteApiOperation<TData>(Func<HttpClient, ApiResult<TData>> operation, bool isAuthRequired = true)
        {
            using (HttpClient client = CreateHttpClient())
            {
                string authToken = null;

                if (isAuthRequired)
                {
                    authToken = authTokenStore.GetToken();
                    client.DefaultRequestHeaders.Authorization = CreateAuthHeader(authToken);
                }

                ApiResult<TData> result = operation(client);

                if (!result.IsSuccess && result.ResultErrors?.Any(error => error.Is(ApiError.NotAuthenticated)) == true && isAuthRequired)
                {
                    authTokenStore.InvalidateToken(authToken);
                    client.DefaultRequestHeaders.Authorization = CreateAuthHeader(authTokenStore.GetToken());

                    result = operation(client);
                }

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

            if (!string.IsNullOrWhiteSpace(SubscriptionKey))
            {
                client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", SubscriptionKey);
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
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EOLOAPI_REQUESTFAILURE.AddPar(endpointDescription ?? "(unknown)"), ex);
            }
        }
    }
}