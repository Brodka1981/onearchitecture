using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFActivateOrdersCloud : WorkflowBase<DTO.ActivateCloudOrders, ReadModel.ActivateCloudOrdersResult, NullWorkflowOperationValidator<DTO.ActivateCloudOrders>>
    {
        public WFActivateOrdersCloud(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse { get { return false; ; } }
        public override bool CanRetry { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OpActivateOrdersCloud(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }

    }
}
