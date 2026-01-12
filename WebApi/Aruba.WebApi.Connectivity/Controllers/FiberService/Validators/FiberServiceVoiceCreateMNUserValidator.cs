using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceVoiceCreateMNUserValidator : ApiControllerValidatorBase<DTO.FiberServiceVoiceCreateMNUserRequest>
    {
        public FiberServiceVoiceCreateMNUserValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceVoiceCreateMNUserRequest request)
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

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (!service.VoiceAdditionalServiceId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NOTPRESENT.AddPar(request.ServiceId));
            }

            var voice = deliveryReadModelInterface.GetFiberServiceVoice(request.ServiceId);
            if (voice == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_VOICENOTFOUND);
            }

            if (voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.UserCreation)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_STATUS_MISMATCH.AddPar(ReadModel.Enums.ServiceStatuses.UserCreation.ToString(), voice.VoiceServiceStatus.ToString()));
            }
        }
    }
}
