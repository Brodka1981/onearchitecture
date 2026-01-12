using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;

namespace Aruba.Interfaces.Connectivity.Eolo
{
    public class ApiResult<TData>
    {
        public string ApiEndpointUrl { get; private set; }
        public HttpStatusCode ResponseStatus { get; private set; }
        public string ResponseContent { get; private set; }
        public bool IsValidResponseContent { get; private set; }
        public Exception ResponseProcessingError { get; private set; }

        public bool IsSuccess { get; private set; }
        public TData ResultData { get; private set; }
        public List<ApiError> ResultErrors { get; private set; }

        public void EnsureSuccess()
        {
            if (IsSuccess) return;

            if (ResultErrors?.Count > 0)
            {
                string errors = string.Join(" | ", ResultErrors.Select(error => $"[{error.Code}] {error.Message}"));
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EOLOAPI_APIERROR.AddPar(ApiEndpointUrl, (int)ResponseStatus, errors));
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EOLOAPI_RESPONSEERROR.AddPar(ApiEndpointUrl, (int)ResponseStatus, ResponseContent ?? "null"), ResponseProcessingError);
        }

        public static ApiResult<TData> FromHttpResponse(HttpResponseMessage response)
        {
            var result = new ApiResult<TData>
            {
                ApiEndpointUrl = response.RequestMessage.RequestUri.ToString(),
                ResponseStatus = response.StatusCode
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
                Dictionary<string, string> errors = null;
                try
                {
                    errors = JsonConvert.DeserializeObject<Dictionary<string, string>>(result.ResponseContent);
                }
                catch (Exception ex)
                {
                    result.ResponseProcessingError = ex;
                }

                if (errors?.Count > 0)
                {
                    result.ResultErrors = errors.Select(error => new ApiError(error.Key, error.Value)).ToList();
                    result.IsValidResponseContent = true;
                }
            }

            result.IsSuccess = response.IsSuccessStatusCode && result.IsValidResponseContent;

            return result;
        }
    }

    public class ApiError
    {
        public const string NotAuthenticated = "NotAuthenticated";

        public string Code { get; }
        public string Message { get; }

        public ApiError(string code, string message)
        {
            Code = code;
            Message = message;
        }

        public bool Is(string code) => string.Equals(Code, code, StringComparison.InvariantCultureIgnoreCase);
    }

    public class GenericCoverageRequest
    {
        [JsonProperty(PropertyName = "toponymCode")]
        public string ToponymCode { get; set; }

        [JsonProperty(PropertyName = "address")]
        public string Address { get; set; }

        [JsonProperty(PropertyName = "addressNumber")]
        public string AddressNumber { get; set; }

        [JsonProperty(PropertyName = "city")]
        public string City { get; set; }

        [JsonProperty(PropertyName = "postalCode")]
        public string PostalCode { get; set; }

        [JsonProperty(PropertyName = "districtCode")]
        public string DistrictCode { get; set; }
    }

    public class GenericCoverageResult
    {
        [JsonProperty(Required = Required.Always)]
        public string CoverageResult { get; set; }

        [JsonProperty(Required = Required.AllowNull, NullValueHandling = NullValueHandling.Ignore)]
        public EwgDataResult EwgData { get; set; } = new EwgDataResult();

        [JsonProperty(Required = Required.AllowNull, NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Technologies { get; set; } = new List<string>();

        public class EwgDataResult
        {
            [JsonProperty(Required = Required.Always)]
            public string EwgResult { get; set; }

            [JsonProperty(Required = Required.AllowNull)]
            public bool? IsCoveredBy200 { get; set; }

            [JsonProperty(Required = Required.AllowNull)]
            public bool? IsCoveredBy300 { get; set; }
        }
    }

    public class TokenResult
    {
        [JsonProperty(PropertyName = "access_token", Required = Required.Always)]
        public string AccessToken { get; set; }

        [JsonProperty(PropertyName = "expires_in")]
        public string ExpiresIn { get; set; }
    }
}