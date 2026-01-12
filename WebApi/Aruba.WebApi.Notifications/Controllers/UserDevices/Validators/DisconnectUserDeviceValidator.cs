using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.UserDevices.Validators
{
    public sealed class DisconnectUserDeviceValidator : ApiControllerValidatorBase<DTO.DisconnectDevice>
    {
        public DisconnectUserDeviceValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public void Validate(DTO.DisconnectUserDevice body)
        {
            ValidateInternal(body, isDeviceIdRequired: false);

            if (body.User != null &&
                    body.User.Length > 100)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_USER);
        }

        public override void Validate(DTO.DisconnectDevice body)
        {
            ValidateInternal(body, isDeviceIdRequired: true);
        }

        private void ValidateInternal(DTO.DisconnectDevice body, bool isDeviceIdRequired)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.ServiceTypeCode) || body.ServiceTypeCode.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_CODE);

            if (isDeviceIdRequired &&
                    string.IsNullOrWhiteSpace(body.DeviceID))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_DEVICE_ID);

            if (body.DeviceID != null &&
                    body.DeviceID.Length > 255)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_DEVICE_ID_TOO_LONG.AddPar(body.DeviceID.Length.ToString()));
        }
    }
}