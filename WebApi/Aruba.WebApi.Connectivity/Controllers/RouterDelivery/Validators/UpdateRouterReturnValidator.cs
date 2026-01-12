using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.RouterDelivery.Validators
{
    public class UpdateRouterReturnValidator : ApiControllerValidatorBase<DTO.UpdateFiberRouterReturnRequest>
    {
        public UpdateRouterReturnValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.UpdateFiberRouterReturnRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.RouterReturnId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_RETURNNOTSPECIFIED);
            }

            if (request.RouterReturnEventType == DTO.Enums.FiberServiceEventType.RouterReturnReservedPickup)
            {
                if (string.IsNullOrWhiteSpace(request.PickupCode))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_PARAMETERNOTSPECIFIED.AddPar(nameof(request.PickupCode)));
                }

                if (request.PickupCode.Length > 50)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_PARAMETERLENGTHEXCEEDED.AddPar(nameof(request.PickupCode), 50));
                }
            }
        }
    }
}