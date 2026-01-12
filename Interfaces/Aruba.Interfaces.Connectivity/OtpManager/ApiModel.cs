using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;

namespace Aruba.Interfaces.Connectivity.OtpManager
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
        public ApiError ResultError { get; private set; }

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
            else if (response.StatusCode != HttpStatusCode.Unauthorized)
            {
                try
                {
                    result.ResultError = JsonConvert.DeserializeObject<ApiError>(result.ResponseContent);
                    result.IsValidResponseContent = true;
                }
                catch (Exception ex)
                {
                    result.ResponseProcessingError = ex;
                }
            }

            result.IsSuccess = response.IsSuccessStatusCode && result.IsValidResponseContent;

            return result;
        }

        public Exception AsException()
        {
            if (ResultError == null) return new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_OTPMANAGERAPI_RESPONSENOTVALID.AddPar((int)ResponseStatus, ResponseContent ?? "null"), ResponseProcessingError);

            if (ResultError.Is(ApiError.ChannelInfoNull)) return new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_OTPMANAGERAPI_PHONENUMBERNOTVALID.AddPar(ResultError.Code));
            if (ResultError.Is(ApiError.ChannelInfoInvalid)) return new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_OTPMANAGERAPI_PHONENUMBERNOTVALID.AddPar(ResultError.Code));
            if (ResultError.Is(ApiError.NotMobileNumber)) return new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_OTPMANAGERAPI_PHONENUMBERNOTVALID.AddPar(ResultError.Code));

            if (ResultError.Is(ApiError.AuthorizationVerificationCodeNull)) return new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_OTPMANAGERAPI_AUTHCODENOTSPECIFIED.AddPar(ResultError.Code));
            if (ResultError.Is(ApiError.AuthorizationRequestIdNotFound)) return new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_OTPMANAGERAPI_AUTHREQUESTNOTFOUND.AddPar(ResultError.Code));

            return new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_OTPMANAGERAPI_GENERICAPIERROR.AddPar(ResultError.Code, ResultError.Message));
        }
    }

    public class ApiError
    {
        public const string AuthorizationMaximumConcurrentOperation = "authorization.maximumConcurrentOperation";
        public const string AuthorizationMinimumCreationInterval = "authorization.minimumCreationInterval";
        public const string AuthorizationOpTypeInvalid = "authorization.opTypeInvalid";
        public const string AuthorizationStatusInvalid = "authorization.statusInvalid";
        public const string AuthorizationVerificationCodeNull = "authorization.verificationCodeNull";
        public const string AuthorizationRequestIdNotFound = "requestID.notFound";

        public const string ChannelInfoInvalid = "channelInfo.invalid";
        public const string ChannelInfoNull = "channelInfo.null";
        public const string EmailInvalid = "email.invalid";
        public const string EmailNotPec = "email.notPec";
        public const string NotMobileNumber = "mobile.notMobileNumber";

        public const string GenericError = "generic.error";
        public const string CircuitBreakerOpenState = "circuit.breaker.open.state";
        public const string RateLimiterReached = "rate.limiter.reached";

        [JsonProperty(Required = Required.Always)]
        public string Code { get; set; }

        public string Message { get; set; }

        public string Entity { get; set; }

        public int Status { get; set; }

        public bool Is(string code) => string.Equals(Code, code, StringComparison.InvariantCultureIgnoreCase);
    }

    public class SendOtpRequest
    {
        [JsonProperty(PropertyName = "appId")]
        public string AppId { get; set; }

        [JsonProperty(PropertyName = "operationType")]
        public string OperationType { get; set; }

        [JsonProperty(PropertyName = "channel")]
        public string Channel { get; set; }

        [JsonProperty(PropertyName = "channelInfo")]
        public string ChannelInfo { get; set; }

        [JsonProperty(PropertyName = "userId")]
        public string UserId { get; set; }

        [JsonProperty(PropertyName = "languageIsoCode")]
        public string LanguageIsoCode { get; set; }
    }

    public class SendOtpResult
    {
        [JsonProperty(Required = Required.Always)]
        public string AuthRequestId { get; set; }

        public int ExpireIn { get; set; }

        public int Interval { get; set; }

        public string Channel { get; set; }

        public string ChannelInfo { get; set; }

        public string OtpCode { get; set; }
    }

    public class CheckOtpRequest
    {
        [JsonIgnore]
        public string AuthRequestId { get; set; }

        [JsonProperty(PropertyName = "operationType")]
        public string OperationType { get; set; }

        [JsonProperty(PropertyName = "userId")]
        public string UserId { get; set; }

        [JsonProperty(PropertyName = "verificationCode")]
        public string VerificationCode { get; set; }

        [JsonProperty(PropertyName = "consumed")]
        public bool Consumed { get; set; }
    }

    public class CheckOtpResult
    {
        [JsonProperty(Required = Required.Always)]
        public bool Success { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public int? RemainingAttempts { get; set; }

        public DateTime ExpirationDate { get; set; }

        public string AuthPermission { get; set; }
    }
}
