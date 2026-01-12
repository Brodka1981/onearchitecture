using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class ProgramStopGoValidator : ApiControllerValidatorBase<DTO.FiberServiceStopGoRequest>
    {
        public ProgramStopGoValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceStopGoRequest request)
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

            Business.ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null || Controller.IsCustomer && Controller.UserContext.UserName != service.Login)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }
        }
    }
}
