using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.MasterTemplates.Validators
{
    public sealed class PutMasterTemplateValidator : ApiControllerValidatorBase<DTO.PutMasterTemplate>
    {
        public PutMasterTemplateValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutMasterTemplate body)
        {
            if (body.MasterTemplateID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_MASTER_TEMPLATE_ID);

            new PostMasterTemplateValidator(Controller).Validate(body);
        }
    }
}