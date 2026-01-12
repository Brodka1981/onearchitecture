using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.UserDevices.Validators
{
    public sealed class UnsubscribeFromTopicValidator : ApiControllerValidatorBase<DTO.UnsubscribeFromTopic>
    {
        public UnsubscribeFromTopicValidator(ApiControllerBase controller) : 
            base(controller)
        { }

        public override void Validate(DTO.UnsubscribeFromTopic body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.DeviceID))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_DEVICE_ID);

            if (body.DeviceID.Length > 255)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_DEVICE_ID_TOO_LONG.AddPar(body.DeviceID.Length.ToString()));

            if (string.IsNullOrWhiteSpace(body.ServiceTypeCode) ||
                    body.ServiceTypeCode.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_CODE);

            if (string.IsNullOrWhiteSpace(body.TopicName))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_TOPIC_NAME);
        }
    }
}