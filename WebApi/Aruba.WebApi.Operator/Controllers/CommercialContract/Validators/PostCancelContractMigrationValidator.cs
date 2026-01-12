using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract.Validators
{
    public class PostCancelContractMigrationValidator : ApiControllerValidatorBase<DTO.CancelCommercialContractMigrationRequest>
    {
        public PostCancelContractMigrationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.CancelCommercialContractMigrationRequest request)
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