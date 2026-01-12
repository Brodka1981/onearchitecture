using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.WebApi.Infrastructure.Controllers.Permission.Validators
{
    public class PutOperationPermissionsValidator : ApiControllerValidatorBase<DTO.Permission.PutOperationPermissionsInternal>
    {

        public PutOperationPermissionsValidator(ApiControllerBase controller)
            : base(controller)
        {   }

        public override void Validate(DTO.Permission.PutOperationPermissionsInternal input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_REQUEST);

            if (input.OperationID < 0)
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_OPERATION_ID_NOT_SPECIFIED);
        }
    }
}