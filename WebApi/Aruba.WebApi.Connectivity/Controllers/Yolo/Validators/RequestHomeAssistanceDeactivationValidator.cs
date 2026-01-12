using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberYolo.Validators
{
    public class RequestHomeAssistanceDeactivationValidator : ApiControllerValidatorBase<DTO.FiberYoloHomeAssistanceDeactivationRequest>
    {
        public RequestHomeAssistanceDeactivationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberYoloHomeAssistanceDeactivationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.FiberServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            ReadModel.FiberServiceOwnership serviceOwnership = deliveryReadModelInterface.GetFiberServiceOwnership(request.FiberServiceId);
            if (serviceOwnership == null || Controller.IsCustomer && Controller.UserContext.UserName != serviceOwnership.Login)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
            }
        }
    }
}