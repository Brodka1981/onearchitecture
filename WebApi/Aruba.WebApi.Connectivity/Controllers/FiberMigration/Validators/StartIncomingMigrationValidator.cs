using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberMigration.Validators
{
    public class StartIncomingMigrationValidator : ApiControllerValidatorBase<DTO.StartIncomingFiberMigrationRequest>
    {
        public StartIncomingMigrationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.StartIncomingFiberMigrationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (!request.MigrationId.HasValue || request.MigrationId.Value < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONNOTSPECIFIED);
            }

            if (request.IsAutomaticRequest)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_APIREQUESTVALUEFIXED.AddPar(nameof(request.IsAutomaticRequest), "false"));
            }

            if (request.ActivationOrderId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_APIREQUESTVALUEFIXED.AddPar(nameof(request.ActivationOrderId), "null"));
            }

            if (string.IsNullOrWhiteSpace(request.Operator))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
            }
        }
    }
}