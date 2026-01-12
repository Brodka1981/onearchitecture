using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.ServiceTypes.Validators
{
    public class DeleteServiceTypeUserValidator : ApiControllerValidatorBase<DTO.DeleteServiceTypeUserInternal>
    {
        public DeleteServiceTypeUserValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteServiceTypeUserInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.ServiceTypeUserID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_USER_ID);
        }
    }
}