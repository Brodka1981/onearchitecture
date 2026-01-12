using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Metrics.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Metrics
{
    public class WFFiberServiceProcessMetrics : WorkflowBase<DTO.FiberServiceProcessMetricsParameters, ReadModel.FiberServiceProcessMetricsResponse, NullWorkflowOperationValidator<DTO.FiberServiceProcessMetricsParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFFiberServiceProcessMetrics(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPFiberServiceProcessMetrics(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
