using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class DeleteNotificationTemplateInternalValidator : ApiControllerValidatorBase<DTO.DeleteNotificationTemplateInternal>
    {
        public DeleteNotificationTemplateInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteNotificationTemplateInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            Validate(
                body.NotificationID,
                body.ChannelID,
                body.LanguageID,
                body.Note);
        }

        public void Validate(int notificationID, int channelID, int languageID, string note)
        {
            if (notificationID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_ID);

            if (channelID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_CHANNEL_ID);

            if (languageID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_LANGUAGE_ID);

            if (string.IsNullOrWhiteSpace(note))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_EMPTY_NOTE);

            if (note.Length > 250)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_NOTE_TOO_LONG);
        }
    }
}