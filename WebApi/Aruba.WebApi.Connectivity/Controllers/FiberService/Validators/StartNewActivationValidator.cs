using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class StartNewActivationValidator : ApiControllerValidatorBase<DTO.StartFiberActivationRequest>
    {
        public StartNewActivationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.StartFiberActivationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            if (request.MigrationId.HasValue && request.MigrationId.Value < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONNOTSPECIFIED);
            }

            if (request.IsAutomaticRequest)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_APIREQUESTVALUEFIXED.AddPar(nameof(request.IsAutomaticRequest), "false"));
            }

            if (string.IsNullOrWhiteSpace(request.Operator))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
            }

            if (request.NewContactData != null && !string.IsNullOrWhiteSpace(request.NewContactData.PhoneNumber) && !PhoneNumberHelper.IsValid(request.NewContactData.PhoneNumber))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_PHONENUMBERNOTVALID);
            }
        }
    }
}