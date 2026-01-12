using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.OperatorAddress
{
    public class InsertOperatorAddressValidator : WorkflowOperationValidatorBase<DTO.CommercialContractOperatorAddressInfo>
    {
        public override void Validate(DTO.CommercialContractOperatorAddressInfo data)
        {
            if (string.IsNullOrWhiteSpace(data.Email))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_EMAILNOTSPECIFIED);
            }

            if (!Utils.ValidationHelper.IsValidEmailAddress(data.Email))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_EMAILNOTVALID);
            }

            string newEmail = CommercialContractHelpers.NormalizeEmail(data.Email);

            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            List<ReadModel.CommContractsOperatorsAddressesInfo> existingAddresses = readModelInterface.GetCommercialContractOperatorsAddresses(newEmail);

            if (existingAddresses.Any(address => CommercialContractHelpers.NormalizeEmail(address.Email) == newEmail))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_ADDRESSEXISTS);
            }
        }
    }
}