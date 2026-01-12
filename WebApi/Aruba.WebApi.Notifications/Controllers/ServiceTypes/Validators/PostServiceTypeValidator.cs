using Aruba.Business.Notifications.Model.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.ServiceTypes.Validators
{
    public class PostServiceTypeValidator : ApiControllerValidatorBase<DTO.PostServiceType>
    {
        public PostServiceTypeValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostServiceType body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.ServiceTypeCode) || body.ServiceTypeCode.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_CODE);

            if (body.ServiceTypeCode.ToUpperInvariant() == ServiceTypeCodes.COMMON.ToUpperInvariant())
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_CANNOT_USE_COMMON_SERVICE_TYPE);

            if (body.Description != null && body.Description.Length > 255)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SERVICE_TYPE_DESCRIPTION_TOO_LONG);

            if(body.DeliveryProviders.Any(devProv => devProv.ProviderID <= 0))
            {
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SERVICE_TYPE_SOME_BAD_DELIVERY_PROVIDER_IDS);
            }

            if(body.DeliveryProviders.Any(devProv => string.IsNullOrWhiteSpace(devProv.Sender) && devProv.Sender.Length > 255))
            {
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SERVICE_TYPE_SOME_BAD_SENDERS);
            }
            if (body.DeliveryProviders.Any(devProv => devProv.ServiceTypeProviderSenders.Any(a => a.LanguageID <= 0)))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SERVICE_TYPE_SENDER_SOME_BAD_LANGUAGE_IDS);

            if (body.DeliveryProviders.Any(devProv => devProv.ServiceTypeProviderSenders.Any(a => !string.IsNullOrEmpty(a.Sender) && a.Sender.Length > 255)))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SERVICE_TYPE_SENDER_SOME_BAD_SENDERS);
        }
    }
}