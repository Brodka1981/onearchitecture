using Aruba.Interfaces.Connectivity.Helpers;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;

namespace Aruba.Interfaces.Connectivity.Epay
{
    public class ApiResult<TData> where TData : ApiResponse
    {
        public string ApiEndpointUrl { get; private set; }
        public HttpStatusCode ResponseStatus { get; private set; }
        public string ResponseContent { get; private set; }
        public bool IsValidResponseContent { get; private set; }
        public Exception ResponseProcessingError { get; private set; }
        public string RequestPayload { get; set; }
        public string ResponsePayload { get; set; }

        public bool IsSuccess { get; private set; }
        public TData ResultData { get; private set; }
        public ApiResultCode? ResultCode => (ApiResultCode?)ResultData?.Result;
        public string ResultText => ResultData?.ResultText;

        public void EnsureSuccess()
        {
            if (IsSuccess)
            {
                var saleResponse = ResultData as SaleResponse;
                if (saleResponse != null && saleResponse.PinCredentials == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EPAYAPI_RESPONSENOTVALID, new ArgumentNullException("PinCredentials"));
                }

                return;
            }

            if (ResponseStatus == HttpStatusCode.OK && IsValidResponseContent)
            {
                if (ResultCode == ApiResultCode.AuthenticationError || ResultCode == ApiResultCode.LoginBlocked)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EPAYAPI_REQUESTREJECTED.AddPar($"{ResultCode} - {ResultText}"));
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EPAYAPI_PROCESSINGERROR.AddPar(ResultCode, ResultText));
                }
            }

            if (ResponseStatus == HttpStatusCode.BadRequest || ResponseStatus == HttpStatusCode.Unauthorized || ResponseStatus == HttpStatusCode.Forbidden || ResponseStatus == HttpStatusCode.RequestedRangeNotSatisfiable)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EPAYAPI_REQUESTREJECTED.AddPar($"HTTP{(int)ResponseStatus} - {ResponseStatus}"), ResponseProcessingError);
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EPAYAPI_RESPONSENOTVALID, ResponseProcessingError);
        }

        public static ApiResult<TData> FromHttpResponse(HttpResponseMessage response, string requestContent = null)
        {
            var payloadSerializer = new RestPayloadSerializer();

            var result = new ApiResult<TData>
            {
                ApiEndpointUrl = response.RequestMessage.RequestUri.ToString(),
                ResponseStatus = response.StatusCode,
                RequestPayload = payloadSerializer.SerializeRequest(response.RequestMessage, requestContent),
                ResponsePayload = payloadSerializer.SerializeResponse(response, string.Empty)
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

            if (response.StatusCode == HttpStatusCode.OK)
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

            result.IsSuccess = response.StatusCode == HttpStatusCode.OK && result.IsValidResponseContent && result.ResultCode == 0;
            result.ResponsePayload = payloadSerializer.SerializeResponse(response, result.ResponseContent);

            return result;
        }
    }

    public class ApiRequest
    {
        [JsonProperty(PropertyName = "AUTHORIZATION")]
        public AuthCredentials Authorization { get; set; }

        [JsonProperty(PropertyName = "TERMINALID")]
        public string TerminalId { get; set; }

        [JsonProperty(PropertyName = "TXID")]
        public string TxId { get; set; }

        [JsonIgnore]
        public DateTime? LocalDateTime { get; set; }

        [JsonProperty(PropertyName = "LOCALDATETIME")]
        private string LocalDateTimeFormatted => (LocalDateTime ?? DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss");

        [JsonProperty(PropertyName = "CARD")]
        public CardIdentity Card { get; set; }

        public class AuthCredentials
        {
            [JsonProperty(PropertyName = "USERNAME")]
            public string Username { get; set; }

            [JsonProperty(PropertyName = "PASSWORD")]
            public string Password { get; set; }
        }

        public class CardIdentity
        {
            [JsonProperty(PropertyName = "EAN")]
            public string Ean { get; set; }
        }
    }

    public class SaleRequest : ApiRequest
    {
        [JsonProperty(PropertyName = "TYPE")]
        private string Type { get; } = "SALE";

        [JsonProperty(PropertyName = "AMOUNT")]
        public int? Amount { get; set; }

        [JsonProperty(PropertyName = "CURRENCY")]
        public int? Currency { get; set; }
    }

    public class CancelationRequest : ApiRequest
    {
        [JsonProperty(PropertyName = "TYPE")]
        private string Type { get; } = "CANCEL";

        [JsonIgnore]
        public CancelMode Mode { get; set; }

        [JsonProperty(PropertyName = "MODE")]
        private string ModeValue => Mode.Value;

        [JsonProperty(PropertyName = "TXREF")]
        public string TxRef { get; set; }

        public class CancelMode
        {
            public static readonly CancelMode Manual = new CancelMode("MANUAL");
            public static readonly CancelMode Automatic = new CancelMode("AUTOMATIC");

            public string Value { get; }

            private CancelMode(string value)
            {
                Value = value;
            }
        }
    }

    public class ApiResponse
    {
        [JsonProperty(Required = Required.Always)]
        public string Type { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string TerminalId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DateTime? LocalDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DateTime? ServerDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string TxId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string HostTxId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Result { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string ResultText { get; set; }
    }

    public enum ApiResultCode
    {
        Ok = 0,
        CardInRequestedState = 3,
        CardDeactivated = 5,
        ReferencedTransactionNotFound = 8,
        CardUsed = 14,
        TransactionDuplicated = 34,
        LoginBlocked = 86,
        AuthenticationError = 9997
    }

    public class SaleResponse : ApiResponse
    {
        [JsonProperty(Required = Required.Default)]
        public PinIdentity PinCredentials { get; set; }

        public class PinIdentity
        {
            [JsonProperty(Required = Required.Always)]
            public string Pin { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string Serial { get; set; }
        }
    }
}