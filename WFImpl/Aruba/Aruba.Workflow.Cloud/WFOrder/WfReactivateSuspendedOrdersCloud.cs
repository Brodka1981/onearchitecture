using System.Collections.ObjectModel;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

// ReSharper disable once CheckNamespace
namespace Aruba.Workflow.Cloud
{
    public class WfReactivateSuspendedOrdersCloud : WorkflowBase<DTO.ReactivateCloudOrders, ActivateCloudOrdersResult, NullWorkflowOperationValidator<DTO.ReactivateCloudOrders>>
    {
        public WfReactivateSuspendedOrdersCloud(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse
        {
            get
            {
                return false;
            }
        }

        public override bool CanRetry
        {
            get { return false; }
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OpReactivateSuspendedOrdersCloud(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

    }
}