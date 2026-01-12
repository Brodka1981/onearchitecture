using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.MigrationKit.Validators
{
    public class DeleteMigrationListValidator : ApiControllerValidatorBase<DTO.MigrationKitDeleteListRequest>
    {
        public DeleteMigrationListValidator(ApiControllerBase controller) : base(controller) { }


        public override void Validate(DTO.MigrationKitDeleteListRequest request)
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
        }
    }
}