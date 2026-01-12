using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.WebApi.Notifications.Controllers.Release.Validators
{
    public class DeleteReleaseNotificationValidator : ApiControllerValidatorBase<DTO.DeleteReleaseNotification>
    {
        public DeleteReleaseNotificationValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteReleaseNotification body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.ReleaseNotificationId <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_RELEASE_NOTIFICATION_ID);
        }
    }
}