using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PutNotificationTemplateDraftInternalValidator : ApiControllerValidatorBase<DTO.PutNotificationTemplateDraftInternal>
    {
        public PutNotificationTemplateDraftInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutNotificationTemplateDraftInternal body)
        {
            new PostNotificationTemplateDraftInternalValidator(Controller).Validate(body);

            if (body.NotificationTemplateDraftID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_TEMPLATE_DRAFT_ID);
        }
    }
}