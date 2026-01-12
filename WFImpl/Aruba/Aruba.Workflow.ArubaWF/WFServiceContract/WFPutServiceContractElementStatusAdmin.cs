using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFServiceContract
{
    public class WFPutServiceContractElementStatusAdmin : WorkflowBase<DTO.ServiceContractElementStatus, bool, NullWorkflowOperationValidator<DTO.ServiceContractElementStatus>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFPutServiceContractElementStatusAdmin(MessageBrokerRequest message)
            : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPPutServiceContractElementStatusAdmin(Parameter));
            steps.Add(new OPCheckContractStatus(new DTO.ServiceContractStatus()));
            steps.Add(new OPProcessOrder(new DTO.ServiceContractStatus()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    {
                        var currentOp = operation as OPCheckContractStatus;
                        var previousParameter = (previousOperation as OPPutServiceContractElementStatusAdmin).Parameter;
                        currentOp.Parameter.CompanyCode = previousParameter.CompanyCode;
                        currentOp.Parameter.ContractCode = previousParameter.ContractCode;
                        currentOp.Parameter.ContractStatusID = previousParameter.ContractElementStatusID;
                        currentOp.Parameter.IsProcessing = previousParameter.IsProcessing;

                        break;
                    }
                case 3:
                    {
                        var currentOp = operation as OPProcessOrder;
                        var previousOp = previousOperation as OPCheckContractStatus;

                        if (previousOp.Result)
                        {
                            currentOp.Parameter.ContractCode = previousOp.Parameter.ContractCode;
                        }
                        break;
                    }
                default:
                    break;
            }
        }
    }
}
