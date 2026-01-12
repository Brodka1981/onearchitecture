using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.SysIntConnector
{
    public class InsertContractMigrationSAPValidator : WorkflowOperationValidatorBase<DTO.InsertCommercialContractMigrationSAPRequest>
    {
        public override void Validate(DTO.InsertCommercialContractMigrationSAPRequest request)
        {
            if (request.ContractCodeMappings == null || !request.ContractCodeMappings.Any() || request.ContractCodeMappings.Any(mapping => string.IsNullOrWhiteSpace(mapping.CurrentContractCode)))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_CODEMAPPINGSNOTSPECIFIED);
            }

            var commReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var custReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            ReadModel.CommercialContract contractDetail = commReadModelInterface.GetCommercialContract(request.ContractId, null);
            ReadModel.CommercialContractBasicInfo contractInfo = commReadModelInterface.GetCommercialContractBasicInfo(request.ContractId);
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
            //if (request.MigrationDate==null ||(request.MigrationDate != null && (request.MigrationDate.Value.Date< System.DateTime.Today.Date ||
            //    request.MigrationDate.Value.Date > contractDetail.NextRenewServiceDate)))
            //{
            //    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_MIGRATIONDATENOTSET);
            //}
            if (request.MigrationDate == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_MIGRATIONDATENOTSET);
            }
            /* TODO DEV-8952 else if (request.MigrationDate.Value.Date < System.DateTime.Today.Date || request.MigrationDate.Value.Date > contractDetail.NextRenewServiceDate)
            {

                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_MIGRATIONDATENOTSET);

            }*/
            int oldLoginId = contractInfo.LoginId;
            int newLoginId = request.NewLoginId;

            if (oldLoginId == newLoginId)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_LOGINNOTCHANGED);
            }

            try
            {
                custReadModelInterface.GetLoginByLoginId(newLoginId);
            }
            catch
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_LOGINNOTEXIST);
            }

            ReadModel.CommercialContractMigrationConditions migrationConditions = commReadModelInterface.GetCommercialContractMigrationConditions(request.ContractId);

            if (migrationConditions.IsCloudAccountMigrationNeeded)
            {
                if (migrationConditions.IsIncomingCloudMigrationPending)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_CLOUDMIGRATIONINCOMING);
                }

                if (commReadModelInterface.GetCommercialContractActiveCloudComputing(oldLoginId) == null)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_OLDCLOUDACCOUNTINACTIVE);
                }

                if (commReadModelInterface.GetCommercialContractCloudComputing(newLoginId).Any())
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NEWCLOUDACCOUNTACTIVE);
                }

                if (commReadModelInterface.GetCommercialContractPendingMigrations(newLoginId).Any(contract => contract.HasCloudServiceLastVersion))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NEWLOGINCLOUDMIGRATIONINCOMING);
                }

                if (commReadModelInterface.GetCommercialContractMigrationCustomerContracts(newLoginId).Any(loginContract => loginContract.HasCloudServiceLastVersion && loginContract.HasPendingMigration))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NEWLOGINCLOUDMIGRATIONOUTGOING);
                }
            }

            if (migrationConditions.ContractsToEvade.Any())
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NOTFULLYEVADED.AddPar(string.Join(", ", migrationConditions.ContractsToEvade)));
            }

            /*if (migrationConditions.ContractsToExpire.Any())
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_EXPIRATIONPENDING.AddPar(string.Join(", ", migrationConditions.ContractsToExpire)));
            }*/

            if (migrationConditions.ContractsToDeprovision.Any())
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NOTDEPROVSIONED.AddPar(string.Join(", ", migrationConditions.ContractsToDeprovision)));
            }

            if (migrationConditions.ContractsToMigrate.Any(contractCode => !request.ContractCodeMappings.Any(mapping => mapping.CurrentContractCode == contractCode)))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_CODEMAPPINGSNOTSPECIFIED);
            }

            IEnumerable<DTO.InsertCommercialContractMigrationRequest.ContractCodeMapping> mappingsToCheck = request.ContractCodeMappings
                .Where(mapping => migrationConditions.ContractsToMigrate.Any(contractCode => mapping.CurrentContractCode == contractCode))
                .Select(mapping => new DTO.InsertCommercialContractMigrationRequest.ContractCodeMapping
                {
                    CurrentContractCode = mapping.CurrentContractCode,
                    NewContractCode = !string.IsNullOrWhiteSpace(mapping.NewContractCode) ? mapping.NewContractCode : mapping.CurrentContractCode
                });

            foreach (DTO.InsertCommercialContractMigrationRequest.ContractCodeMapping checkedMapping in mappingsToCheck)
            {
                if (mappingsToCheck.Any(mapping => mapping.CurrentContractCode != checkedMapping.CurrentContractCode && mapping.NewContractCode == checkedMapping.NewContractCode))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTCODENOTUNIQUE.AddPar(checkedMapping.NewContractCode));
                }

                if (checkedMapping.CurrentContractCode != checkedMapping.NewContractCode && !commReadModelInterface.IsCommercialContractCodeUnique(checkedMapping.NewContractCode))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTCODENOTUNIQUE.AddPar(checkedMapping.NewContractCode));
                }
            }
        }
    }
}
