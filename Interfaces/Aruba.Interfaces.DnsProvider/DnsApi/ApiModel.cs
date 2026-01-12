using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;

namespace Aruba.Interfaces.DnsProvider
{
    public class ApiResult<TData>
    {
        public string ApiEndpointUrl { get; private set; }
        public HttpStatusCode ResponseStatus { get; private set; }
        public bool IsSuccessStatusCode { get; private set; }
        public string RequestContent { get; set; }
        public string ResponseContent { get; private set; }
        public bool IsValidResponseContent { get; private set; }
        public TData ResultData { get; private set; }
        public Exception ResponseProcessingError { get; private set; }
        public string OperationId { get; set; }

        public void EnsureSuccess(bool allowNotFoundResult = false)
        {
            if (IsSuccessStatusCode && IsValidResponseContent)
                return;

            if (ResponseStatus == HttpStatusCode.NotFound && allowNotFoundResult)
                return;

            throw new WorkflowOperationException(
                    MessageCodesDns.ERR_DNSPROVIDERAPI_RESPONSEERROR.AddPar(ApiEndpointUrl,
                        RequestContent ?? "(unknown)",
                        ResponseStatus.ToString(),
                        ResponseContent ?? "(unknown)",
                        ResponseProcessingError?.ToString()));
        }

        public static ApiResult<TData> FromHttpResponse(HttpResponseMessage response, string contentBody = null)
        {
            var result = new ApiResult<TData>
            {
                ApiEndpointUrl = response.RequestMessage.RequestUri.ToString(),
                RequestContent = contentBody,
                ResponseStatus = response.StatusCode,
                IsSuccessStatusCode = response.IsSuccessStatusCode
            };

            try
            {
                result.OperationId = response.Headers.Location?.OriginalString?.Split('/').Last();
            }
            catch { }

            try
            {
                result.ResponseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                result.ResponseProcessingError = ex;
                return result;
            }

            try
            {
                if (result.ResponseStatus == HttpStatusCode.NotFound)
                {
                    result.ResultData = default(TData);
                }
                else
                {
                    result.ResultData = JsonConvert.DeserializeObject<TData>(result.ResponseContent);
                }
                result.IsValidResponseContent = true;
            }
            catch (Exception ex)
            {
                result.ResponseProcessingError = ex;
            }

            return result;
        }
    }

    public class RRSet
    {
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }

        [JsonProperty(PropertyName = "ttl")]
        public int Ttl { get; set; }

        [JsonProperty(PropertyName = "records")]
        public Record[] Records { get; set; }

