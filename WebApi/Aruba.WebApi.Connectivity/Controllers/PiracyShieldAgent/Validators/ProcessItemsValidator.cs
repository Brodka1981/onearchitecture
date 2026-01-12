using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.PiracyShieldAgent.Validators
{
    public class ProcessItemsValidator : ApiControllerValidatorBase<DTO.PiracyShieldAgentProcessItemsRequest>
    {
        public ProcessItemsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PiracyShieldAgentProcessItemsRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (string.IsNullOrEmpty(request.Values))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PIRACYSHIELDAGENT_VALUESNOTSPECIFIED);
            }
        }
    }
}