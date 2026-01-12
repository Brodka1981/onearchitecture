using Aruba.MessageBrokerSystem.Entities;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class PostDeviceAutomaticPaymentsAuthorizationValidator : WorkflowOperationValidatorBase<DTO.DeviceAutomaticPaymentsAuthorizationInternal>
    {
        private static readonly DTO.Enums.DeviceType[] AllowedDeviceTypes =
        {
            DTO.Enums.DeviceType.CreditCard,
            DTO.Enums.DeviceType.Ingenico
        };

        public override void Validate(DTO.DeviceAutomaticPaymentsAuthorizationInternal request)
        {
            if (!AllowedDeviceTypes.Contains(request.DeviceType))
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_POSTDEVICEAUTOMATICPAYMENTSAUTHORIZATION_DEVICETYPENOTALLOWED.AddPar(request.DeviceType));
            }
        }
    }
}