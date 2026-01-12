using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.RevertedSdd.Validators
{
    public class UpdateRevertedSddStatusValidator : ApiControllerValidatorBase<DTO.UpdateFiberRevertedSddStatusRequest>
    {
        public UpdateRevertedSddStatusValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.UpdateFiberRevertedSddStatusRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.OrderId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_REVERTEDSDD_STATUSUPDATE_ORDERNOTSPECIFIED);
            }
        }
    }
}