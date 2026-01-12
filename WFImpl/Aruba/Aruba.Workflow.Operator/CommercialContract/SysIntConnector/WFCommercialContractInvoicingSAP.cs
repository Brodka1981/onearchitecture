using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using NTF = Aruba.WebApi.Client.Notifications;
using CC = Aruba.WebApi.Operator.Controllers.CommercialContract;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Operator
{
    public class WFCommercialContractInvoicingSAP : WorkflowBase<DTO.CommercialContractUpdate, ReadModel.CommercialContract, NullWorkflowOperationValidator<DTO.CommercialContractUpdate>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFCommercialContractInvoicingSAP(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            if (operationPar.IsDraft)
            {
                operationPar.IsDraft = false;
                operationPar.ForceNewVersion= false;
                steps.Add(new OPUpdateCommercialContract(operationPar));

                // devo sbloccare il contratto altrimenti rimarrà picked 
                steps.Add(new OPUnpickCommercialContract(new DTO.CommercialContractToProcess()));
            }
            //steps.Add(new OPCommercialContractInvoicing(new DTO.CommercialContractUpdate()));
            /*
             *  //set Parameter for Change to Draft
                            Parameter.IsDraft = true;
                            Parameter.ForceNewVersion = false;
                            Parameter.ContractStamp = contractInfo.ContractStamp;
             */
            steps.Add(new OPCommercialContractInvoicing(operationPar));
            return steps;
        }
         
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPUnpickCommercialContract)
            {
                var currentStep = operation as OPUnpickCommercialContract;
                var updateCommercialContract = GetStepOperation<OPUpdateCommercialContract>().Result;
                currentStep.Parameter.ContractCode = Parameter.ContractCode;//updateCommercialContract.ContractCode;
                currentStep.Parameter.VersionId = updateCommercialContract.ContractVersionId;
                currentStep.Parameter.SavingType = updateCommercialContract.ContractVersionId > 1 ? DTO.Enums.CommContractsRequestSavingType.Upgrade : DTO.Enums.CommContractsRequestSavingType.FirstOrder;
            }
        }
        public override void ExecuteNextWorkflowAsync()
        {
            
        }        
    }
}
