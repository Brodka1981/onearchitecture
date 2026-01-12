using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
using RMEnums = Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPAutoSetPayedCommercialContracts : OperationBase<DTO.WFAutoSetPayedCommercialContracts_Request, ReadModel.WFAutoSetPayedCommercialContracts_Response, NullWorkflowOperationValidator<DTO.WFAutoSetPayedCommercialContracts_Request>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPAutoSetPayedCommercialContracts(DTO.WFAutoSetPayedCommercialContracts_Request parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = new WFAutoSetPayedCommercialContracts_Response();

                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var tecnoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var contractWaitForPayment = technoCommReadModelInterface.GetCommercialContractsWaitForPayment();

                foreach (var contract in contractWaitForPayment)
                {
                    //Pick
                    if (tecnoCommModelInterface.PickCommercialContract(contract.ContractCode))
                    {
                        CommercialContractPaymentInfo contractPayInfo = null;

                        try
                        {
                            contractPayInfo = technoCommReadModelInterface.GetCommercialContractsOrdersPayed(contract.ContractCode, contract.Version);
                            var futureStatus = (CommContractsEvasionStatus)contractPayInfo.ActualEvasionStatus;

                            if (contractPayInfo.IsAllOrdersPayed)
                            {
                                futureStatus = GetEvasionPayedStatus((CommContractsEvasionStatus)contractPayInfo.ActualEvasionStatus);
                                tecnoCommModelInterface.SetCommercialContractEvasionStatus(contract.ContractCode, contract.Version, futureStatus);
                            }

                            Result.ContractsProcessed.Add(new WFAutoSetPayedCommercialContracts_Response_ContractProcessed()
                            {
                                ContractCode = contract.ContractCode,
                                VersionId = contract.Version,
                                FromStatus = contractPayInfo.ActualEvasionStatus,
                                ToStatus = (RMEnums.CommContractsEvasionStatus)futureStatus
                            });

                            //Unpick
                            tecnoCommModelInterface.UnpickCommercialContract(contract.ContractCode);

                        }catch(Exception ex){

                            //Unpick
                            tecnoCommModelInterface.UnpickCommercialContract(contract.ContractCode);

                            Result.ContractsProcessed.Add(new WFAutoSetPayedCommercialContracts_Response_ContractProcessed()
                            {
                                ContractCode = contract.ContractCode,
                                VersionId = contract.Version,
                                Error = ex.ToString()
                            });

                        }
                    }
                }

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SAVEORDER_FAILED, e))
                {
                    SystemException = e
                };
            }
        }


        public override void Reverse()
        {

        }

        private CommContractsEvasionStatus GetEvasionPayedStatus(CommContractsEvasionStatus actualStatus)
        {
            switch(actualStatus){
                case CommContractsEvasionStatus.WaitingForPaymentFirstPurchase:
                    return CommContractsEvasionStatus.ToEvadeFirstPurchase;
                case CommContractsEvasionStatus.WaitingForPaymentRenew:
                    return CommContractsEvasionStatus.EvadedRenew;
                case CommContractsEvasionStatus.WaitingForPaymentUpgrade:
                    return CommContractsEvasionStatus.ToEvadeUpgrade;
                default:
                    return actualStatus;
            }
        }
    }
}
