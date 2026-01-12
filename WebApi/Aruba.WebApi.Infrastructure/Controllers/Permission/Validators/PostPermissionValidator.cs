using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.WebApi.Infrastructure.Controllers.Permission.Validators
{
    public class PostPermissionValidator : ApiControllerValidatorBase<DTO.Permission.PostPermissionInternal>
    {

        public PostPermissionValidator(ApiControllerBase controller)
            : base(controller)
        {   }

        public override void Validate(DTO.Permission.PostPermissionInternal input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(input.Description))
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_DESCRIPTION_NOT_SPECIFIED);
        }
    }
}