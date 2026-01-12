using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.EditContract
{
    public class UpdateCommercialContractAttachmentAndNoteValidator : WorkflowOperationValidatorBase<DTO.CommercialContractAttachmentAndNote>
    {
        public override void Validate(DTO.CommercialContractAttachmentAndNote data)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            ReadModel.CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(data.ContractId);

            if (contractInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTEXIST);
            }

            if (data.ContractStamp != contractInfo.ContractStamp)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTCHANGED);
            }

            if (data.SalesOperatorAddressId.HasValue)
            {
                ReadModel.CommContractsOperatorsAddressesInfo salesOperatorAddress = readModelInterface.GetCommercialContractOperatorsAddresses()
                    .SingleOrDefault(address => address.OperatorAddressId == data.SalesOperatorAddressId.Value);

                if (salesOperatorAddress == null || !salesOperatorAddress.IsSeller)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMPOSITION_SELLERADDRESSNOTVALID);
                }
            }

            if (!string.IsNullOrWhiteSpace(data.ContractEmail))
            {
                if (!Utils.ValidationHelper.IsValidEmailAddress(data.ContractEmail))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCNTR_EDITOR_CONTRACTEMAILNOTVALID);

                }
            }
        }
    }
}