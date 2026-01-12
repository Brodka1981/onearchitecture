using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class RequestStaticIpv6DeactivationValidator : ApiControllerValidatorBase<DTO.FiberStaticIpv6DeactivationRequest>
    {
        public RequestStaticIpv6DeactivationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberStaticIpv6DeactivationRequest request)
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