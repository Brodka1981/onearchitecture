using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;

namespace Aruba.Workflow.WebApi.ArubaCoreSso
{
    public class UserMigrationApiResult
    {
        public string ApiEndpointUrl { get; private set; }
        public HttpStatusCode ResponseStatus { get; private set; }
        public bool IsSuccess { get; private set; }
        public string RequestContent { get; set; }
        public string ResponseContent { get; private set; }
        public bool IsValidResponseContent { get; private set; }
        public UserMigrationApiResponse ResultData { get; private set; }
        public Exception ResponseProcessingError { get; private set; }

        public void EnsureSuccess()
        {
            if (IsSuccess && ResultData.Processed)
                return;

            throw new WorkflowOperationException(
                    MessageCodesSSO.ERR_SSO_MIGRATIONAPI_RESPONSEERROR.AddPar(ApiEndpointUrl,
                        RequestContent ?? "(unknown)",
                        ResponseStatus.ToString(),
                        ResponseContent ?? "(unknown)",
                        ResponseProcessingError?.ToString()));
        }

        public static UserMigrationApiResult FromHttpResponse(HttpResponseMessage response, string contentBody = null)
        {
            var result = new UserMigrationApiResult
            {
                ApiEndpointUrl = response.RequestMessage.RequestUri.ToString(),
                RequestContent = contentBody,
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

            try
            {
                result.ResultData = JsonConvert.DeserializeObject<UserMigrationApiResponse>(result.ResponseContent);
                result.IsValidResponseContent = true;
            }
            catch (Exception ex)
            {
                result.ResponseProcessingError = ex;
            }

            result.IsSuccess = response.IsSuccessStatusCode && result.IsValidResponseContent;

            return result;
        }
    }

    public class UserMigrationApiResponse
    {
        public bool Processed { get; set; }
        public string Message { get; set; }
        public string Path { get; set; }
        public int? Status { get; set; }
        public string Error { get; set; }
    }
}