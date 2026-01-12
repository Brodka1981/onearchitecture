using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.MigrateContract
{
    public class CancelContractMigrationValidator : WorkflowOperationValidatorBase<DTO.CancelCommercialContractMigrationRequest>
    {
        public override void Validate(DTO.CancelCommercialContractMigrationRequest request)
        {
            var commReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            ReadModel.CommercialContractBasicInfo contractInfo = commReadModelInterface.GetCommercialContractBasicInfo(request.ContractId);
            if (contractInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTEXIST);
            }

            if (!contractInfo.HasPendingMigration)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NOPENDINGMIGRATION);
            }

            ReadModel.CommercialContract contractData = commReadModelInterface.GetCommercialContract(request.ContractId);

            if (contractData.MigratedCloudComputingId.HasValue)
            {
                ReadModel.CommercialContractCloudComputing newCustomerCloudComputing = commReadModelInterface.GetCommercialContractActiveCloudComputing(contractData.MigratedLoginId.Value);

                if (newCustomerCloudComputing != null && newCustomerCloudComputing.IDCloudComputing == contractData.MigratedCloudComputingId.Value)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDACCOUNTMIGRATED);
                }

                if (!request.CancelCloudAccountMigration)
                {
                    ReadModel.CommercialContractMigrationConditions migrationConditions = commReadModelInterface.GetCommercialContractMigrationConditions(request.ContractId);

                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDACCOUNTPENDING.AddPar(string.Join(", ", migrationConditions.ContractsToMigrate)));
                }
            }
        }
    }
}