using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Connectivity.Opnet
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.OpnetApi.ApiUrl"];
        private static readonly string AuthToken = ConfigurationManager.AppSettings["Fiber.OpnetApi.AuthenticationToken"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.OpnetApi.RequestTimeoutSec"].ToIntNull();

        public ApiResult<GenericCoverageResult> CheckGenericCoverage(GenericCoverageRequest requestBody) => ExecuteApiOperation(client =>
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/coverageFWA")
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

        public ApiResult<GpsAddressResult> GetAddressGps(GpsAddressRequest requestBody) => ExecuteApiOperation(client =>
        {
            var addressNumber = string.IsNullOrEmpty(requestBody.AddressNumberExtension) ? requestBody.AddressNumber : $"{requestBody.AddressNumber}/{requestBody.AddressNumberExtension}";
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/CheckAddress/{requestBody.City}/{requestBody.Address} {addressNumber}");

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<GpsAddressResult>.FromHttpResponse(response);
                }
            }
        });

        private ApiResult<TData> ExecuteApiOperation<TData>(Func<HttpClient, ApiResult<TData>> operation)
        {
            using (HttpClient client = CreateHttpClient())
            {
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

            client.DefaultRequestHeaders.Authorization = CreateAuthHeader();

            return client;
        }

        private static AuthenticationHeaderValue CreateAuthHeader() => new AuthenticationHeaderValue("Bearer", AuthToken);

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
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_OPNETAPI_REQUESTFAILURE.AddPar(endpointDescription ?? "(unknown)"), ex);
            }
        }
    }
}