using Aruba.Business.Infrastructure.Model.DTO.Notification;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Infrastructure.Model.MessageCodes;

namespace Aruba.WebApi.Infrastructure.Controllers.Notification.Validators
{
    public class PutTemplateValidator : ApiControllerValidatorBase<PutTemplateInternal>
    {
        public PutTemplateValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(PutTemplateInternal input)
        {
            if (input == null)
                throw new WorkflowOperationException(MC.MessageCodesNotification.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(input.TemplateTitle) || input.TemplateTitle.Length > 1000)
                throw new WorkflowOperationException(MC.MessageCodesNotification.VLD_NOTIFICATION_INVALID_TEMPLATE_TITLE);
            
            if (string.IsNullOrWhiteSpace(input.TemplateContent))
                throw new WorkflowOperationException(MC.MessageCodesNotification.VLD_NOTIFICATION_INVALID_TEMPLATE_CONTENT);
        }
    }
}