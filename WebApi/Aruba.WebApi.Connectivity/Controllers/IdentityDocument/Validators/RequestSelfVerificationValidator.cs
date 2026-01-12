using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.IdentityDocument.Validators
{
    public class RequestSelfVerificationValidator : ApiControllerValidatorBase<DTO.FiberIdentityDocumentSelfVerificationRequest>
    {
        public RequestSelfVerificationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberIdentityDocumentSelfVerificationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(request.SessionId) || request.SessionId.Length > 50)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(request.SessionId)));
            }

            if (!Enum.IsDefined(typeof(DTO.Enums.FiberServiceIdentityDocumentType), request.DocumentType))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_PARAMVALUENOTVALID.AddPar(nameof(request.DocumentType)));
            }

            ValidateSecureParameter(request.DocumentNumber, nameof(request.DocumentNumber));
            ValidateSecureParameter(request.IssueDate, nameof(request.IssueDate));
            ValidateSecureParameter(request.ExpirationDate, nameof(request.ExpirationDate));
            ValidateSecureParameter(request.FirstName, nameof(request.FirstName));
            ValidateSecureParameter(request.LastName, nameof(request.LastName));

            if (request.PhoneNumber != null)
            {
                ValidateSecureParameter(request.PhoneNumber, nameof(request.PhoneNumber));
            }
        }

        private static void ValidateSecureParameter(SecureString parameter, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(parameter?.SecureData) || parameter?.IsCrypted != true)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_SECUREPARAMPAYLOADINCOMPLETE.AddPar(parameterName));
            }
        }
    }
}
