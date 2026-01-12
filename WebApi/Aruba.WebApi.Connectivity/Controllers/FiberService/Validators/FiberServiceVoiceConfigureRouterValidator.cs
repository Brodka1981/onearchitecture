using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceVoiceConfigureRouterValidator : ApiControllerValidatorBase<DTO.FiberServiceVoiceConfigureRouterRequest>
    {
        public FiberServiceVoiceConfigureRouterValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceVoiceConfigureRouterRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceID < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.ServiceID);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (service.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NOTACTIVE.AddPar("Fonia"));
            }

            var voiceServiceSummary = deliveryReadModelInterface.GetFiberServiceVoiceSummary(request.ServiceID);
            var voiceService = voiceServiceSummary.VoiceService;

            if (voiceService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_VOICENOTFOUND);
            }

            if (string.IsNullOrEmpty(voiceService.ClientId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_CLIENTIDNOTFOUND);
            }

            // var workOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(request.ServiceID, DTO.Enums.FiberServiceWorkOrderType.VoiceActivation);
            // if (workOrder == null)
            // {
            //     throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_VOICE_WORKORDERNOTEXIST.AddPar(request.ServiceID));
            // }

            if (Controller.UserContext.SubjectType == SubjectType.Customer)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_ISUSERNOTAUTHORIZED);
            }
        }
    }
}