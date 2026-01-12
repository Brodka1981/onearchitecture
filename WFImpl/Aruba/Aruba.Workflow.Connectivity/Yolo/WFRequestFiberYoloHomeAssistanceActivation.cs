using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberYoloHomeAssistanceActivation : WorkflowBase<DTO.FiberYoloHomeAssistanceActivationRequest, ReadModel.FiberYoloServiceRequestResult, WFRequestFiberYoloHomeAssistanceActivationValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFRequestFiberYoloHomeAssistanceActivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberYoloHomeAssistanceActivationRequest operationParameter = Parameter;

            steps.Add(new OPRequestFiberYoloHomeAssistanceActivation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (Parameter.ContractSignatures != null && Parameter.ContractSignatures.Count > 0)
            {
                DTO.CustomerLegalContractSignature customerLegalContractSignature = new DTO.CustomerLegalContractSignature
                {
                    CompanyCode = UserContext.CompanyCode,
                    IdAnagrafica = UserContext.IDAnagraficaTechnorail.Value,
                    IdLogin = UserContext.IDLoginTechnorail.Value,
                    ContractSignatures = Parameter.ContractSignatures
                };
                ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFLegalContract.WFSetLegalContract", customerLegalContractSignature);
            }
        }
    }
}