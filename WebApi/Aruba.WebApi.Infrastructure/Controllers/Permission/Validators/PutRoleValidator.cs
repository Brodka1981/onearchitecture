using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.WebApi.Infrastructure.Controllers.Permission.Validators
{
    public class PutRoleValidator : ApiControllerValidatorBase<DTO.Permission.PutRoleInternal>
    {

        public PutRoleValidator(ApiControllerBase controller)
            : base(controller)
        {   }

        public override void Validate(DTO.Permission.PutRoleInternal input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_REQUEST);

            if (input.RoleID < 0)
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_ROLE_ID_NOT_SPECIFIED);

            if (string.IsNullOrWhiteSpace(input.Description))
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_DESCRIPTION_NOT_SPECIFIED);
        }
    }
}