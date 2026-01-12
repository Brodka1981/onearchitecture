using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.ServiceTypes.Validators
{
    public class DeleteServiceTypeValidator : ApiControllerValidatorBase<DTO.DeleteServiceTypeInternal>
    {
        public DeleteServiceTypeValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteServiceTypeInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.ServiceTypeID < 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_ID);

            if (body.ServiceTypeID == 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_CANNOT_DELETE_COMMON_SERVICE_TYPE);
        }
    }
}