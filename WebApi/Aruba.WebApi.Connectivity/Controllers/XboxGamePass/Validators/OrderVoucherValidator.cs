using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.XboxGamePass.Validators
{
    public class OrderVoucherValidator : ApiControllerValidatorBase<DTO.OrderFiberXboxGamePassVoucherRequest>
    {
        public OrderVoucherValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.OrderFiberXboxGamePassVoucherRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            ReadModel.FiberServiceOwnership serviceOwnership = deliveryReadModelInterface.GetFiberServiceOwnership(request.ServiceId);
            if (serviceOwnership == null || Controller.UserContext.UserName != serviceOwnership.Login)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
            }
        }
    }
}