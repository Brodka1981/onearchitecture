using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSchedulerConnectivityAutoRenew : WorkflowBase<DTO.SchedulerConnectivityAutoRenewParameter, ReadModel.SchedulerConnectivityAutoRenewResult, NullWorkflowOperationValidator<DTO.SchedulerConnectivityAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFSchedulerConnectivityAutoRenew(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSearchAndQueueConnectivityAutoRenew(operationPar));            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
