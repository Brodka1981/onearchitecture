using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFCancelIncomingFiberMigrationValidator : WorkflowOperationValidatorBase<DTO.CancelIncomingFiberMigrationRequest>
    {
        public override void Validate(DTO.CancelIncomingFiberMigrationRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            if (string.IsNullOrWhiteSpace(request.Operator))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
            }

            ReadModel.FiberServiceMigration migration = deliveryReadModelInterface.GetFiberServiceMigration(request.MigrationId);
            if (migration == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONNOTEXIST);
            }
        }
    }
}