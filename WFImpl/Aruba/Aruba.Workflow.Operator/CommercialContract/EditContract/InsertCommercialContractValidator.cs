using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.EditContract
{
    public class InsertCommercialContractValidator : WorkflowOperationValidatorBase<DTO.CommercialContract>
    {
        public override void Validate(DTO.CommercialContract data)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var modelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            if (!modelInterface.IsCommercialContractCodeUnique(data.ContractCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_CONTRACT_CODE_IS_NOT_UNIQUE);
            }

            if (!modelInterface.IsCustomerValid(data.LoginId))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_CUSTOMER_DOES_NOT_HAVE_REQUIRED_DATA);
            }

            if (data.ContractServices.Any(service => service.ServiceType == DTO.CommercialContractServiceType.Cloud))
            {
                var customer = technoCustReadModelInterface.GetCustomers(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, data.LoginId, true).Customers.SingleOrDefault();
                if (customer != null && !string.IsNullOrWhiteSpace(customer.CloudUserName) && customer.IsCloudRetailer)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_CUSTOMER_IS_RETAILER);
                }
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
        }
    }
}