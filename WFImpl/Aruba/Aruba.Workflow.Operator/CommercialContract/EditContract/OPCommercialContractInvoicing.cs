using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using CC = Aruba.WebApi.Operator.Controllers.CommercialContract;
namespace Aruba.Workflow.Operator
{
    public class OPCommercialContractInvoicing : OperationBase<DTO.CommercialContractUpdate, ReadModel.CommercialContract, NullWorkflowOperationValidator<DTO.CommercialContractUpdate>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCommercialContractInvoicing(DTO.CommercialContractUpdate parameter) : base(parameter) { }

        private TECHNO_COMM_ReadModelInterface readModelInterface;
        public override void Run()
        {
          
            DTO.CommercialContractUpdate updateCommercialContract = Parameter;
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            MessageBrokerResponse wfResult = new MessageBrokerResponse();
            MessageBrokerResponse wfRevert = new MessageBrokerResponse();
            int contractId = updateCommercialContract.ContractId.GetValueOrDefault(0);
            int? contractVersionId =updateCommercialContract.ContractVersionId;
            int? contractVersionIdConfirmed = contractVersionId;
            bool needBackToDraft = false;
            WorkflowOperationException errorMessage = new WorkflowOperationException();
            bool isSuccess = true;
           
            try
            {
                if (!Parameter.IsDraft)
                {
                    ReadModel.CommercialContractInvoicingDetails contract = CC.DetailHelper.Create(UserContext).GetInvoicing(contractId, contractVersionId);
                    ReadModel.CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(contractId);

                    if (contract != null && contractInfo != null)
                    {
                        List<ReadModel.CommercialContractInvoicingVersion> availableVersionIds = contract.ContractInvoicingVersions;
                        int mainVersionId = availableVersionIds.Select(s => s.VersionId).FirstOrDefault();
                        if (contract.ContractStatusId != 0 && contractInfo.IsDisabled)
                        {
                            wfResult.Success = false;
                            wfResult.Error.MessageCode = MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTDISABLED;
                            needBackToDraft = true;// se disabilitato revert 
                            isSuccess = false;
                            errorMessage = wfResult.Error;
                        }


                        // if there are no version that need confirmation, we skip the operation and go to the next step.
                        if(availableVersionIds.Count == 0)
                        {
                            wfResult.Success = true;
                            Result = new ReadModel.CommercialContract { ContractId = contractId, ContractVersionId = contractVersionIdConfirmed };
                            return;
                        }
                        /* if the current version to confirm is the only to confirm I can proceed*/
                        if (mainVersionId == updateCommercialContract.ContractVersionId.Value)
                        {
                            if (availableVersionIds[0].HasPendingUpgrade || !contract.HasAllVersionsOrders)
                            {
                                var par = new DTO.CommercialContractToProcess();
                                par.ContractCode = updateCommercialContract.ContractCode;
                                par.VersionId = availableVersionIds[0].VersionId;
                                par.SavingType = (availableVersionIds[0].HasPendingUpgrade || contract.HasAllVersionsOrders ? DTO.Enums.CommContractsRequestSavingType.Upgrade : DTO.Enums.CommContractsRequestSavingType.FirstOrder);
                                wfResult = ExecuteWorkflow<DTO.CommercialContractToProcess>("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSaveOrderCommercialContract", par, false);
                                contractVersionIdConfirmed = par.VersionId;
                            }
                            else
                            { // la versione è già convalidata
                                wfResult.Success = false;
                                wfResult.Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTINVOICING_HAVE_DEPARTMENTSTATE_ALREADY_SET.AddPar(updateCommercialContract.ContractCode, availableVersionIds[0].VersionId));
                                needBackToDraft = false;
                                isSuccess = false;
                                errorMessage = wfResult.Error;
                            }
                            if (wfResult == null)
                            {
                                needBackToDraft = true;
                                isSuccess = false;
                                errorMessage = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTINVOICING_FAILED.AddPar("WFSaveOrderCommercialContract","no operation done",""));
                            }
                            //torna in bozza
                            if (!wfResult.Success)
                            {
                                needBackToDraft = true;
                                isSuccess = false;
                                errorMessage = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTINVOICING_FAILED.AddPar("WFSaveOrderCommercialContract", (String.IsNullOrWhiteSpace(wfResult.ResultMessage) ? String.Empty : wfResult.ResultMessage), (String.IsNullOrWhiteSpace(wfResult.ResultSystemMessage) ? string.Empty : wfResult.ResultSystemMessage)));
                            }


                        } // 
                        else
                        {// ci sono più versioni da confermare
                            needBackToDraft = true;
                            wfResult.Success = false;
                            wfResult.Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTINVOICING_HAS_PREVIOUS_REVISON_TOCONFIRM.AddPar(updateCommercialContract.ContractCode, mainVersionId));
                            isSuccess = false;
                            errorMessage = wfResult.Error;
                        }
                        if (needBackToDraft)
                        {
                            //set Parameter for Change to Draft
                            Parameter.IsDraft = true;
                            Parameter.ForceNewVersion = false;
                            Parameter.ContractStamp = contractInfo.ContractStamp;
                            try
                            {
                                wfRevert = ExecuteWorkflow<DTO.CommercialContractUpdate>("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCommercialContractChangeToDraft", Parameter, false);

                            }
                            catch (WorkflowOperationException)
                            {
                                    throw;
                            }
                        }// non riportato a bozza
                    }
                    else 
                    { //il contratto non è da confermare o non esiste
                        wfResult.Success = false;
                        wfResult.Error = new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTINVOICING_DOES_NOT_EXIST);
                        isSuccess = false;
                        errorMessage = wfResult.Error;
                    }
                }// Contract.IsDraft OK
                
                Result = new ReadModel.CommercialContract { ContractId = contractId, ContractVersionId = contractVersionIdConfirmed };

                if (!isSuccess)
                {
                    throw errorMessage;

                }
               
            }
            catch (WorkflowOperationException e)
            {
                    throw e;
            }

        }


        public override void Reverse()
        {

        }
    }
}
