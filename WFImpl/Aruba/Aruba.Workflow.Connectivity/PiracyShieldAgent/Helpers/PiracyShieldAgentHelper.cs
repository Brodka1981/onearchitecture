using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Aruba.ServiceReferences;
using System.IO;

namespace Aruba.Workflow.Connectivity
{
    public class PiracyShieldAgentHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.ApiBaseUrl"];
        private static readonly string ServiceEmail = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.ServiceEmail"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.ServicePassword"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.RequestTimeoutSec"].ToIntNull();
        private static readonly int? RequestTimeoutLongExecutionSec = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.RequestTimeoutLongExecutionSec"].ToIntNull();
        private static string _accessToken;
        private static string _refreshToken;
        private DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private DELIVERY_ModelInterface _deliveryModelInterface;

        public PiracyShieldAgentHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            _deliveryReadModelInterface = deliveryReadModelInterface;
            _deliveryModelInterface = deliveryModelInterface;
        }

        private void SetTokens(string accessToken = null, string refreshToken = null)
        {
            if (!string.IsNullOrEmpty(accessToken))
            {
                _deliveryModelInterface.SetPSAToken("Access", accessToken);
                _accessToken = accessToken;
            }

            if (!string.IsNullOrEmpty(refreshToken))
            {
                _deliveryModelInterface.SetPSAToken("Refresh", refreshToken);
                _refreshToken = refreshToken;
            }
        }

        public List<Ticket> GetAllTicket()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/ticket/get/all");
            List<Ticket> result = null;

            using (request)
            {
                HttpResponseMessage response = SendRequest(request, isLongExecution: true);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_APIFAILURE.AddPar((int)response.StatusCode, responseContent));
                    }

                    result = JsonConvert.DeserializeObject<TicketsResponse>(responseContent).Tickets;
                }
            }

            return result;
        }

        public ApiBaseResponse SetItemProcessed(string value)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/ticket/item/set/processed");
            ApiBaseResponse result = null;

            var requestBody = new JObject()
            {
                {"value", value }
            };

            request.Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);
                    result = JsonConvert.DeserializeObject<ApiBaseResponse>(responseContent);

                    if (!response.IsSuccessStatusCode && result == null)
                    {
                        result = new ApiBaseResponse();
                        result.ErrorCode = ApiErrorCode.GenericApiError;
                        result.Status = "error";
                        result.ErrorMessage = $"{response.StatusCode} - {responseContent}";
                    }

                    return result;
                }
            }
        }

        public ApiBaseResponse SetItemUnprocessed(string value, string reason, string note)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/ticket/item/set/unprocessed");
            ApiBaseResponse result = null;

            var requestBody = new JObject()
            {
                {"value", value },
                { "reason", reason },
                { "note", note }
            };

            request.Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);
                    result = JsonConvert.DeserializeObject<ApiBaseResponse>(responseContent);

                    if (!response.IsSuccessStatusCode && result == null)
                    {
                        result = new ApiBaseResponse();
                        result.ErrorCode = ApiErrorCode.GenericApiError;
                        result.Status = "error";
                        result.ErrorMessage = $"{response.StatusCode} - {responseContent}";
                    }

                    return result;
                }
            }
        }

        public string GetFileCheckSum(string itemType)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/{itemType}/get/all/txt/checksum");
            string result = null;

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);

                    if (!response.IsSuccessStatusCode && TryGetError(responseContent)?.ErrorCode != ApiErrorCode.NoTicketItemAvailableToGenerateChecksum)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_APIFAILURE.AddPar((int)response.StatusCode, responseContent));
                    }
                    else if (TryGetError(responseContent)?.ErrorCode == ApiErrorCode.NoTicketItemAvailableToGenerateChecksum)
                    {
                        return null;
                    }

                    result = responseContent;
                }
            }

            return result;
        }

        public ItemsResponse GetItems(string itemType)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/{itemType}/get/all");
            ItemsResponse result = null;

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_APIFAILURE.AddPar((int)response.StatusCode, responseContent));
                    }

                    result = JsonConvert.DeserializeObject<ItemsResponse>(responseContent);
                }
            }

            return result;
        }

        private ApiBaseResponse TryGetError(string responseContent)
        {
            try
            {
                return JsonConvert.DeserializeObject<ApiBaseResponse>(responseContent);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private HttpResponseMessage SendRequest(HttpRequestMessage request, bool skipAuthentication = false, bool isLongExecution = false)
        {
            ServiceManager.SetApplicationTls();

            HttpResponseMessage response;

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (isLongExecution)
                {
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutLongExecutionSec.Value);
                }
                else if (RequestTimeoutSec.HasValue)
                {
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
                }

                try
                {
                    if (skipAuthentication)
                    {
                        response = client.SendAsync(request).GetAwaiter().GetResult();
                    }
                    else
                    {
                        //try with stored token, if is null get token from credential
                        InitTokens();
                        response = client.SendAsync(GetHttpRequestMessage(request)).GetAwaiter().GetResult();

                        //if token is expired refresh token and retry http request
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        {
                            UpdateTokensbByRefreshToken();
                            response = client.SendAsync(GetHttpRequestMessage(request)).GetAwaiter().GetResult();
                        }

                        //if also the token for refresh is expired, use token from login by credential and retry http request
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        {
                            UpdateTokensByCredentials();
                            response = client.SendAsync(GetHttpRequestMessage(request)).GetAwaiter().GetResult();
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_APIFAILURE, ex);
                }
            }

            return response;
        }

        private AuthenticationHeaderValue GetHeadersAuthorization()
        {
            return new AuthenticationHeaderValue("Bearer", _accessToken);
        }

        private void InitTokens()
        {
            if (string.IsNullOrEmpty(_accessToken))
            {
                SetTokens(accessToken: _deliveryReadModelInterface.GetPSAToken("access")?.Value);
            }

            if (string.IsNullOrEmpty(_refreshToken))
            {
                SetTokens(refreshToken: _deliveryReadModelInterface.GetPSAToken("refresh")?.Value);
            }
        }

        private void UpdateTokensbByRefreshToken()
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/authentication/refresh");
            RefreshTokenResponse result = null;

            var requestBody = new JObject()
            {
                { "refresh_token", _refreshToken }
            };

            request.Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request, true);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);

                    result = JsonConvert.DeserializeObject<RefreshTokenResponse>(responseContent);

                    if (!response.IsSuccessStatusCode && result.ErrorCode != ApiErrorCode.AuthenticationTokenError)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_APIFAILURE.AddPar((int)response.StatusCode, responseContent));
                    }
                }
            }

            SetTokens(accessToken: result.RefreshedToken?.AccessToken);
        }

        private void UpdateTokensByCredentials()
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/authentication/login");
            AuthenticationResponse result = null;

            var requestBody = new JObject()
            {
                { "email", ServiceEmail },
                { "password", ServicePassword }
            };

            request.Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request, true);
                using (response)
                {
                    string responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_APIFAILURE.AddPar((int)response.StatusCode, responseContent));
                    }

                    result = JsonConvert.DeserializeObject<AuthenticationResponse>(responseContent);
                }
            }

            SetTokens(accessToken: result.AuthenticationToken.AccessToken, refreshToken: result.AuthenticationToken.RefreshToken);
        }

        private string TryGetResponseContent(HttpResponseMessage response)
        {
            string responseContent;

            try
            {
                responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch
            {
                responseContent = string.Empty;
            }

            return responseContent;
        }

        private HttpRequestMessage GetHttpRequestMessage(HttpRequestMessage request)
        {
            HttpRequestMessage result = CloneHttpRequestMessage(request);
            result.Headers.Authorization = GetHeadersAuthorization();
            return result;
        }

        private HttpRequestMessage CloneHttpRequestMessage(HttpRequestMessage request)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri)
            {
                Content = CloneHttpContent(request.Content),
                Version = request.Version
            };
            foreach (KeyValuePair<string, object> prop in request.Properties)
            {
                clone.Properties.Add(prop);
            }
            foreach (KeyValuePair<string, IEnumerable<string>> header in request.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            return clone;
        }

        private HttpContent CloneHttpContent(HttpContent content)
        {
            if (content == null) return null;

            var ms = new MemoryStream();
            content.CopyToAsync(ms).Wait();
            ms.Position = 0;

            var clone = new StreamContent(ms);
            foreach (KeyValuePair<string, IEnumerable<string>> header in content.Headers)
            {
                clone.Headers.Add(header.Key, header.Value);
            }
            return clone;
        }
    }

    public class ApiBaseResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("code")]
        public ApiErrorCode? ErrorCode { get; set; }
        [JsonProperty("message")]
        public string ErrorMessage { get; set; }

    }

    public class AuthenticationResponse : ApiBaseResponse
    {

        [JsonProperty("data")]
        public AuthenticationToken AuthenticationToken { get; set; }
    }

    public class RefreshTokenResponse : ApiBaseResponse
    {
        [JsonProperty("data")]
        public RefreshedToken RefreshedToken { get; set; }
    }

    public class AuthenticationToken
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }
    }

    public class RefreshedToken
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
    }

    public enum ApiErrorCode
    {
        GenericApiError = 1000,
        AuthenticationGenericError = 2000,
        AuthenticationParameterError = 2001,
        AuthenticationTokenError = 2002,
        LimitRequestExceeded = 2003,
        NoTicketItemAvailableToGenerateChecksum = 5011,
        TicketItemNotFound = 5001
    }

    public class TicketsResponse : ApiBaseResponse
    {
        [JsonProperty("data")]
        public List<Ticket> Tickets { get; set; }
    }

    public class ItemsResponse : ApiBaseResponse
    {
        [JsonProperty("data")]
        public List<string> Items { get; set; }
    }

    public class Ticket
    {
        [JsonProperty("ticket_id")]
        public string TicketId { get; set; }

        [JsonProperty("fqdn")]
        public List<string> Fqdn { get; set; }

        [JsonProperty("ipv4")]
        public List<string> Ipv4 { get; set; }

        [JsonProperty("ipv6")]
        public List<string> Ipv6 { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("metadata")]
        public TicketMetadata Metadata { get; set; }
    }

    public class TicketMetadata
    {
        [JsonProperty("created_at")]
        public DateTime CreationDate { get; set; }
    }
}
