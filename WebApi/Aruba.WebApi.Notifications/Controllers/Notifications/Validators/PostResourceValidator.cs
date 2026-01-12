using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PostResourceValidator : ApiControllerValidatorBase<DTO.PostResource>
    {
        public PostResourceValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostResource body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            ResourceValidator.ValidateResourceName(body.ResourceName);

            if (string.IsNullOrWhiteSpace(body.ResourceUrl) || body.ResourceUrl.Length > 1000)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_RESOURCE_URL);
        }
    }
}