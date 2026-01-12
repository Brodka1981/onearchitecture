using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyFiberUnpaidOrderThreshold : WorkflowBase<DTO.FiberUnpaidOrderThresholdParameter, ReadModel.ProcessFiberUnpaidOrdersThresholdResult, NullWorkflowOperationValidator<DTO.FiberUnpaidOrderThresholdParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFNotifyFiberUnpaidOrderThreshold(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberUnpaidOrderThresholdParameter operationParameter = Parameter;

            steps.Add(new OPNotifyFiberUnpaidOrderThreshold(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
