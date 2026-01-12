using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PostNotificationTemplateDraftInternalValidator : ApiControllerValidatorBase<DTO.PostNotificationTemplateDraftInternal>
    {
        public PostNotificationTemplateDraftInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostNotificationTemplateDraftInternal body)
        {
            new PostNotificationTemplateInternalValidator(Controller)
                .Validate(body, 
                noteMandatory: false, 
                validateTemplateContent: false);

            if (body.StatusID != (int)DraftStatus.Editing && body.StatusID != (int)DraftStatus.ToApprove)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_INPUT_NOT_ALLOWED);
        }
    }
}