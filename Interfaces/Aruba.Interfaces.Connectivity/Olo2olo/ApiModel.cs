using Aruba.MessageBrokerSystem.Entities;
using System.Net;

namespace Aruba.Interfaces.Connectivity.Olo2olo
{
    public class ApiResult
    {
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }
        public bool? IsValidDataResult { get; set; }

        public bool IsSuccess { get; set; }
        public string FaultMessage { get; set; }

        public void EnsureSuccess()
        {
            if (IsValidDataResult == false)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OLO2OLOPROCESSING_APIDATARESULTNOTVALID);
            }

            if (!IsSuccess)
            {
                string errorDetails = string.IsNullOrWhiteSpace(FaultMessage) ? $"{ResponseStatus} ({(int)ResponseStatus})" : FaultMessage;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OLO2OLOPROCESSING_APIREQUESTREJECTED.AddPar(errorDetails));
            }
        }
    }

    public class ApiResult<TData> : ApiResult
    {
        public TData ResultData { get; set; }
    }
}