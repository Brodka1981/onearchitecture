using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Net;

namespace Aruba.Workflow.Connectivity
{
    public class WebexHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Connectivity.Webex.ApiBaseUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Connectivity.Webex.RequestTimeoutSec"].ToIntNull();

        public void CreateWebhookMessage(string markdown, string webhookToken)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/webhooks/incoming/{webhookToken}");

            var requestBody = new JObject()
            {
                { "markdown", markdown}
            };

            request.Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_WEBEX_COMMON_WEBEXRESPONSEERROR.AddPar((int)response.StatusCode, responseContent));
                    }
                }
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

        public HttpResponseMessage SendRequest(HttpRequestMessage request)
        {
            if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }

            HttpResponseMessage response;

                using (HttpClient client = CreateHttpClient())
                {
                    try
                    {
                        response = client.SendAsync(request).GetAwaiter().GetResult();
                    }
                    catch (Exception ex)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_WEBEX_COMMON_APIFAILURE, ex);
                    }
                }

            return response;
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
    }
}
