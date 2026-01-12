using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceVoiceNPCancelActivationValidator : ApiControllerValidatorBase<DTO.FiberServiceVoiceNPCancelActivationRequest>
    {
        public FiberServiceVoiceNPCancelActivationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceVoiceNPCancelActivationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            if (Controller.UserContext.SubjectType == SubjectType.Customer)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_ISUSERNOTAUTHORIZED);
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

            if (voice.VoiceServiceActivationType != ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NO_NUMBER_PORTABILITY_CANCELL_ACTIVATION_NOT_POSSIBLE);
            }

            if (voice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.Active || voice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivated ||
                voice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeDeactivated || voice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.ActivationCanceled)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_CANCELL_ACTIVATION_NOT_POSSIBLE);
            }

            var voiceAdditionalService = deliveryReadModelInterface.GetFiberServiceAdditionalServices(request.ServiceId)
                .First(v => v.AdditionalServiceId == voice.VoiceAdditionalServiceId);

            if (!voiceAdditionalService.PendingWorkOrderId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_CANCEL_ACTIVATION_RETRY_LATER);
            }
        }
    }
}
