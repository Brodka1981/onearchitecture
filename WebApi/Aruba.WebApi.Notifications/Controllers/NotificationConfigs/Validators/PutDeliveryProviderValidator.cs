using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Notifications.Controllers.NotificationConfigs.Validators
{
    public class PutDeliveryProviderValidator : ApiControllerValidatorBase<DTO.PutDeliveryProvider>
    {
        public PutDeliveryProviderValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutDeliveryProvider body)
        {
            new PostDeliveryProviderValidator(Controller).Validate(body);

            if (body.ProviderID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_ID);
        }
    }
}