using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.OperatorAddress
{
    public class UpdateOperatorAddressValidator : WorkflowOperationValidatorBase<DTO.CommercialContractOperatorAddressInfo>
    {
        public override void Validate(DTO.CommercialContractOperatorAddressInfo data)
        {
            if (!data.OperatorAddressId.HasValue || data.OperatorAddressId < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_ADDRESSNOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(data.Email))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_EMAILNOTSPECIFIED);
            }

            if (!Utils.ValidationHelper.IsValidEmailAddress(data.Email))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_EMAILNOTVALID);
            }

            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            List<ReadModel.CommContractsOperatorsAddressesInfo> existingAddresses = readModelInterface.GetCommercialContractOperatorsAddresses();

            ReadModel.CommContractsOperatorsAddressesInfo existingAddress = existingAddresses.SingleOrDefault(address => address.OperatorAddressId == data.OperatorAddressId);

            if (existingAddress == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_ADDRESSNOTEXISTS);
            }

            string oldEmail = CommercialContractHelpers.NormalizeEmail(existingAddress.Email);
            string newEmail = CommercialContractHelpers.NormalizeEmail(data.Email);

            if (newEmail != oldEmail && existingAddresses.Any(address => CommercialContractHelpers.NormalizeEmail(address.Email) == newEmail))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_ADDRESSEXISTS);
            }

            if (existingAddress.IsSeller && !data.IsSeller)
            {
                ReadModel.CommercialContractInfoResult sellerContracts = readModelInterface.GetCommercialContracts(salesOperatorAddressId: existingAddress.OperatorAddressId);

                if (sellerContracts.CommercialContracts.Any())
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_USEDSELLERREVOKE);
                }
            }
        }
    }
}