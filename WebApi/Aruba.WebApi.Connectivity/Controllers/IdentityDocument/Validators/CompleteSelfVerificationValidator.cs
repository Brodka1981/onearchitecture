using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.IdentityDocument.Validators
{
    public class CompleteSelfVerificationValidator : ApiControllerValidatorBase<DTO.FiberIdentityDocumentSelfVerificationCompletionRequest>
    {
        public CompleteSelfVerificationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberIdentityDocumentSelfVerificationCompletionRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(request.SessionId) || request.SessionId.Length > 50)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(request.SessionId)));
            }

            if (string.IsNullOrWhiteSpace(request.VerificationId) || request.VerificationId.Length > 255)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(request.VerificationId)));
            }

            if (request.VerificationCode == null || string.IsNullOrWhiteSpace(request.VerificationCode.SecureData))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_VERIFICATIONCODENOTSPECIFIED);
            }

            if (!request.VerificationCode.IsCrypted)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_SECUREPARAMPAYLOADINCOMPLETE.AddPar(nameof(request.VerificationCode)));
            }
        }
    }
}
