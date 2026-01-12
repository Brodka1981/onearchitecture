using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class RequestStaticIpv6ActivationValidator : ApiControllerValidatorBase<DTO.FiberStaticIpv6ActivationRequest>
    {
        public RequestStaticIpv6ActivationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberStaticIpv6ActivationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }
        }
    }
}