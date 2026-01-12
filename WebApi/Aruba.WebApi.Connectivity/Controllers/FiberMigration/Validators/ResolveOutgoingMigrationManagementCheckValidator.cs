using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberMigration.Validators
{
    public class ResolveOutgoingMigrationManagementCheckValidator : ApiControllerValidatorBase<DTO.ResolveOutgoingFiberMigrationManagementCheckRequest>
    {
        public ResolveOutgoingMigrationManagementCheckValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ResolveOutgoingFiberMigrationManagementCheckRequest request)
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