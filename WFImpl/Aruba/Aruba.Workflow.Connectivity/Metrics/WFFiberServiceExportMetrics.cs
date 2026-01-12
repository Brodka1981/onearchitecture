using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Metrics.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Metrics
{
    public class WFFiberServiceExportMetrics : WorkflowBase<DTO.FiberServiceGetMetricsParameters, ReadModel.FiberServiceExportMetricsResponse, NullWorkflowOperationValidator<DTO.FiberServiceGetMetricsParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFFiberServiceExportMetrics(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPFiberServiceExportMetrics(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
