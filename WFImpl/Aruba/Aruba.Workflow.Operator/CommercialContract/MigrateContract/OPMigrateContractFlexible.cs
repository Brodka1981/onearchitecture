using System;
using System.Configuration;
using System.Linq;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPMigrateContractFlexible : OperationBase<DTO.WFAutoRenewOrdersCommercialContracts_Request, ReadModel.WFAutoRenewOrdersCommercialContracts_Response, NullWorkflowOperationValidator<DTO.WFAutoRenewOrdersCommercialContracts_Request>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPMigrateContractFlexible(DTO.WFAutoRenewOrdersCommercialContracts_Request parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = new ReadModel.WFAutoRenewOrdersCommercialContracts_Response();

                var dayInAdvanceRenew = ConfigurationManager.AppSettings.Get("order.dayInAdvanceRenew").ToInt(0);
                var dayInAdvancePrepaidRenew = ConfigurationManager.AppSettings.Get("order.dayInAdvancePrepaidRenew").ToInt(15);
                var minDaysToMounthRenew = ConfigurationManager.AppSettings.Get("order.minDaysToMounthRenew").ToInt(15);
                DateTime dateLimit = DateTime.Now.AddDays(dayInAdvanceRenew);
                DateTime datePrepaidLimit = DateTime.Now.AddDays(dayInAdvancePrepaidRenew);

                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                List<ReadModel.CommercialContractToRenew> contractsToProcess = technoCommReadModelInterface.GetCommercialContractsToRenew(dateLimit, datePrepaidLimit, minDaysToMounthRenew,true,false);
                List<ReadModel.CommercialContractToRenew> contractsToFinalize = new List<ReadModel.CommercialContractToRenew>();

                foreach (ReadModel.CommercialContractToRenew contractToMigrate in contractsToProcess.Where(contract => contract.HasPendingMigration))
                {
                    MessageBrokerResponse result = MigrateContract(contractToMigrate);

                    AddMigrationResult(contractToMigrate, result);
                      if (result.Success) // in this case migration also renews contract so we also add info about successful renew
                      {
                         contractsToFinalize.Add(contractToMigrate);
                      }
                }

                
                //contractsToProcess = technoCommReadModelInterface.GetCommercialContractsToRenew(dateLimit, datePrepaidLimit, minDaysToMounthRenew,false);
                /* Ogni contratto correttamente migrato viene riportato in bozza */
                /*foreach (ReadModel.CommercialContractToRenew contractToRenew in contractsToFinalize)
                {
                    MessageBrokerResponse result = RenewContractOrders(contractToRenew);

                    AddRenewResult(contractToRenew, result);
                }
                */
                if (Result.ContractsProcessed.Any(result => !result.Success))
                {
                    string msgError = string.Join(", ", Result.ContractsProcessed.Select(result => string.Format("{0}: {1}", result.ContractCode, result.Success ? "OK" : "KO")));
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_RENEWCONTRACT_FAILED, msgError);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACT_AUTORENEW_ORDERS, e))
                {
                    SystemException = e
                };
            }
        }

        private MessageBrokerResponse RenewContractOrders(ReadModel.CommercialContractToRenew contract)
        {
            var renewRequest = new DTO.CommercialContractToProcess
            {
                ContractCode = contract.ContractCode,
                SavingType = DTO.Enums.CommContractsRequestSavingType.Renew
            };

            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSaveOrderCommercialContract", renewRequest, false);
        }

        private void AddRenewResult(ReadModel.CommercialContractToRenew contract, MessageBrokerResponse result)
        {
            Result.ContractsProcessed.Add(new ReadModel.WFAutoRenewCommercialContracts_Response_ContractProcessed
            {
                ContractCode = contract.ContractCode,
                Error = !result.Success ? string.Format("{0} - {1}", result.Error.Message, result.Error.SystemException.ToStringEx()) : string.Empty,
                Success = result.Success
            });
        }

        private MessageBrokerResponse MigrateContract(ReadModel.CommercialContractToRenew contract)
        {
            var migrationRequest = new DTO.MigrateCommercialContractRequest
            {
                ContractCode = contract.ContractCode,
                MigrateWithAutoRenew = false
            };

            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFMigrateContract", migrationRequest, false);
        }

        private void AddMigrationResult(ReadModel.CommercialContractToRenew contract, MessageBrokerResponse result)
        {
            Result.ContractMigrationsProcessed.Add(new ReadModel.WFAutoRenewCommercialContracts_Response_ContractProcessed
            {
                ContractCode = contract.ContractCode,
                Error = !result.Success ? string.Format("{0} - {1}", result.Error.Message, result.Error.SystemException.ToStringEx()) : null,
                Success = result.Success
            });
        }

        public override void Reverse()
        {
        }
    }
}