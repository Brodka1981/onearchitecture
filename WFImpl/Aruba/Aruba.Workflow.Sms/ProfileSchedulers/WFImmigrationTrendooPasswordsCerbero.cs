using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Sms
{
    public class WFImmigrationTrendooPasswordsCerbero : WorkflowBase<bool, ProfileSchedulerResult, NullWorkflowOperationValidator<bool>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFImmigrationTrendooPasswordsCerbero(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPImmigrationTrendooPasswordsCerbero(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}