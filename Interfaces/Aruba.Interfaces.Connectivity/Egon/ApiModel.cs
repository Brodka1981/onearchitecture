using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;

namespace Aruba.Interfaces.Connectivity.Egon
{
    public class ApiResult<TData>
    {
        public string ApiEndpointUrl { get; private set; }
        public HttpStatusCode ResponseStatus { get; private set; }
        public string ResponseContent { get; private set; }
        public bool IsValidResponseContent { get; private set; }
        public Exception ResponseProcessingError { get; private set; }

        public bool IsSuccess { get; private set; }
        public long? ResultCode { get; private set; }
        public string ResultDescription { get; private set; }

        public TData ResultData { get; private set; }

        public void EnsureSuccess()
        {
            if (IsSuccess) return;

            if (IsValidResponseContent)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EGONAPI_PROCESSINGERROR.AddPar(ApiEndpointUrl, ResultCode?.ToString() ?? "(unknown)" , ResultDescription ?? "(unknown)"));
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EGONAPI_RESPONSENOTVALID.AddPar(ApiEndpointUrl, (int)ResponseStatus, ResponseContent ?? "null"), ResponseProcessingError);
        }

        public static ApiResult<TData> FromHttpResponse(HttpResponseMessage response, string requestUrl)
        {
            var result = new ApiResult<TData>
            {
                ApiEndpointUrl = requestUrl,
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

            if (result.IsValidResponseContent && result.ResultData is NormalizedAddressResponse)
            {
                var status = (result.ResultData as NormalizedAddressResponse).Status;

                result.ResultCode = status.Code.Value;
                result.ResultDescription = status.Description;
            }

            result.IsSuccess = response.IsSuccessStatusCode && result.IsValidResponseContent && result.ResultCode == 0;

            return result;
        }
    }

    public class ApiCredentials
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class NormalizedAddressRequest
    {
        public string CountryCode { get; set; }
        public string ProvinceCode { get; set; }
        public string ZipCode { get; set; }
        public string CityName { get; set; }
        public string AddressName { get; set; }
        public string AddressNumber { get; set; }

        public string ToUrl(string apiUrl, ApiCredentials apiCredentials)
        {
            var parameters = new Dictionary<string, string>
            {
                { "USER", apiCredentials.Username },
                { "PASW", apiCredentials.Password },

                { "DSXCNY", CountryCode },
                { "DSXDPT", ProvinceCode },
                { "CDXZIP", ZipCode },
                { "DSXCNL", CityName },
                { "DSXVIA", AddressName },
                { "DSXESP", AddressNumber }
            };
            return $"{apiUrl}?{string.Join("&", parameters.Select(param => $"{param.Key}={HttpUtility.UrlEncode(param.Value)}"))}";
        }
    }

    public class NormalizedAddressResponse
    {
        [JsonProperty(PropertyName = "ERR", Required = Required.Always)]
        public ERR Status { get; set; }

        public class ERR
        {
            [JsonProperty(PropertyName = "WP9STC", Required = Required.Always)]
            public LongValue Code { get; set; }

            [JsonProperty(PropertyName = "DSXERR", Required = Required.AllowNull)]
            public string Description { get; set; }
        }

        [JsonProperty(PropertyName = "SOG", Required = Required.Always)]
        public List<SOG> Results { get; set; }

        public class SOG
        {
            [JsonProperty(PropertyName = "INR_620", Required = Required.Always)]
            public INR620 NormalizedData { get; set; }

            [JsonProperty(PropertyName = "SEG", Required = Required.Always)]
            public SEG NormalizationResult { get; set; }

            public class INR620
            {
                [JsonProperty(PropertyName = "DSXLPOUFF")]
                public DSXLPOUFF City { get; set; }

                public class DSXLPOUFF
                {
                    [JsonProperty(PropertyName = "DSXDPT")]
                    public string ProvinceCode { get; set; }

                    [JsonProperty(PropertyName = "DSXCNL")]
                    public string CityName { get; set; }
                }

                [JsonProperty(PropertyName = "DSXSTRUFF")]
                public DSXSTRUFF Address { get; set; }

                public class DSXSTRUFF
                {
                    [JsonProperty(PropertyName = "DSXADD")]
                    public string CompleteAddress { get; set; }

                    [JsonProperty(PropertyName = "DSXST1")]
                    public DSXST1 AddressName { get; set; }

                    public class DSXST1
                    {
                        [JsonProperty(PropertyName = "DSXSTR")]
                        public string CompleteName { get; set; }

                        [JsonProperty(PropertyName = "DSXDUG")]
                        public string Type { get; set; }

                        [JsonProperty(PropertyName = "DSXVIA")]
                        public string Name { get; set; }
                    }
                }

                [JsonProperty(PropertyName = "CIVICOST1")]
                public CIVICOST1 AddressNumber { get; set; }

                public class CIVICOST1
                {
                    [JsonProperty(PropertyName = "CDPOBJCIV")]
                    public LongValue EgonAddressId { get; set; }

                    [JsonProperty(PropertyName = "NRPNUMCIV")]
                    public LongValue Number { get; set; }

                    [JsonProperty(PropertyName = "DSXESP")]
                    public string NumberExtension { get; set; }
                }

                [JsonProperty(PropertyName = "CDXSTAPLCOBJ")]
                public CDXSTAPLCOBJ IstatCode { get; set; }

                public class CDXSTAPLCOBJ
                {
                    [JsonProperty(PropertyName = "CDXCNL")]
                    public string Value { get; set; }
                }

                [JsonProperty(PropertyName = "CDXZIP")]
                public string ZipCode { get; set; }
            }

            public class SEG
            {
                [JsonProperty(PropertyName = "ERR_620_ELE")]
                public ERR620ELE Result { get; set; }

                public class ERR620ELE
                {
                    [JsonProperty(PropertyName = "ERR_620", Required = Required.Always)]
                    public List<ERR620> ReturnCodes { get; set; }

                    public class ERR620
                    {
                        [JsonIgnore]
                        public bool IsInfo => Severity == 0;

                        [JsonIgnore]
                        public bool IsWarning => Severity == 1;

                        [JsonIgnore]
                        public bool IsError => Severity > 1;

                        [JsonProperty(PropertyName = "FLXSEG", Required = Required.Always)]
                        public int Severity { get; set; }

                        [JsonProperty(PropertyName = "CDPSEG", Required = Required.Always)]
                        public LongValue Code { get; set; }

                        [JsonProperty(PropertyName = "DSXSEG", Required = Required.AllowNull)]
                        public string Description { get; set; }
                    }
                }
            }
        }

        public class LongValue
        {
            [JsonProperty(PropertyName = "lValue", Required = Required.Always)]
            public long Value { get; set; }
        }
    }
}