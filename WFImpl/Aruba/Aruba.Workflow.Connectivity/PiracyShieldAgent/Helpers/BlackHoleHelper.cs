using System;
using System.Text;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Aruba.Workflow.Connectivity.PiracyShieldAgent.Helpers
{
    public class BlackHoleHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Connectivity.BlackHole.ApiBaseUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Connectivity.BlackHole.RequestTimeoutSec"].ToIntNull();
        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["Connectivity.BlackHole.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["Connectivity.BlackHole.ServicePassword"];
        private static readonly string AuthenticationToken = ConfigurationManager.AppSettings["Connectivity.BlackHole.Token"];

        public void BlockItem(string ip, int ttl, string desc)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/blackhole/item");

            var requestBody = new JObject
            {
                { "ip", new JArray{ ip }},
                { "ttl", ttl.ToString() },
                { "desc", desc },
                { "action", "INS" }
            };

            string serializedBody = JsonConvert.SerializeObject(requestBody);
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_BLACKHOLE_RESPONSEERROR.AddPar((int)response.StatusCode, responseContent));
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

            if (!string.IsNullOrWhiteSpace(ServiceUsername) && !string.IsNullOrWhiteSpace(ServicePassword))
            {
                byte[] byteArray = Encoding.ASCII.GetBytes($"{ServiceUsername}:{ServicePassword}");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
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
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_BLACKHOLE_RESPONSEERROR, ex);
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
