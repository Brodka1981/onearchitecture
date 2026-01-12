using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberMigration.Validators
{
    public class CancelIncomingMigrationValidator : ApiControllerValidatorBase<DTO.CancelIncomingFiberMigrationRequest>
    {
        public CancelIncomingMigrationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.CancelIncomingFiberMigrationRequest request)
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