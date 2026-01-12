using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFFiberServiceVoiceActivationValidator : WorkflowOperationValidatorBase<DTO.FiberServiceVoiceActivationRequest>
    {
        public override void Validate(DTO.FiberServiceVoiceActivationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null || UserContext.UserName != service.Login)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (service.VoiceAdditionalServiceId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_EXIST);
            }

            if (request.ActivationType == DTO.Enums.FiberServiceVoiceActivationType.Undefined)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_INVALID_ACTIVATION_TYPE);
            }

            if (request.ActivationType == DTO.Enums.FiberServiceVoiceActivationType.Migration && string.IsNullOrEmpty(request.PhoneNumber))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_INVALID_ACTIVATION_TYPE_REQUEST);
            }

            if (!request.ContractAccepted)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_ACTIVATION_CONTRACT_NOT_ACCEPTED);
            }
        }
    }
}
