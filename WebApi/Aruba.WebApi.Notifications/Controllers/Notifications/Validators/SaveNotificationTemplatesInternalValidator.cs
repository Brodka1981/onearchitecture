using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class SaveNotificationTemplatesInternalValidator 
        : ApiControllerValidatorBase<List<DTO.SaveNotificationTemplateItemInternal>>
    {
        public SaveNotificationTemplatesInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(List<DTO.SaveNotificationTemplateItemInternal> items)
        {
            if (items == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            var insertValidator = new PostNotificationTemplateInternalValidator(Controller);
            var deleteValidator = new DeleteNotificationTemplateInternalValidator(Controller);
            foreach (var item in items)
            {
                if (item.ToDelete)
                {
                    deleteValidator.Validate(
                        item.NotificationID,
                        item.ChannelID,
                        item.LanguageID,
                        item.Note);
                }
                else
                {
                    insertValidator.Validate(item);
                }
            }
        }
    }
}