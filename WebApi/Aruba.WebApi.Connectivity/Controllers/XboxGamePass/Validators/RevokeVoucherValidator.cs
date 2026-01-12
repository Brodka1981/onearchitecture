using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.XboxGamePass.Validators
{
    public class RevokeVoucherValidator : ApiControllerValidatorBase<DTO.RevokeFiberXboxGamePassVoucherRequest>
    {
        public RevokeVoucherValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.RevokeFiberXboxGamePassVoucherRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.VoucherId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_XBOXGAMEPASS_VOUCHERNOTSPECIFIED);
            }
        }
    }
}