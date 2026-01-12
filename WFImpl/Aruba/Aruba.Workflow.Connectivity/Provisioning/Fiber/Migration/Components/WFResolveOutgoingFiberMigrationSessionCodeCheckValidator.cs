using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFResolveOutgoingFiberMigrationSessionCodeCheckValidator : WorkflowOperationValidatorBase<DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest>
    {
        public override void Validate(DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            if (string.IsNullOrWhiteSpace(request.Operator))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
            }

            if (request.Note != null && request.Note.Length > 255)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_VALUETOOLONG.AddPar(nameof(request.Note), 255));
            }

            ReadModel.FiberServiceMigration migration = deliveryReadModelInterface.GetFiberServiceMigration(request.MigrationId);
            if (migration == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONNOTEXIST);
            }
        }
    }
}