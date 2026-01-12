using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyConnectivityOrderAutoPay : WorkflowBase<DTO.ConnectivityOrderAutoPayNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.ConnectivityOrderAutoPayNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFNotifyConnectivityOrderAutoPay(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ConnectivityOrderAutoPayNotification operationParameter = Parameter;

            steps.Add(new OPNotifyConnectivityOrderAutoPay(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}