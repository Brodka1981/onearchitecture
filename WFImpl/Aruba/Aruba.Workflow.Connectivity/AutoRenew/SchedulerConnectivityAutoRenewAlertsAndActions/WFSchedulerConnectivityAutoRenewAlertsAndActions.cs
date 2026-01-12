using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSchedulerConnectivityAutoRenewAlertsAndActions : WorkflowBase<DTO.SchedulerConnectivityAutoRenewAlertsAndActionsParameter, ReadModel.SchedulerConnectivityAutoRenewAlertsAndActionsResult, NullWorkflowOperationValidator<DTO.SchedulerConnectivityAutoRenewAlertsAndActionsParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSchedulerConnectivityAutoRenewAlertsAndActions(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSchedulerConnectivityAutoRenewAlertsAndActions(operationPar));            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
