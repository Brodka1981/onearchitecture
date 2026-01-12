using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.MigrationKit.Validators
{
    public class CreateMigrationListValidator : ApiControllerValidatorBase<DTO.MigrationKitCreateListRequest>
    {
        public CreateMigrationListValidator(ApiControllerBase controller) : base(controller) { }


        public override void Validate(DTO.MigrationKitCreateListRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }
        }
    }
}