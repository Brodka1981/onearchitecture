using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceVoiceAddModulesValidator : ApiControllerValidatorBase<DTO.FiberServiceVoiceAddModulesRequest>
    {
        public FiberServiceVoiceAddModulesValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceVoiceAddModulesRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            var service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null || (Controller.IsCustomer && Controller.UserContext.UserName != service.Login))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            var voice = deliveryReadModelInterface.GetFiberServiceVoice(request.ServiceId);
            if (voice == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_VOICENOTFOUND);
            }

            if (voice.VoiceServiceActivationType != ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NOTMIGRATION);
            }

            if (!voice.ServiceCustomerDocumentId.HasValue && !request.DocumentId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_ADDMODULES_DOCUMENTIDNOTSPECIFIED);
            }
        }
    }
}
