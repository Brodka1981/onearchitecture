using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.MasterTemplates.Validators
{
    public sealed class DeleteMasterTemplateValidator : ApiControllerValidatorBase<DTO.DeleteMasterTemplate>
    {
        public DeleteMasterTemplateValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteMasterTemplate body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.MasterTemplateID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_MASTER_TEMPLATE_ID);
        }
    }
}