using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceExportMetricsValidator : ApiControllerValidatorBase<DTO.FiberServiceGetMetricsParameters>
    {
        public FiberServiceExportMetricsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceGetMetricsParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_METRICS_NULL_REQUEST);
            }

            if (request.ProviderId < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_METRICS_NEGATIVE_VALUE);
            }

            if (request.ProviderActivationCompleteEndDate < request.ProviderActivationCompleteStartDate)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_METRICS_ENDDATE_LESS_STARTDATE);
            }
        }
    }
}