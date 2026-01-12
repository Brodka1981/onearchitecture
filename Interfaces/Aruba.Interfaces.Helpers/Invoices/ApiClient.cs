using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aruba.Interfaces.Helpers.Invoices
{
    public class ApiClient
    {
        private static readonly string KeycloakApiUrl = ConfigurationManager.AppSettings["Invoices.Keycloak.ApiUrl"];
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Invoices.ApiUrl"];
        private static readonly string KeycloakClientId = ConfigurationManager.AppSettings["Invoices.Keycloak.ClientId"];
        private static readonly string KeycloakClientSecret = ConfigurationManager.AppSettings["Invoices.Keycloak.ClientSecret"];
        private static readonly string KeycloakScope = ConfigurationManager.AppSettings["Invoices.Keycloak.Scope"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Invoices.RequestTimeoutSec"].ToIntNull();

        public ApiResult<GetInvoicesResponse> GetInvoices(GetInvoicesRequest getInvoicesRequest)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/Gateway/GetInvoices")
            {
                Content = new StringContent(getInvoicesRequest.ToJson(), Encoding.UTF8, "application/json")
            };

            ApiResult<GetInvoicesResponse> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    ParsedResponse<GetInvoicesResponse> apiResult = ParseResponse<GetInvoicesResponse>(response.Content);

                    result = new ApiResult<GetInvoicesResponse>
                    {
                        Payload = getInvoicesRequest.ToJson(),
                        IsValidDataResult = response.IsSuccessStatusCode && apiResult.Data != null && apiResult.Data.Success,
                        IsSuccess = response.IsSuccessStatusCode && apiResult.Data != null,
                        ResponseStatus = response.StatusCode,
                        ResponseContent = apiResult.RawContent,
                        ResultData = apiResult.Data
                    };
                }
            }

            return result;
        }

        public ApiResult<DownloadInvoiceResponse> DownloadInvoice(DownloadInvoiceRequest downloadInvoiceRequest)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/Gateway/DownloadInvoice")
            {
                Content = new StringContent(downloadInvoiceRequest.ToJson(), Encoding.UTF8, "application/json")
            };

            ApiResult<DownloadInvoiceResponse> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    ParsedResponse<DownloadInvoiceResponse> apiResult = ParseResponse<DownloadInvoiceResponse>(response.Content);

                    result = new ApiResult<DownloadInvoiceResponse>
                    {
                        Payload = downloadInvoiceRequest.ToJson(),
                        IsValidDataResult = response.IsSuccessStatusCode && apiResult.Data != null && apiResult.Data.Body != null,
                        IsSuccess = response.IsSuccessStatusCode && apiResult.Data != null,
                        ResponseStatus = response.StatusCode,
                        ResponseContent = apiResult.RawContent,                        
                        ResultData = apiResult.Data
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

                try
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GetAccessToken());
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesInvoice.ERR_INVOICEGATEWAY_APIREQUESTFAILURE, ex);
                }
            }

            return response;
        }

        private ParsedResponse<TData> ParseResponse<TData>(HttpContent content)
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

            var response = new ParsedResponse<TData>();
            response.RawContent = responseContent;
            if (!string.IsNullOrWhiteSpace(responseContent))
            {
                try
                {
                    response.Data = JsonConvert.DeserializeObject<TData>(responseContent);
                }
                catch (Exception ex)
                {
                    response.Data = default(TData);
                    response.ErrorMessage = ex.Message;
                }
            }

            return response;
        }

        private string GetAccessToken()
        {
            var keykloakInterface = new KeyCloakInterface(KeycloakApiUrl, KeycloakClientId, KeycloakClientSecret, KeycloakScope);
            return keykloakInterface.GetAccessToken();
        }

        private class ParsedResponse<TData>
        {
            public TData Data { get; set; }
            public string RawContent { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}