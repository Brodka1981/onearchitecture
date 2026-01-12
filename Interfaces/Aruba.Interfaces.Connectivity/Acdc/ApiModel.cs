using Aruba.MessageBrokerSystem.Entities;
using System.Net;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Connectivity.Acdc
{
    public class ApiResult
    {
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }
        public bool? IsValidDataResult { get; set; }

        public ReadModel.FiberServiceAcdcStatusResult ResultData { get; set; }

        public bool IsSuccess { get; set; }

        public void EnsureSuccess()
        {
            if (IsValidDataResult == false)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACDCPROCESSING_ACDCRESPONSENOTVALID.AddPar((int)ResponseStatus, ResponseContent ?? "null"));
            }

            if (!IsSuccess)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACDCPROCESSING_ACDCREQUESTREJECTED.AddPar($"{ResponseStatus} ({(int)ResponseStatus})"));
            }
        }
    }
}