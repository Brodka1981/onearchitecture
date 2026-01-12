using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.AutoRenew.Validators
{
    public class DisableFiberAutoPayValidator : ApiControllerValidatorBase<DTO.DisableFiberAutoPayRequest>
    {
        public DisableFiberAutoPayValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.DisableFiberAutoPayRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(request.Operator))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_OPERATORNOTSPECIFIED);
            }
        }
    }
}
