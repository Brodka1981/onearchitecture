using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.WebApi.Notifications.Controllers.Release.Validators
{
    public class PostReleaseNotificationValidator : ApiControllerValidatorBase<DTO.PostReleaseNotification>
    {
        public PostReleaseNotificationValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostReleaseNotification body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.ReleaseId <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_RELEASE_ID);

            if (string.IsNullOrWhiteSpace(body.NotificationTypeCode) || body.NotificationTypeCode.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_CODE);

            if (string.IsNullOrWhiteSpace(body.ServiceTypeCode) || body.ServiceTypeCode.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_CODE);
        }
    }
}