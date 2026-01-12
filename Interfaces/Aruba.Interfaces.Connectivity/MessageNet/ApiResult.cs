using Aruba.MessageBrokerSystem.Entities;
using System.Net;

namespace Aruba.Interfaces.Connectivity.MessageNet
{
    public abstract class ApiResult
    {
        public string RequestRawMasked { get; set; }
        public string RequestContentMasked { get; set; }

        public string ResponseRaw { get; set; }
        public string ResponseContentRaw { get; set; }
        public string ResponseContentPretty { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }

        public bool IsSuccess { get; set; }
        public string FaultMessage { get; set; }

        public string ErrorCode { get; set; }
        public string ErrorDescription { get; set; }

        public bool IsSucceeded(out string errorDetails)
        {
            errorDetails = null;

            if (IsSuccess)
                return true;
            
            errorDetails = string.IsNullOrWhiteSpace(FaultMessage) ? $"{ResponseStatus} ({(int)ResponseStatus})" : FaultMessage;
            return false;
        }

        public void EnsureSuccess()
        {
            string errorDetails;
            if (!IsSucceeded(out errorDetails))
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_MESSAGENET_APIERROR.AddPar(errorDetails));
        }
    }

    public class ApiResult<TResponse> : ApiResult
    {
        public TResponse ResponseContent { get; set; }
    }
}
