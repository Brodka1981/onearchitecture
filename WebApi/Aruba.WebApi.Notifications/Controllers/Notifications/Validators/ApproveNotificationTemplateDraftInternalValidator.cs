using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class ApproveNotificationTemplateDraftInternalValidator : ApiControllerValidatorBase<DTO.ApproveNotificationTemplateDraftInternal>
    {
        public ApproveNotificationTemplateDraftInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.ApproveNotificationTemplateDraftInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.NotificationTemplateDraftId <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE_DRAFT);

            if (string.IsNullOrWhiteSpace(body.Note))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_EMPTY_NOTE);
        }
    }
}