using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.NotificationConfigs.Validators
{
    public class PostDeliveryProviderValidator : ApiControllerValidatorBase<DTO.PostDeliveryProvider>
    {
        public PostDeliveryProviderValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostDeliveryProvider body)
        {
            if(body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.Description))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_DELIVERY_PROVIDER_DESC_CANNOT_BE_NULL);

            if (body.Description.Length > 255)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_DELIVERY_PROVIDER_DESC_TOO_LONG);

            if (string.IsNullOrWhiteSpace(body.ProviderConfig))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_DELIVERY_PROVIDER_CONFIG_CANNOT_BE_NULL);

            if (body.ProviderTypeID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_TYPE_ID);

            if (string.IsNullOrWhiteSpace(body.Name) ||
                    body.Name.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_NAME);
        }
    }
}