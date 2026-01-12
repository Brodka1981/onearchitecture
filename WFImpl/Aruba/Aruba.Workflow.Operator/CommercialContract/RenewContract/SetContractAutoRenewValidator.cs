using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class SetContractAutoRenewValidator : WorkflowOperationValidatorBase<DTO.CommercialContractAutomaticRenewal>
    {
        public override void Validate(DTO.CommercialContractAutomaticRenewal request)
        {
            if (!request.ContractId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTSPECIFIED);
            }

            var modelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            ReadModel.CommercialContractBasicInfo contractInfo = modelInterface.GetCommercialContractBasicInfo(request.ContractId.Value);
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
        }
    }
}