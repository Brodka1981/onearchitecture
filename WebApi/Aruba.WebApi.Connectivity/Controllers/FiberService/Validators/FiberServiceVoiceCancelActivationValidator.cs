using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceVoiceCancelActivationValidator : ApiControllerValidatorBase<DTO.FiberServiceVoiceCancelActivationRequest>
    {
        public FiberServiceVoiceCancelActivationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceVoiceCancelActivationRequest request)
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

            // if (voice.VoiceServiceActivationType != ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
            // {
            //     throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NOTMIGRATION);
            // }

            if (voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ProvisioningReady
                && voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.UserCreation
                && voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.WaitingForDocuments
                && voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ToBeActivated
                && voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Activating
                && voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ActivatingError)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_CANCEL_ACTIVATION_NOT_POSSIBLE);
            }
        }
    }
}
