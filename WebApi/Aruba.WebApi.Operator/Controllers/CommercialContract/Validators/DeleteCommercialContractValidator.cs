using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract.Validators
{
    public class DeleteCommercialContractValidator : ApiControllerValidatorBase<DTO.DeleteContractRequest>
    {
        public DeleteCommercialContractValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.DeleteContractRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }

            if (request.ContractId < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTSPECIFIED);
            }
        }
    }
}