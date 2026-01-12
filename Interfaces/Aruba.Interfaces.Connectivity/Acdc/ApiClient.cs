using Aruba.Interfaces.Connectivity.Helpers;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Connectivity.Acdc
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Fiber.Provisioning.Acdc.ApiUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Fiber.Provisioning.Acdc.RequestTimeoutSec"].ToIntNull();

        // v2.2: new mandatory parameters
        private static readonly string SourceSystem = ConfigurationManager.AppSettings["Fiber.Provisioning.Acdc.SourceSystem"];
        private static readonly string LtApiKey = ConfigurationManager.AppSettings["Fiber.Provisioning.Acdc.LtApiKey"];

        private readonly RestPayloadSerializer payloadSerializer = new RestPayloadSerializer();

        public ApiResult CheckServiceStatus(string provisioningCode)
        {
            // v2.2: add SourceSystem as query parameter and lt-api-key as header
            var url = $"{ApiUrl}/linetesting?ResourceId={provisioningCode}" +
                      (string.IsNullOrWhiteSpace(SourceSystem) ? string.Empty : $"&SourceSystem={WebUtility.UrlEncode(SourceSystem)}");

            var request = new HttpRequestMessage(HttpMethod.Get, url);

            if (!string.IsNullOrWhiteSpace(LtApiKey))
            {
                request.Headers.Add("lt-api-key", LtApiKey);
            }

            ApiResult result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    // v2.2: accept also 400/401/427 in addition to the previously handled 200/500
                    var status = (int)response.StatusCode;
                    bool isOperationSuccess =
                        response.StatusCode == HttpStatusCode.OK
                        || response.StatusCode == HttpStatusCode.BadRequest
                        || response.StatusCode == HttpStatusCode.Unauthorized
                        || status == 427
                        || response.StatusCode == HttpStatusCode.InternalServerError;

                    string responseContent;
                    try
                    {
                        responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    }
                    catch
                    {
                        responseContent = string.Empty;
                    }

                    ReadModel.FiberServiceAcdcStatusResult acdcStatus = null;
                    bool? isValidDataResult = null;

                    if (isOperationSuccess)
                    {
                        acdcStatus = new ReadModel.FiberServiceAcdcStatusResult();

                        try
                        {
                            IDictionary<string, JToken> content = JObject.Parse(responseContent);

                            string isSuccess = content["Result"].ToString().ToUpper();
                            if (isSuccess == "OK")
                            {
                                acdcStatus.Attenuation = content.ContainsKey("Attenuation") ? content["Attenuation"].ToString() : null;
                                acdcStatus.Distance = content.ContainsKey("OpticalDistance") ? content["OpticalDistance"].ToString() : null;
                                acdcStatus.LanOntStatus = content.ContainsKey("OntLanStatus") ? content["OntLanStatus"].ToString() : null;
                                acdcStatus.OperationalOntStatus = content.ContainsKey("OntOperationalState") ? content["OntOperationalState"].ToString() : null;
                            }
                            else
                            {
                                acdcStatus.ErrorCode = content.ContainsKey("Code") ? content["Code"].ToString() : null;
                                acdcStatus.ErrorMessage = content.ContainsKey("Description") ? content["Description"].ToString() : null;
                                // v2.2: possible error codes L05, L06, L07 etc. can appear here
                            }

                            isValidDataResult = true;
                        }
                        catch (Exception)
                        {
                            isValidDataResult = false;
                            acdcStatus = null;
                        }
                    }

                    result = new ApiResult
                    {
                        IsSuccess = isOperationSuccess && isValidDataResult == true,
                        IsValidDataResult = isValidDataResult,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        RequestContent = string.Empty,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, responseContent),
                        ResponseContent = responseContent,
                        ResultData = acdcStatus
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
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(
                        MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACDCPROCESSING_ACDCREQUESTFAILURE
                            .AddPar(request.Method), ex);
                }
            }

            return response;
        }
    }
}
