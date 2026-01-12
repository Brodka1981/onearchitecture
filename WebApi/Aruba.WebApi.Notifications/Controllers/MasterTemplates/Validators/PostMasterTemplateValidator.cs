using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.MasterTemplates.Validators
{
    public sealed class PostMasterTemplateValidator : ApiControllerValidatorBase<DTO.PostMasterTemplate>
    {
        public PostMasterTemplateValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostMasterTemplate body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.MasterTemplateName) || body.MasterTemplateName.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_NAME);

            if (string.IsNullOrWhiteSpace(body.Description) || body.Description.Length > 255)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_DESCRIPTION);

            if (!body.IsValidContent())
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_TEMPLATE_CONTENT);

            if (ParametersParser.TextContainsParameters(body.TemplateContent))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_TEMPLATE_CONTENT);
        }
    }
}