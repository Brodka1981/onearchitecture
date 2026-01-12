using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit.Validators
{
    public class WFStartMigrationValidator : WorkflowOperationValidatorBase<DTO.MigrationKitStartMigrationRequest>
    {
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
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var migrationList = deliveryReadModelInterface.GetMigrationKitListByListId(request.ListId);
            if (migrationList == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_LISTIDNOTEXIST);
            }

            if (migrationList.WorkOrdersCreationStatusId > (int)ReadModel.Enums.MigrationKitWorkOrdersCreationStatuses.WorkOrdersNotCreated)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_MIGRATIONKIT_MIGRATIONNOTPOSSIBLE);
            }
        }
    }
}