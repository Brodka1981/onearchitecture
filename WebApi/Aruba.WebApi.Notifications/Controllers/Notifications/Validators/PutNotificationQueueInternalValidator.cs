using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;


namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PutNotificationQueueInternalValidator : ApiControllerValidatorBase<DTO.PutNotificationQueue>
    {
        public PutNotificationQueueInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutNotificationQueue body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.QueueID == 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_QUEUE_ID);


            if (body.NotificationID == 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_ID);
        }

    }
}