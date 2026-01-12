using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class MigrateContractValidator : WorkflowOperationValidatorBase<DTO.MigrateCommercialContractRequest>
    {
        public override void Validate(DTO.MigrateCommercialContractRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ContractCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTSPECIFIED);
            }

            var commReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var custReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            ReadModel.CommercialContractBasicInfo contractInfo = commReadModelInterface.GetCommercialContractBasicInfo(request.ContractCode);
            if (contractInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTEXIST);
            }

            if (contractInfo.IsDisabled)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTDISABLED);
            }

            if (!contractInfo.HasPendingMigration)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NOPENDINGMIGRATION);
            }

            ReadModel.CommercialContract contractData = commReadModelInterface.GetCommercialContract(contractInfo.ContractId);
            int newLoginId = contractData.MigratedLoginId.Value;

            try
            {
                custReadModelInterface.GetLoginByLoginId(newLoginId);
            }
            catch
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_LOGINNOTEXIST);
            }

            ReadModel.CommercialContractMigrationConditions migrationConditions = commReadModelInterface.GetCommercialContractMigrationConditions(contractInfo.ContractId, false);

            if (migrationConditions.ContractsToEvade.Contains(contractInfo.ContractCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NOTFULLYEVADED.AddPar(contractInfo.ContractCode));
            }

            /*if (migrationConditions.ContractsToExpire.Contains(contractInfo.ContractCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_EXPIRATIONPENDING.AddPar(contractInfo.ContractCode));
            }*/

            if (!commReadModelInterface.IsCommercialContractCodeUnique(contractData.MigratedContractCode, contractData.ContractId))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTCODENOTUNIQUE.AddPar(contractData.MigratedContractCode));
            }

            if (contractData.MigratedCloudComputingId.HasValue)
            {
                int cloudComputingToMigrate = contractData.MigratedCloudComputingId.Value;
                ReadModel.CommercialContractCloudComputing newCustomerCloudComputing = commReadModelInterface.GetCommercialContractActiveCloudComputing(newLoginId);

                bool isCloudAccountMigrated = newCustomerCloudComputing != null && newCustomerCloudComputing.IDCloudComputing == cloudComputingToMigrate;

                if (!isCloudAccountMigrated)
                {
                    ReadModel.CommercialContractCloudComputing oldCustomerCloudComputing = commReadModelInterface.GetCommercialContractActiveCloudComputing(contractData.LoginId);

                    if (oldCustomerCloudComputing == null || oldCustomerCloudComputing.IDCloudComputing != cloudComputingToMigrate)
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_OLDCLOUDACCOUNTINACTIVE);
                    }

                    if (commReadModelInterface.GetCommercialContractCloudComputing(newLoginId).Any())
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NEWCLOUDACCOUNTACTIVE);
                    }

                    ReadModel.CommercialContractMigrationConditions aruMigrationConditions = commReadModelInterface.GetCommercialContractMigrationConditions(contractInfo.ContractId);

                    if (aruMigrationConditions.ContractsToEvade.Any())
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NOTFULLYEVADED.AddPar(string.Join(", ", aruMigrationConditions.ContractsToEvade)));
                    }

                    /*if (aruMigrationConditions.ContractsToExpire.Any())
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_EXPIRATIONPENDING.AddPar(string.Join(", ", aruMigrationConditions.ContractsToExpire)));
                    }*/

                    if (aruMigrationConditions.ContractsToDeprovision.Any())
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NOTDEPROVSIONED.AddPar(string.Join(", ", aruMigrationConditions.ContractsToDeprovision)));
                    }
                }
            }
        }
    }
}