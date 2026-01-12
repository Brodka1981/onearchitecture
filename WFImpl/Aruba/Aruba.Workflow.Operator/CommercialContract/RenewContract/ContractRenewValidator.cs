using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class ContractRenewValidator : WorkflowOperationValidatorBase<DTO.ContractRenewPar>
    {
        public override void Validate(DTO.ContractRenewPar body)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            ReadModel.CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(body.ContractCode);
            if (contractInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTEXIST);
            }

            if (contractInfo.IsDisabled)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTDISABLED);
            }

            if (contractInfo.HasPendingMigration)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTMIGRATIONPENDING);
            }

            ReadModel.CommercialContract contract = readModelInterface.GetCommercialContract(contractInfo.ContractId);

            if (!contract.ActiveCommContractsVersionId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_COMMCONTRACT_IS_NOT_ACTIVE);
            }

            if (!contract.HasLastEvadedConfiguration)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_COMMCONTRACT_IS_NOT_EVADED);
            }

            IEnumerable<ReadModel.CommercialContractMultiOrderInfo> renewMultiOrders = readModelInterface.GetCommercialContractMultiOrders(contractInfo.ContractId).MultiOrders.Where(multiOrder => multiOrder.RequestSavingTypeId.HasValue
                && (multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.Renew || multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.ForcedRenew));

            // prevent generation of renew version if contract has renew order unpaid (and therefore unevaded)
            // if in such case renew version would be generated then it would cause problem with service expiration date progression between versions
            if (renewMultiOrders.Any(multiOrder => !multiOrder.Canceled && !multiOrder.IsFullyEvaded))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTRENEW_RENEWEVASIONPENDING);
            }
        }
    }
}