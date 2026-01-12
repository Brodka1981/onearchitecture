using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberMigration.Validators
{
    public class ResolveOutgoingMigrationSessionCodeCheckValidator : ApiControllerValidatorBase<DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest>
    {
        public ResolveOutgoingMigrationSessionCodeCheckValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.MigrationId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONNOTSPECIFIED);
            }
        }
    }
}