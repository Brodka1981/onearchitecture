using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceVoiceActivationValidator : ApiControllerValidatorBase<DTO.FiberServiceVoiceStartActivationRequest>
    {
        public FiberServiceVoiceActivationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceVoiceStartActivationRequest request)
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
            if (service == null || Controller.IsCustomer && Controller.UserContext.UserName != service.Login)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_ACTIVATION_FIBERNOTACTIVE.AddPar("Fonia"));
            }

            if (service.VoiceAdditionalServiceId.HasValue && service.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Deactivated)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_EXIST);
            }

            if (request.ActivationType == DTO.Enums.FiberServiceVoiceActivationType.Undefined)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_INVALID_ACTIVATION_TYPE);
            }

            if (request.ActivationType == DTO.Enums.FiberServiceVoiceActivationType.Migration && (string.IsNullOrEmpty(request.PhoneNumber) || string.IsNullOrEmpty(request.MigrationCode)))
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
