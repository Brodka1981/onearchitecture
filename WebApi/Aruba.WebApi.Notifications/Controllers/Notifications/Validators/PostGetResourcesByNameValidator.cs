using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Collections.Generic;
using System.Linq;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using DTO = Aruba.Business.Notifications.Model.DTO;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PostGetResourcesByNameValidator : ApiControllerValidatorBase<DTO.PostGetResourcesByName>
    {
        public PostGetResourcesByNameValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostGetResourcesByName body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.ResourcesNames == null || !body.ResourcesNames.Any())
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_RESOURCE_NAMES_CANNOT_BE_NULL);

            body.ResourcesNames.ForEach(ResourceValidator.ValidateResourceName);
        }
    }
}