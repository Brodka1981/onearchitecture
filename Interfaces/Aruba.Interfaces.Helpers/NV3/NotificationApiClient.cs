using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.NV3
{
    public class NotificationApiClient
    {

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["NV3.RequestTimeoutSec"].ToIntNull();
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["NV3.ApiUrl"];
        private static readonly string CompanyCode = ConfigurationManager.AppSettings["NV3.CompanyCode"];
        private static readonly string UserName = ConfigurationManager.AppSettings["NV3.UserName"];
        private static readonly string Password = ConfigurationManager.AppSettings["NV3.Password"];
        private static readonly string AppName = ConfigurationManager.AppSettings["NV3.AppName"];

        private readonly static object tokenLock = new object();
        private static string token;

        private string clientIpAddress;
        private string appConversationId;

        public NotificationApiClient(string ipAddress, string conversationId = null)
        {
            clientIpAddress = ipAddress;
            appConversationId = conversationId ?? $"OneArch_{Guid.NewGuid():N}";
        }

        private ApiResult<AuthResponse> GetApiToken()
        {
            ApiResult<AuthResponse> result;
            using (HttpClient client = CreateHttpClient())
            {
                var requestBody = new AuthRequest(UserName, Password, CompanyCode);
                var correlationId = CreateCorrelationId();
                client.DefaultRequestHeaders.Add("X-ClientIP", clientIpAddress);
                client.DefaultRequestHeaders.Add("X-AppName", AppName);
                client.DefaultRequestHeaders.Add("Aru-ConversationId", appConversationId);
                client.DefaultRequestHeaders.Add("Aru-CorrelationId", correlationId);

                var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/api/Auth/PostAuthorize")
                {
                    Content = new StringContent(requestBody.SerializeToRequest(), Encoding.UTF8, "application/json")
                };
                var requestBodySerialized = requestBody.SerializeToLog();
                using (request)
                {
                    HttpResponseMessage response = SendRequest(() => client.SendAsync(request),
                        apiEndpointUrl: request.RequestUri.ToString(),
                        correlationId: correlationId,
                        conversationId: appConversationId,
                        requestBody: requestBodySerialized);

                    using (response)
                    {
                        result = ApiResult<AuthResponse>.FromHttpResponse(appConversationId, correlationId, requestBodySerialized, response);
                    }
                }
            }
            return result;
        }

        public ApiResult<SendNotificationResponse> SendNotification(SendNotificationRequest requestBody) =>
            AuthenticationCallWrapper<SendNotificationResponse>((string token) =>
            {

                ApiResult<SendNotificationResponse> apiResult;
                using (HttpClient client = CreateHttpClient())
                {
                    var correlationId = CreateCorrelationId();
                    client.DefaultRequestHeaders.Authorization = CreateAuthHeader(token);
                    client.DefaultRequestHeaders.Add("X-ClientIP", clientIpAddress);
                    client.DefaultRequestHeaders.Add("X-AppName", AppName);
                    client.DefaultRequestHeaders.Add("Aru-ConversationId", appConversationId);
                    client.DefaultRequestHeaders.Add("Aru-CorrelationId", correlationId);

                    var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/api/Notifications/SendNotificationLite")
                    {
                        Content = new StringContent(requestBody.SerializeToRequest(), Encoding.UTF8, "application/json")
                    };
                    var requestBodySerialized = requestBody.SerializeToLog();
                    using (request)
                    {
                        HttpResponseMessage response = SendRequest(() => client.SendAsync(request),
                                apiEndpointUrl: request.RequestUri.ToString(),
                                correlationId: correlationId,
                                conversationId: appConversationId,
                                requestBody: requestBodySerialized);

                        using (response)
                        {
                            apiResult = ApiResult<SendNotificationResponse>.FromHttpResponse(appConversationId, correlationId, requestBodySerialized, response);
                        }
                    }
                }
                return apiResult;
             });

        public ApiResult<bool> IsNotificationSent(IsNotificationSentRequest requestBody)
        {
            ApiResult<bool> result = AuthenticationCallWrapper((string token) =>
            {
                using (HttpClient client = CreateHttpClient())
                {
                    string correlationId = CreateCorrelationId();

                    client.DefaultRequestHeaders.Authorization = CreateAuthHeader(token);
                    client.DefaultRequestHeaders.Add("X-ClientIP", clientIpAddress);
                    client.DefaultRequestHeaders.Add("X-AppName", AppName);
                    client.DefaultRequestHeaders.Add("Aru-ConversationId", appConversationId);
                    client.DefaultRequestHeaders.Add("Aru-CorrelationId", correlationId);

                    var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/api/Notifications/IsNotificationSent?{requestBody.ToQueryString()}");
                    using (request)
                    {
                        HttpResponseMessage response = SendRequest(() => client.SendAsync(request), apiEndpointUrl: request.RequestUri.ToString(), correlationId: correlationId, conversationId: appConversationId, requestBody: string.Empty);
                        using (response)
                        {
                            return ApiResult<bool>.FromHttpResponse(conversationId: appConversationId, correlationId: correlationId, requestContent: string.Empty, response: response);
                        }
                    }
                }
            });

            return result;
        }

        private AuthenticationHeaderValue CreateAuthHeader(string token) => new AuthenticationHeaderValue("Bearer", token);

        private string CreateCorrelationId() => $"OneArch_{Guid.NewGuid():N}";

        private ApiResult<TResult> AuthenticationCallWrapper<TResult>(Func<string, ApiResult<TResult>> caller)
        {
            try
            {
                string token = GetToken();

                ApiResult<TResult> apiResult = caller(token);

                if (apiResult.IsAuthError)
                {
                    token = GetToken(true);
                    apiResult = caller(token);
                }
                return apiResult;
            }
            catch (ApiResultException ex)
            {
                return ApiResult<TResult>.FromApiResult(ex.ApiResult);
            }
        }


        private string GetToken(bool forceRefresh = false)
        {
            string returnToken = token;

            if (returnToken == null || forceRefresh)
            {
                lock (tokenLock)
                {
                    ApiResult<AuthResponse> tokenResult = GetApiToken();
                    if (!tokenResult.IsSuccess || tokenResult.ResultData == null)
                        throw new ApiResultException(tokenResult);
                    token = tokenResult.ResultData.SsoToken;

                    returnToken = token;
                }
            }

            return returnToken;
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

        private static HttpResponseMessage SendRequest(Func<Task<HttpResponseMessage>> sendingDelegate, string apiEndpointUrl, string correlationId, string conversationId, string requestBody)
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
                ApiResult apiResult = ApiResult.FromRequestException(apiEndpointUrl, conversationId, correlationId, requestBody, ex);
                throw new ApiResultException(apiResult);
            }
        }
    }
}
