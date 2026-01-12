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
    public class PowerDnsHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Connectivity.PowerDns.ApiBaseUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Connectivity.PowerDns.RequestTimeoutSec"].ToIntNull();
        private static readonly string AuthenticationToken = ConfigurationManager.AppSettings["Connectivity.PowerDns.Token"];
        private static readonly string AdUserName = ConfigurationManager.AppSettings["Connectivity.PowerDns.AdUserName"];
        private static readonly string AdPassword = ConfigurationManager.AppSettings["Connectivity.PowerDns.AdPassword"];

        public void BlockItem(string domainName, string ip, string inhibitionType, string note)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/BlockItem");

            var requestBody = new JObject
            {
                { "domainName", domainName },
                { "ip", ip },
                { "inhibitionType",  inhibitionType},
                { "note", note}
            };

            request.Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);

                    if (!response.IsSuccessStatusCode && !responseContent.Contains("error: (409) Conflict."))
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_POWERDNS_RESPONSEERROR.AddPar((int)response.StatusCode, responseContent));
                    }
                }
            }
        }

        private static HttpClient CreateHttpClient()
        {
            var handler = new HttpClientHandler
            {
                Credentials = new NetworkCredential(AdUserName, AdPassword),
                PreAuthenticate = true,
                SslProtocols = System.Security.Authentication.SslProtocols.Tls11 | System.Security.Authentication.SslProtocols.Tls12
            };

            var client = new HttpClient(handler, disposeHandler: true);

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (RequestTimeoutSec.HasValue)
            {
                client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
            }

            if (!string.IsNullOrWhiteSpace(AuthenticationToken))
            {
                client.DefaultRequestHeaders.Add("X-API-Token", AuthenticationToken);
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
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_POWERDNS_RESPONSEERROR, ex);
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
