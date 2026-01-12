using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.NV3
{
    public class ApiResult
    {
        public string ApiEndpointUrl { get; protected set; }
        public string CorrelationId { get; protected set; }
        public string ConversationId { get; protected set; }
        public string RequestContent { get; protected set; }
        public Exception RequestProcessingError { get; protected set; }
        public HttpStatusCode? ResponseStatus { get; protected set; }
        public string ResponseContent { get; protected set; }
        public Exception ResponseProcessingError { get; protected set; }
        public bool IsResultValid { get; protected set; }
        public bool IsSuccess { get; protected set; }
        public bool IsAuthError { get; protected set; }
        public void EnsureSuccess()
        {
            if (RequestProcessingError != null)
            {
                throw new WorkflowOperationException(
                    MessageCodesNotification.ERR_NV3_REQUEST_ERROR.AddPar(ApiEndpointUrl,
                        CorrelationId ?? "(unknown)",
                        ConversationId ?? "(unknown)",
                        RequestContent ?? "(unknown)",
                        RequestProcessingError.ToString()));

            }

            if (ResponseProcessingError != null)
            {
                throw new WorkflowOperationException(
                    MessageCodesNotification.ERR_NV3_RESPONSE_ERROR.AddPar(ApiEndpointUrl,
                        CorrelationId ?? "(unknown)",
                        ConversationId ?? "(unknown)",
                        RequestContent ?? "(unknown)",
                        ResponseStatus != null ? ResponseStatus.ToString() : "(unknown)",
                        ResponseContent ?? "(unknown)",
                        ResponseProcessingError.ToString()));
            }
        }

        public MessageCode ResultSuccess
        {
            get
            {
                if (!IsSuccess)
                    return null;

                return MessageCodesNotification.INFO_NV3_RESPONSE.AddPar(ApiEndpointUrl,
                    CorrelationId ?? "(unknown)",
                    ConversationId ?? "(unknown)",
                    RequestContent ?? "(unknown)",
                    ResponseContent ?? "(unknown)");
            }
        }

        public static ApiResult FromRequestException(string apiEndpointUrl, string conversationId, string correlationId, string requestContent, Exception exception)
        {
            return new ApiResult
            {
                ApiEndpointUrl = apiEndpointUrl,
                ConversationId = conversationId,
                CorrelationId = correlationId,
                RequestContent = requestContent,
                RequestProcessingError = exception
            };
        }

    }
    public class ApiResult<TData> : ApiResult
    {
        public TData ResultData { get; private set; }

        public static ApiResult<TData> FromHttpResponse(string conversationId, string correlationId, string requestContent, HttpResponseMessage response)
        {
            var result = new ApiResult<TData>
            {
                ApiEndpointUrl = response.RequestMessage.RequestUri.ToString(),
                ResponseStatus = response.StatusCode,
                ConversationId = conversationId,
                CorrelationId = correlationId,
                RequestContent = requestContent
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
                    NotificationApiResponse<TData> notificationApiResponse = JsonConvert.DeserializeObject<NotificationApiResponse<TData>>(result.ResponseContent);
                    if (notificationApiResponse.Success)
                    {
                        result.ResultData = notificationApiResponse.Body;
                        result.IsResultValid = true;
                    }
                    else
                    {
                        result.IsAuthError = CheckAuthError(notificationApiResponse.ResultCode);
                        result.ResponseProcessingError = new WorkflowOperationException(MessageCodesNotification.ERR_NV3_PROCESSING_ERROR.AddPar(notificationApiResponse.ResultCode, notificationApiResponse.ResultMessage));
                    }
                }
                catch (Exception ex)
                {
                    result.ResponseProcessingError = ex;
                }
            }
            else
            {
                try
                {
                    NotificationApiResponse apiResponse = JsonConvert.DeserializeObject<NotificationApiResponse>(result.ResponseContent);
                    result.ResponseContent = apiResponse.MessageDetail;
                }
                catch (Exception ex)
                {
                    result.ResponseProcessingError = ex;
                }

            }

            result.IsSuccess = response.IsSuccessStatusCode && result.IsResultValid;

            return result;
        }

        public static ApiResult<TData> FromApiResult(ApiResult apiResult)
        {
            return new ApiResult<TData>
            {
                ApiEndpointUrl = apiResult.ApiEndpointUrl,
                CorrelationId = apiResult.CorrelationId,
                ConversationId = apiResult.ConversationId,
                RequestProcessingError = apiResult.RequestProcessingError,
                RequestContent = apiResult.RequestContent,
                ResponseProcessingError = apiResult.ResponseProcessingError,
                ResponseContent = apiResult.ResponseContent,
                ResponseStatus = apiResult.ResponseStatus,
                IsSuccess = apiResult.IsSuccess,
                IsAuthError = apiResult.IsAuthError,
                IsResultValid = apiResult.IsResultValid,
            };
        }


        private static bool CheckAuthError(string messageCode) =>
            string.Equals(messageCode, MessageCodeAuth.AUTH_LOGIN_KO.Code, StringComparison.InvariantCultureIgnoreCase)
            || string.Equals(messageCode, MessageCodeAuth.AUTH_TOKEN_KO.Code, StringComparison.InvariantCultureIgnoreCase);


    }
}
