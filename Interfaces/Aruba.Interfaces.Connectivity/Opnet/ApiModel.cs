using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;

namespace Aruba.Interfaces.Connectivity.Opnet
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

    public class GpsAddressRequest
    {
        public string City { get; set; }

        public string Address { get; set; }

        public string AddressNumber { get; set; }

        public string AddressNumberExtension { get; set; }
    }

    public class GenericCoverageRequest
    {
        [JsonProperty(Required = Required.Always, PropertyName = "egon")]
        public string Egon { get; set; }

        [JsonProperty(Required = Required.Always, PropertyName = "lon")]
        public string Longitude { get; set; }

        [JsonProperty(Required = Required.Always, PropertyName = "lat")]
        public string Latitude { get; set; }

        [JsonProperty(Required = Required.Always, PropertyName = "appId")]
        public int AppId { get; set; }
    }

    public class GpsAddressResult
    {
        [JsonProperty(Required = Required.AllowNull, PropertyName = "error")]
        public string ErrorMessage { get; set; }

        [JsonProperty(Required = Required.AllowNull, PropertyName = "details")]
        public GpsAddressResultDetails Details { get; set; }

        public class GpsAddressResultDetails
        {
            [JsonProperty(Required = Required.Always, PropertyName = "egon_code")]
            public string Egon { get; set; }

            [JsonProperty(Required = Required.Always, PropertyName = "latitude")]
            public string Latitude { get; set; }

            [JsonProperty(Required = Required.Always, PropertyName = "longitude")]
            public string Longitude { get; set; }
        }
    }



    public class GenericCoverageResult
    {
        [JsonProperty(Required = Required.Always, PropertyName = "message")]
        public string Message { get; set; }

        [JsonProperty(Required = Required.AllowNull, PropertyName = "data")]
        public DataResult Data { get; set; }

        public class DataResult
        {
            [JsonProperty(Required = Required.AllowNull, PropertyName = "codiceVerifica")]
            public string Code { get; set; }

            [JsonProperty(Required = Required.AllowNull, PropertyName = "tecnologie")]
            public List<Technology> Technologies { get; set; }

            [JsonProperty(Required = Required.AllowNull, PropertyName = "prodotti")]
            public List<Product> Products { get; set; }

            public class Technology
            {
                [JsonProperty(Required = Required.AllowNull, PropertyName = "codice")]
                public string Code { get; set; }

                [JsonProperty(Required = Required.AllowNull, PropertyName = "descrizione")]
                public string Description { get; set; }

                [JsonProperty(Required = Required.AllowNull, PropertyName = "priorita")]
                public int Priority { get; set; }
            }

            public class Product
            {
                [JsonProperty(Required = Required.AllowNull, PropertyName = "id")]
                public int Id { get; set; }

                [JsonProperty(Required = Required.AllowNull, PropertyName = "nomeOfferta")]
                public string OfferName { get; set; }

                [JsonProperty(Required = Required.AllowNull, PropertyName = "vasInclusi")]
                public string Vasincluded { get; set; }

                [JsonProperty(Required = Required.AllowNull, PropertyName = "tecnologia")]
                public string Technology { get; set; }
                
                [JsonProperty(Required = Required.AllowNull, PropertyName = "codiceProdottoConnettivita")]
                public string ConnectivityProductCode { get; set; }

                [JsonProperty(Required = Required.AllowNull, PropertyName = "codiceProdottoVas")]
                public string VasProductCode { get; set; }

                [JsonProperty(Required = Required.AllowNull, PropertyName = "descrizione")]
                public string Description { get; set; }

                [JsonProperty(Required = Required.AllowNull, PropertyName = "connettivita")]
                public string Connectivity { get; set; }
            }
        }
    }
}