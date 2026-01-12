using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PutNotificationTypeValidator : ApiControllerValidatorBase<DTO.PutNotificationType>
    {
        public PutNotificationTypeValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutNotificationType body)
        {
            new PostNotificationTypeValidator(Controller).Validate(body);

            if(body.NotificationTypeID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_ID);
        }
    }
}