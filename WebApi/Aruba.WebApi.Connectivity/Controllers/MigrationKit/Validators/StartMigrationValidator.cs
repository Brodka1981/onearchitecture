using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.MigrationKit.Validators
{
    public class StartMigrationValidator : ApiControllerValidatorBase<DTO.MigrationKitStartMigrationRequest>
    {
        public StartMigrationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.MigrationKitStartMigrationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ListId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_LISTIDNOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var migrationList = deliveryReadModelInterface.GetMigrationKitListByListId(request.ListId);

            if (migrationList == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_LISTIDNOTEXIST);
            }

            if (migrationList.WorkOrdersCreationStatusId != 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_WORKORDER_ALREADY_STARTED);
            }

            if (migrationList.IsDeleted)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_LIST_MARKED_AS_DELETED);
            }
        }
    }
}