using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.NotificationConfigs.Validators
{
    public class DeleteDeliveryProviderInternalValidator : ApiControllerValidatorBase<DTO.DeleteDeliveryProviderInternal>
    {
        public DeleteDeliveryProviderInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteDeliveryProviderInternal body)
        {
            if(body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.ProviderID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_ID);
        }
    }
}