using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity
{
    public class WFSuspendFiberServiceValidator : WorkflowOperationValidatorBase<DTO.SuspendFiberServiceRequest>
    {
        public override void Validate(DTO.SuspendFiberServiceRequest request)
        {
            if (!request.IsAutomaticOperation)
            {
                if (string.IsNullOrWhiteSpace(request.Operator))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
                }

                if (string.IsNullOrWhiteSpace(request.Note))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_NOTENOTSPECIFIED);
                }
            }
        }
    }
}