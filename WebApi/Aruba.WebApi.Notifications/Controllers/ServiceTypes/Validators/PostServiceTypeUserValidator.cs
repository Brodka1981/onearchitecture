using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.ServiceTypes.Validators
{
    public class PostServiceTypeUserValidator : ApiControllerValidatorBase<DTO.PostServiceTypeUser>
    {
        public PostServiceTypeUserValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostServiceTypeUser body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.ServiceTypeID < 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_ID);

            if (string.IsNullOrWhiteSpace(body.Username) || body.Username.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_USERNAME);
        }
    }
}