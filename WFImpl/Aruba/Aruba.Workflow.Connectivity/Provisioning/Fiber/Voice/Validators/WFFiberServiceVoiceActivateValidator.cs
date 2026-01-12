using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFFiberServiceVoiceActivateValidator : WorkflowOperationValidatorBase<DTO.FiberServiceVoiceActivateRequest>
    {
        public override void Validate(DTO.FiberServiceVoiceActivateRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(request.OperatorName))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);

            if (!service.VoiceAdditionalServiceId.HasValue)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NOTPRESENT.AddPar(request.ServiceId));

            var voice = deliveryReadModelInterface.GetFiberServiceVoice(request.ServiceId);
            if (voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ToBeActivated
                && voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Activating
                && voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.WaitingForDocuments)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_STATUS_MISMATCH.AddPar(ReadModel.Enums.ServiceStatuses.ToBeActivated.ToString(), voice.VoiceServiceStatus.ToString()));
        }
    }
}
