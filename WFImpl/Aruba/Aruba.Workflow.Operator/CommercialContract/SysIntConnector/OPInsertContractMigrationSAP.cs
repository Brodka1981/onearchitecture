using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.SysIntConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPInsertContractMigrationSAP : OperationBase<DTO.InsertCommercialContractMigrationSAPRequest, ReadModel.CommercialContractNullWorkflowResult, InsertContractMigrationSAPValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPInsertContractMigrationSAP(DTO.InsertCommercialContractMigrationSAPRequest parameter) : base(parameter) { }

        public override void Run()
        {
            int contractId = Parameter.ContractId;
            int newCustomerLoginId = Parameter.NewLoginId;
            DateTime? migrationDate = Parameter.MigrationDate;

            Result = new ReadModel.CommercialContractNullWorkflowResult();

            try
            {
                var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                using (var transaction = new TransactionScope())
                {
                    ReadModel.CommercialContractMigrationConditions migrationConditions = readModelInterface.GetCommercialContractMigrationConditions(contractId);
                    ReadModel.CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(contractId);
                    int oldCustomerLoginId = contractInfo.LoginId;

                    int? migratedCloudComputingId = null;
                    if (migrationConditions.IsCloudAccountMigrationNeeded)
                    {
                        migratedCloudComputingId = readModelInterface.GetCommercialContractActiveCloudComputing(oldCustomerLoginId).IDCloudComputing;
                    }

                    IEnumerable<DTO.InsertCommercialContractMigrationSAPRequest.ContractCodeMappingSAP> contractsToMigrate = Parameter.ContractCodeMappings
                        .Where(mapping => migrationConditions.ContractsToMigrate.Any(contractCode => mapping.CurrentContractCode == contractCode))
                        .Select(mapping => new DTO.InsertCommercialContractMigrationSAPRequest.ContractCodeMappingSAP
                        {
                            CurrentContractCode = mapping.CurrentContractCode,
                            NewContractCode = !string.IsNullOrWhiteSpace(mapping.NewContractCode) ? mapping.NewContractCode : mapping.CurrentContractCode,
                            MigrationDate = (mapping.MigrationDate.HasValue ? mapping.MigrationDate.Value.Date : mapping.MigrationDate.GetValueOrDefault()),
                            ServiziContratto= mapping.ServiziContratto
                        });

                    foreach (DTO.InsertCommercialContractMigrationSAPRequest.ContractCodeMappingSAP contractToMigrate in contractsToMigrate)
                    {
                        ReadModel.CommercialContractBasicInfo contractToMigrateInfo = readModelInterface.GetCommercialContractBasicInfo(contractToMigrate.CurrentContractCode);
                        ReadModel.CommercialContract contract = readModelInterface.GetCommercialContract(contractToMigrateInfo.ContractId);
                        migrationDate = (contractToMigrate.MigrationDate.HasValue ? contractToMigrate.MigrationDate.Value.Date : contractToMigrate.MigrationDate.GetValueOrDefault());
                        modelInterface.SaveCommercialContractMigrationInfo(contractToMigrateInfo.ContractId, contractToMigrate.NewContractCode, newCustomerLoginId, migratedCloudComputingId, contractToMigrate.MigrationDate);
                        //foreach (DTO.ServizioContrattoDettaglio servizio in contractToMigrate.ServiziContratto)
                        //{
                        //    var service = contract.ContractServices.Where(s => s.IdPosizioneSAP == servizio.posizioneContrattoDiRiferimento).SingleOrDefault();
                            
                        //    modelInterface.InsertOrUpdateCommContractsSAPSubentriPosizioniSAP(contractToMigrateInfo.ContractId, contract.ContractVersionId, false,service.ServiceId, servizio.posizioneSAP);
                        //    foreach(DTO.ItemDettaglio item in servizio.items)
                        //    {
                        //        var serviceItem = service.Items.Where(i => i.IdPosizioneSAP == item.posizioneContrattoDiRiferimento).SingleOrDefault();

                        //        modelInterface.InsertOrUpdateCommContractsSAPSubentriPosizioniSAP(contractToMigrateInfo.ContractId, contract.ContractVersionId, true, serviceItem.ServiceItemId, item.posizioneSAP);
                        //    }

                        //}
                    }

                    transaction.Complete();
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_INSERTIONEXCEPTION, e))
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}
