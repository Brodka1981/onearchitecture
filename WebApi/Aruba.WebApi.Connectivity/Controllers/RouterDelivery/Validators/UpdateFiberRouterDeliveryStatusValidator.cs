using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.RouterDelivery.Validators
{
    public class UpdateFiberRouterDeliveryStatusValidator : ApiControllerValidatorBase<DTO.UpdateFiberRouterDeliveryStatusRequest>
    {
        public UpdateFiberRouterDeliveryStatusValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.UpdateFiberRouterDeliveryStatusRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTSPECIFIED);
            }
        }
    }
}