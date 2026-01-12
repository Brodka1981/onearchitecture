using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFStartFiberDeactivation : WorkflowBase<DTO.StartFiberDeactivationRequest, ReadModel.FiberProvisioningOperationResult, WFStartFiberDeactivationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFStartFiberDeactivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.StartFiberDeactivationRequest operationParameter = Parameter;

            steps.Add(new OPStartFiberDeactivation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}