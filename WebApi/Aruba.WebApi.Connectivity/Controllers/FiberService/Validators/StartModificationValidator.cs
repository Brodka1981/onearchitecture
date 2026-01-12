using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class StartModificationValidator : ApiControllerValidatorBase<DTO.StartFiberModificationRequest>
    {
        public StartModificationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.StartFiberModificationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(request.Operator))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
            }

            if (request.ModificationOrderId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_APIREQUESTVALUEFIXED.AddPar(nameof(request.ModificationOrderId), "null"));
            }
        }
    }
}