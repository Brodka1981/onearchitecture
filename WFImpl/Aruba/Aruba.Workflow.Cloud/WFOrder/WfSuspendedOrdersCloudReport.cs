using System.Collections.ObjectModel;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

// ReSharper disable once CheckNamespace
namespace Aruba.Workflow.Cloud
{
    public class WfSuspendedOrdersCloudReport : WorkflowBase<SuspendedOrdersCloudReport, bool?, NullWorkflowOperationValidator<SuspendedOrdersCloudReport>>
    {
        public WfSuspendedOrdersCloudReport(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get; }

        public override bool CanRetry { get; }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPSuspendedOrdersCloudReport(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}