        [JsonProperty(PropertyName = "comments")]
        public Comment[] Comments { get; set; } = new Comment[0];
    }

    public class Record
    {
        public string Content { get; set; }

        public bool Disabled { get; set; }

        public int Priority { get; set; }
    }

    public class Comment
    {
        public string Content { get; set; }
        public string Account { get; set; }
        public long ModifiedAt { get; set; }
    }

    public class GetZoneRequest
    {
        [JsonProperty(PropertyName = "zoneId", Required = Required.Always)]
        public string ZoneId { get; set; }

        [JsonProperty(PropertyName = "rrSetType")]
        public string RRSetType { get; set; }

        [JsonProperty(PropertyName = "rrSetName")]
        public string RRSetName { get; set; }
    }

    public enum RRType
    {
        Txt,
        Ptr,
        A,
    }

    public class GetZoneResult
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string TypeZone { get; set; }
        public string Status { get; set; }
        public string ErrorMessage { get; set; }

        [JsonProperty(PropertyName = "rRSets")]
        public List<RRSet> RRSets { get; set; } = new List<RRSet>();
    }

    public class GetZoneExtendedRequest
    {
        [JsonProperty(PropertyName = "zoneId", Required = Required.Always)]
        public string ZoneId { get; set; }
    }

    public class GetZoneExtendedResult
    {
        public string ZoneId { get; set; }
        public string TypeZone { get; set; }
        public string Status { get; set; }
        public string ErrorMessage { get; set; }

        [JsonProperty(PropertyName = "zoneValue")]
        public ZoneExtendedValue ZoneValue { get; set; }

        public class ZoneExtendedValue
        {
            [JsonProperty(PropertyName = "rRSets")]
            public List<RRSet> RRSets { get; set; } = new List<RRSet>();
        }
    }

    public class GetZonesRequest
    {
        [JsonProperty(PropertyName = "zoneId", Required = Required.Always)]
        public string ZoneId { get; set; }
    }

    public class GetZonesResult
    {
        public int Id { get; set; }
        public string ZoneId { get; set; }
        public string TypeZone { get; set; }
        public string Status { get; set; }
        public DateTime? Created { get; set; }
        public DateTime? Modified { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class PostZoneConversionRequest
    {
        [JsonIgnore]
        public string ZoneId { get; set; }
    }

    public class PostZoneConversionResult
    {
        [JsonProperty(PropertyName = "errors")]
        public string Errors { get; set; }
    }

    public class PostBackupRequest
    {
        [JsonIgnore]
        public string ZoneId { get; set; }

        [JsonProperty(PropertyName = "technorailDomainId")]
        public int DomainId { get; set; }

        [JsonProperty(PropertyName = "domainArticleId")]
        public int ArticleId { get; set; }

        [JsonProperty(PropertyName = "ipAddress")]
        public string IpAddress { get; set; }
    }

    public class PostBackupResult
    {
        [JsonProperty(PropertyName = "errors")]
        public string Errors { get; set; }
    }

    public class PostRRSetRequest
    {
        [JsonIgnore]
        public string ZoneId { get; set; }

        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }

        [JsonProperty(PropertyName = "ttl")]
        public int Ttl { get; set; }

        [JsonProperty(PropertyName = "records")]
        public Record[] Records { get; set; }
    }

    public class PostRRSetResult
    {
        [JsonProperty(PropertyName = "errors")]
        public string Errors { get; set; }
    }

    public class DeleteRRSetRequest
    {
        [JsonIgnore]
        public string ZoneId { get; private set; }

        [JsonProperty(PropertyName = "name")]
        public string RRSetName { get; private set; }

        [JsonProperty(PropertyName = "type")]
        public string RRSetType { get; private set; }
    }

    public class DeleteRRSetResult
    {
        [JsonProperty(PropertyName = "errors")]
        public string Errors { get; set; }
    }

    public class PutZoneRecordsRequest
    {
        [JsonIgnore]
        public string ZoneId { get; set; }

        public RRSet[] RRSets { get; set; }
    }

    public class PutZoneRecordsResult
    {
        [JsonProperty(PropertyName = "errors")]
        public string Errors { get; set; }
    }

    public class PostProvisionRequest
    {
        [JsonIgnore]
        public string ZoneId { get; set; }

        [JsonProperty(PropertyName = "templateName")]
        public string TemplateName { get; set; }

        [JsonProperty(PropertyName = "templateAttributes")]
        public Dictionary<string, string> TemplateParameters { get; set; }

        public class TemplateParameter
        {
            [JsonProperty(PropertyName = "domainName-hyphens")]
            public string DomainNameHyphens { get; set; }
        }
    }

    public class PostProvisionResult
    {
        [JsonProperty(PropertyName = "errors")]
        public string Errors { get; set; }

        [JsonProperty(PropertyName = "domainId")]
        public int? DomainId { get; set; }

        [JsonProperty(PropertyName = "availableWebServers")]
        public string[] AvailableWebServers { get; set; }

        [JsonProperty(PropertyName = "statusCode")]
        public string StatusCode { get; set; }
    }

    public class GetOperationRequest
    {
        [JsonProperty(PropertyName = "operationId", Required = Required.Always)]
        public string OperationId { get; set; }

    }

    public class GetOperationResult
    {
        public string Status { get; set; }
        public string ErrorMessage { get; set; }
        public bool IsSuccess => !string.IsNullOrWhiteSpace(Status) ? Status.ToUpperInvariant() == "SUCCESS" : false;
    }
}