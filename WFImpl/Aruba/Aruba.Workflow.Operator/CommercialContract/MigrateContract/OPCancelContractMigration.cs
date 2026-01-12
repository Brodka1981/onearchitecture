using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.MigrateContract;
using System;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPCancelContractMigration : OperationBase<DTO.CancelCommercialContractMigrationRequest, ReadModel.CommercialContractNullWorkflowResult, CancelContractMigrationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCancelContractMigration(DTO.CancelCommercialContractMigrationRequest parameter) : base(parameter) { }

        public override void Run()
        {
            int contractId = Parameter.ContractId;

            Result = new ReadModel.CommercialContractNullWorkflowResult();

            try
            {
                var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                using (var transaction = new TransactionScope())
                {
                    ReadModel.CommercialContractMigrationConditions migrationConditions = readModelInterface.GetCommercialContractMigrationConditions(contractId);

                    foreach (string contractToMigrate in migrationConditions.ContractsToMigrate)
                    {
                        ReadModel.CommercialContractBasicInfo contractToMigrateInfo = readModelInterface.GetCommercialContractBasicInfo(contractToMigrate);

                        modelInterface.SaveCommercialContractMigrationInfo(contractToMigrateInfo.ContractId, null, null, null,null);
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
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATION_CANCELATIONEXCEPTION, e))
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