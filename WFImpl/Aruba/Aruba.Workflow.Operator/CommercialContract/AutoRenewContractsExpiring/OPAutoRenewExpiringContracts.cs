using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{

    public class OPAutoRenewExpiringContracts : OperationBase<DTO.WFAutoRenewExpiringContracts_Request, ReadModel.WFAutoRenewExpiringContracts_Response, NullWorkflowOperationValidator<DTO.WFAutoRenewExpiringContracts_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPAutoRenewExpiringContracts(DTO.WFAutoRenewExpiringContracts_Request parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = new ReadModel.WFAutoRenewExpiringContracts_Response();

                int daysInAdvance = 0; //default
                string uniqueContextCode="";
                if (Parameter.daysInAdvance != null) daysInAdvance = (int)Parameter.daysInAdvance;
                if (Parameter.uniqueContextCode != null) uniqueContextCode = Parameter.uniqueContextCode;

                DateTime? dateLowerLimit = null;
                var dateUpperLimit = DateTime.Now.AddDays(daysInAdvance);

                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                List<ReadModel.CommercialContractExpiringInfo> contractsToProcess = technoCommReadModelInterface.GetCommercialContractsExpiring(dateLowerLimit, dateUpperLimit, true, null,false);

                foreach (ReadModel.CommercialContractExpiringInfo contractToMigrate in contractsToProcess.Where(contract => contract.HasPendingMigration))
                {
                    MessageBrokerResponse result = MigrateContract(contractToMigrate);

                    AddMigrationResult(contractToMigrate, result);

                    if (result.Success) // in this case migration also renews contract so we also add info about successful renew
                    {
                        AddRenewResult(contractToMigrate, result);
                    }
                }

                // need to refresh contracts to renew after migrating contracts
                contractsToProcess = technoCommReadModelInterface.GetCommercialContractsExpiring(dateLowerLimit, dateUpperLimit, true, null,false);

                foreach (ReadModel.CommercialContractExpiringInfo contractToRenew in contractsToProcess)
                {
                    MessageBrokerResponse result = RenewContract(contractToRenew);

                    AddRenewResult(contractToRenew, result);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_AUTORENEWEXPIRINGCONTRACTSA_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        private MessageBrokerResponse RenewContract(ReadModel.CommercialContractExpiringInfo contract)
        {
            DTO.ContractRenewPar renewRequest = new DTO.ContractRenewPar
            {
                ContractCode = contract.ContractCode,
                RenewalMonths = (int)contract.RenewDurationMonth,
                sendMailToCustomer = Parameter.sendMailToCustomer,
                sendMailToOperators = Parameter.sendMailToOperators,
                sendMailToSellers = Parameter.sendMailToSellers,
                uniqueContextCode = Parameter.uniqueContextCode,
                IsAutoRenew = true,
                MinContractDuration = Parameter.minContractDuration
            };

            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFContractRenew", renewRequest, false);
        }

        private void AddRenewResult(ReadModel.CommercialContractExpiringInfo contract, MessageBrokerResponse result)
        {
            Result.ContractsProcessed.Add(new ReadModel.WFAutoRenewExpiringContracts_Response_ContractProcessed
            {
                ContractCode = contract.ContractCode,
                RenewResult = result.Success,
                ExpiringDate = contract.ExpiringDate,
                Error = result.ResultMessage
            });
        }

        private MessageBrokerResponse MigrateContract(ReadModel.CommercialContractExpiringInfo contract)
        {
            var migrationRequest = new DTO.MigrateCommercialContractRequest
            {
                ContractCode = contract.ContractCode,
                MigrateWithAutoRenew = true
            };

            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFMigrateContract", migrationRequest, false);
        }

        private void AddMigrationResult(ReadModel.CommercialContractExpiringInfo contract, MessageBrokerResponse result)
        {
            Result.ContractMigrationsProcessed.Add(new ReadModel.WFAutoRenewExpiringContracts_Response_ContractMigrationProcessed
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