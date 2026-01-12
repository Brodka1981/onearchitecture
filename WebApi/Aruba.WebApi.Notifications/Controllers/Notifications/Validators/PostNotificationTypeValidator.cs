using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PostNotificationTypeValidator : ApiControllerValidatorBase<DTO.PostNotificationType>
    {
        public PostNotificationTypeValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostNotificationType body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.NotificationTypeCode) || body.NotificationTypeCode.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_CODE);

            if (body.Description != null && body.Description.Length > 255)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TYPE_DESCRIPTION_TOO_LONG);
        }
    }
}