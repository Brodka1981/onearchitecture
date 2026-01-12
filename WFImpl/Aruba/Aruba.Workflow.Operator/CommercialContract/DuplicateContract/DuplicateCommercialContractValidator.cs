using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator.CommercialContract.DuplicateContract
{
    public class DuplicateCommercialContractValidator : WorkflowOperationValidatorBase<DTO.DuplicateContractRequest>
    {
        public override void Validate(DTO.DuplicateContractRequest request)
        {
            var modelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            if (!modelInterface.IsCommercialContractCodeUnique(request.NewContractCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_CONTRACT_CODE_IS_NOT_UNIQUE);
            }
        }
    }
}