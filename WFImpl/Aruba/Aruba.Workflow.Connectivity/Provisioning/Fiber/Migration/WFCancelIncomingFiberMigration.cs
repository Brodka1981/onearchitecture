using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFCancelIncomingFiberMigration : WorkflowBase<DTO.CancelIncomingFiberMigrationRequest, ReadModel.FiberProvisioningOperationResult, WFCancelIncomingFiberMigrationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFCancelIncomingFiberMigration(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.CancelIncomingFiberMigrationRequest operationParameter = Parameter;

            steps.Add(new OPCancelIncomingFiberMigration(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}