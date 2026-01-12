using Aruba.MessageBrokerSystem.Entities;
using OpenFiberChangeSetupService = Aruba.ServiceReferences.OpenFiberChangeSetupService;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    internal class OpenFiberProvisioningOperation
    {
        public OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream_Req Request { get; set; }
        public OpenFiberChangeSetupService.Response Response { get; set; }

        public OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamRequest WrappedRequest => new OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamRequest(Request);
        public OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamResponse WrappedResponse => new OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamResponse(Response);

        public bool IsSuccess => Response != null && Response.ESITO == "0";

        public void EnsureSuccess()
        {
            if (!IsSuccess)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPENFIBERREQUESTREJECTED.AddPar(Response.CODICE_MOTIVAZIONE ?? string.Empty, Response.MOTIVAZIONE ?? string.Empty));
            }
        }

        public ReadModel.FiberProvisioningOperationResult ToResult() => new ReadModel.FiberProvisioningOperationResult
        {
            IsProvisioningSuccess = IsSuccess,
            ProvisioningResultCode = Response?.CODICE_MOTIVAZIONE,
            ProvisioningResultMessage = Response?.MOTIVAZIONE
        };
    }

}
