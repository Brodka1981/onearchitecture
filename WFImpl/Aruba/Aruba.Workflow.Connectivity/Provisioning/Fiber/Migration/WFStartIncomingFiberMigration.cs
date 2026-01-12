using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFStartIncomingFiberMigration : WorkflowBase<DTO.StartIncomingFiberMigrationRequest, ReadModel.FiberProvisioningOperationResult, WFStartIncomingFiberMigrationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFStartIncomingFiberMigration(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.StartIncomingFiberMigrationRequest operationParameter = Parameter;

            steps.Add(new OPStartIncomingFiberMigration(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}