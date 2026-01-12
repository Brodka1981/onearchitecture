using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.PacPal.Validators
{
    public class CreateServiceValidator : ApiControllerValidatorBase<DTO.CreateFiberPacPalServiceRequest>
    {
        public CreateServiceValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.CreateFiberPacPalServiceRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }
        }
    }
}
