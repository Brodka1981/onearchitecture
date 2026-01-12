using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.EditContract
{
    public class UpdateCommercialContractInvoicingNoteValidator : WorkflowOperationValidatorBase<DTO.UpdateCommercialContractInvoicingNoteRequest>
    {
        public override void Validate(DTO.UpdateCommercialContractInvoicingNoteRequest request)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            ReadModel.CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(request.ContractId);

            if (contractInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTEXIST);
            }

            if (request.ContractStamp != contractInfo.ContractStamp)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTCHANGED);
            }
        }
    }
}