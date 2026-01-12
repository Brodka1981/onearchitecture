using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.OperatorAddress
{
    public class DeleteOperatorAddressValidator : WorkflowOperationValidatorBase<DTO.DeleteOperatorAddressRequest>
    {
        public override void Validate(DTO.DeleteOperatorAddressRequest request)
        {
            if (request.OperatorAddressId < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_ADDRESSNOTSPECIFIED);
            }

            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            ReadModel.CommContractsOperatorsAddressesInfo existingAddress = readModelInterface.GetCommercialContractOperatorsAddresses()
                .SingleOrDefault(address => address.OperatorAddressId == request.OperatorAddressId);

            if (existingAddress == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_ADDRESSNOTEXISTS);
            }

            if (existingAddress.IsSeller)
            {
                ReadModel.CommercialContractInfoResult sellerContracts = readModelInterface.GetCommercialContracts(salesOperatorAddressId: existingAddress.OperatorAddressId);

                if (sellerContracts.CommercialContracts.Any())
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_USEDSELLERDELETION);
                }
            }
        }
    }
}