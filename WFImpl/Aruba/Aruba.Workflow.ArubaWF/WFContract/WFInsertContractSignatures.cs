using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.WFContract
{
    public class WFInsertContractSignatures : 
        WorkflowBase<DTO.InsertContractSignaturesRequest, 
        List<ReadModel.LegalContractSignature>, 
        NullWorkflowOperationValidator<DTO.InsertContractSignaturesRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFInsertContractSignatures(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSaveGDPRContractSignatures(operationPar));
            steps.Add(new OPInsertContractSignatures(operationPar.LegalContractSignatures));
            steps.Add(new OPPrivacySaveApproval(new List<ReadModel.LegalContractSignature>()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    var currentStep = ((OPPrivacySaveApproval)operation).Parameter;
                    var previousStep = ((OPInsertContractSignatures)previousOperation).Result;

                    if (UserContext.CompanyCompatibilityLevel == Interfaces.Common.enCompatibilityLevel.OldArch)
                    {
                        if(Parameter.LegalContractSignatures != null)
                        {
                            var privacyContract = Parameter
                               .LegalContractSignatures
                               .Where(x => x.ContractCode == ConfigurationManager.AppSettings["PrivacyContractCode"]).FirstOrDefault();

                            if (privacyContract != null)
                            {
                                currentStep.Add(new ReadModel.LegalContractSignature()
                                {
                                    ContractCode = privacyContract.ContractCode,
                                    SignatureName = privacyContract.SignatureName,
                                    SignatureEmail = privacyContract.SignatureEmail,
                                    IsSigned = privacyContract.IsSigned
                                });
                            }
                        }                       
                    }
                    else
                    {
                        foreach (var item in previousStep)
                        {
                            currentStep.Add(item);
                        }
                    }

                    break;
            }
        }
    }
}