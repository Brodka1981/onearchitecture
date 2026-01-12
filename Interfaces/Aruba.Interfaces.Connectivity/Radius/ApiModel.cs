using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net;
using System.Net.Http;

namespace Aruba.Interfaces.Connectivity.Radius
{
    public class ApiResult
    {
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }

        public bool IsSuccess { get; set; }
        public string FaultMessage { get; set; }

        public void EnsureSuccess()
        {
            if (!IsSuccess)
            {
                string errorDetails = string.IsNullOrWhiteSpace(FaultMessage) ? $"{ResponseStatus} ({(int)ResponseStatus})" : FaultMessage;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_RADIUSREQUESTREJECTED.AddPar(errorDetails));
            }
        }
    }

    public class ApiResult2<TData>
    {
        public string ApiEndpointUrl { get; private set; }
        public HttpStatusCode ResponseStatus { get; private set; }
        public bool IsApiResponse { get; private set; }
        public string ResponseContent { get; private set; }
        public bool IsValidResponseContent { get; private set; }
        public Exception ResponseProcessingError { get; private set; }

        public bool IsSuccess { get; private set; }
        public TData ResultData { get; private set; }
        public string ResultError { get; private set; }

        public void EnsureSuccess()
        {
            if (IsSuccess) return;

            if (ResultError != null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_RADIUSAPI_APIERROR.AddPar(ApiEndpointUrl, (int)ResponseStatus, ResultError));
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_RADIUSAPI_RESPONSEERROR.AddPar(ApiEndpointUrl, (int)ResponseStatus, ResponseContent ?? "null"), ResponseProcessingError);
        }

        public static ApiResult2<TData> FromHttpResponse(HttpResponseMessage response)
        {
            var result = new ApiResult2<TData>
            {
                ApiEndpointUrl = response.RequestMessage.RequestUri.ToString(),
                ResponseStatus = response.StatusCode,
                IsApiResponse = response.Content?.Headers.ContentType?.MediaType?.IndexOf("application/json", StringComparison.InvariantCultureIgnoreCase) > -1
            };

            try
            {
                result.ResponseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                result.ResponseProcessingError = ex;
                return result;
            }

            if (response.IsSuccessStatusCode)
            {
                try
                {
                    result.ResultData = JsonConvert.DeserializeObject<TData>(result.ResponseContent);
                    result.IsValidResponseContent = true;
                }
                catch (Exception ex)
                {
                    result.ResponseProcessingError = ex;
                }
            }
            else
            {
                JObject responseObject = null;
                if (!string.IsNullOrWhiteSpace(result.ResponseContent) && response.StatusCode != HttpStatusCode.NotFound)
                {
                    try
                    {
                        responseObject = JObject.Parse(result.ResponseContent);
                    }
                    catch (Exception ex)
                    {
                        result.ResponseProcessingError = ex;
                    }
                }

                if (responseObject != null)
                {
                    result.ResultError = (string)responseObject["error"];
                    result.IsValidResponseContent = true;
                }
            }

            result.IsSuccess = response.IsSuccessStatusCode && result.IsValidResponseContent;

            return result;
        }
    }

    public class UserResult
    {
        [JsonProperty(PropertyName = "id", Required = Required.AllowNull)]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "username", Required = Required.AllowNull)]
        public string Username { get; set; }

        [JsonProperty(PropertyName = "attribute")]
        public string Attribute { get; set; }

        [JsonProperty(PropertyName = "op")]
        public string Op { get; set; }

        [JsonProperty(PropertyName = "value")]
        public string Value { get; set; }

        [JsonProperty(PropertyName = "groupname", Required = Required.AllowNull)]
        public string Groupname { get; set; }

        [JsonProperty(PropertyName = "priority")]
        public string Priority { get; set; }

        [JsonProperty(PropertyName = "error")]
        public string Error { get; set; }

        [JsonProperty(PropertyName = "ipv4", Required = Required.AllowNull)]
        public string Ipv4 { get; set; }

        [JsonProperty(PropertyName = "ipv6", Required = Required.AllowNull)]
        public string Ipv6 { get; set; }
    }

    public class DefaultDnsResult
    {
        [JsonProperty(PropertyName = "dns_ipv4_primary", Required = Required.AllowNull)]
        public string DnsIpv4Primary { get; set; }

        [JsonProperty(PropertyName = "dns_ipv4_secondary", Required = Required.AllowNull)]
        public string DnsIpv4Secondary { get; set; }

        [JsonProperty(PropertyName = "dns_ipv6_primary", Required = Required.AllowNull)]
        public string DnsIpv6Primary { get; set; }

        [JsonProperty(PropertyName = "dns_ipv6_secondary", Required = Required.AllowNull)]
        public string DnsIpv6Secondary { get; set; }
    }
}