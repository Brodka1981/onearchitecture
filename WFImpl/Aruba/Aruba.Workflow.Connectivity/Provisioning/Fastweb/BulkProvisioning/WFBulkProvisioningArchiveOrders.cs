using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning
{
    public class WFBulkProvisioningArchiveOrders : WorkflowBase<DTO.FWBulkProvisioningArchiveOrdersParameters, ReadModel.FWBulkProvisioningArchiveOrdersResult, NullWorkflowOperationValidator<DTO.FWBulkProvisioningArchiveOrdersParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFBulkProvisioningArchiveOrders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            DTO.FWBulkProvisioningArchiveOrdersParameters operationParameter = Parameter;

            steps.Add(new OPBulkProvisioningArchiveOrders(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}