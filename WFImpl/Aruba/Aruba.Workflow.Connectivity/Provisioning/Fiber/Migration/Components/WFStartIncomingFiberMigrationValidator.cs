using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFStartIncomingFiberMigrationValidator : WorkflowOperationValidatorBase<DTO.StartIncomingFiberMigrationRequest>
    {
        public override void Validate(DTO.StartIncomingFiberMigrationRequest request)
        {
            if (request.IsAutomaticRequest && !request.ActivationOrderId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_ACTIVATIONORDERNOTSPECIFIED);
            }

            if (!request.IsAutomaticRequest)
            {
                if (!request.MigrationId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONNOTSPECIFIED);
                }

                if (string.IsNullOrWhiteSpace(request.Operator))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
                }
            }

            if (request.NewMigrationData != null)
            {
                if (string.IsNullOrWhiteSpace(request.NewMigrationData.CowCode) || request.NewMigrationData.CowCode.Length > 3)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_NEWPARAMETERNOTVALID.AddPar("COW", 3));
                }

                if (string.IsNullOrWhiteSpace(request.NewMigrationData.CorCode) || request.NewMigrationData.CorCode.Length > 12)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_NEWPARAMETERNOTVALID.AddPar("COR", 12));
                }

                if (string.IsNullOrWhiteSpace(request.NewMigrationData.CosCode) || request.NewMigrationData.CosCode.Length > 3)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_NEWPARAMETERNOTVALID.AddPar("COS", 3));
                }
            }

            if (request.MigrationId.HasValue)
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberServiceMigration migration = deliveryReadModelInterface.GetFiberServiceMigration(request.MigrationId.Value);
                if (migration == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONNOTEXIST);
                }
            }
        }
    }
}