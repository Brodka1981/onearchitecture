using Aruba.MessageBrokerSystem.Entities;
using System.Net;

namespace Aruba.Interfaces.Connectivity.RadiusLog
{
    public class ApiResult
    {
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }

        public bool IsSuccess { get; set; }

        public void EnsureSuccess()
        {
            if (!IsSuccess)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_RADIUSLOGRESPONSENOTVALID.AddPar((int)ResponseStatus, ResponseContent ?? "null"));
            }
        }
    }

    public class ApiResult<TData> : ApiResult
    {
        public TData ResultData { get; set; }
    }
}