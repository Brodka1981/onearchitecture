using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PutNotificationInternalValidator : ApiControllerValidatorBase<DTO.PutNotificationInternal>
    {
        public PutNotificationInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutNotificationInternal body)
        {
            new PostNotificationInternalValidator(Controller).Validate(body);

            if(body.NotificationID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_ID);
        }
    }
}