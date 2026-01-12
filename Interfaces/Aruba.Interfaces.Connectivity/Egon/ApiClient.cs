using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Aruba.Interfaces.Connectivity.Egon
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.EgonApi.ApiUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.EgonApi.RequestTimeoutSec"].ToIntNull();

        private static readonly ApiCredentials ApiCredentials = new ApiCredentials { Username = ConfigurationManager.AppSettings["Fiber.EgonApi.ServiceUsername"], Password = ConfigurationManager.AppSettings["Fiber.EgonApi.ServicePassword"] };
        private static readonly ApiCredentials FakeCredentials = new ApiCredentials { Username = "hidden", Password = "hidden" };

        public ApiResult<NormalizedAddressResponse> GetNormalizedAddress(NormalizedAddressRequest request)
        {
            using (var requestMessage = new HttpRequestMessage(HttpMethod.Get, request.ToUrl(ApiUrl, ApiCredentials)))
            {
                HttpResponseMessage response = SendRequest(requestMessage);
                using (response)
                {
                    return ApiResult<NormalizedAddressResponse>.FromHttpResponse(response, requestUrl: request.ToUrl(ApiUrl, FakeCredentials));
                }
            }
        }

        private static HttpResponseMessage SendRequest(HttpRequestMessage request)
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
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EGONAPI_REQUESTFAILURE, ex);
                }
            }

            return response;
        }
    }
}