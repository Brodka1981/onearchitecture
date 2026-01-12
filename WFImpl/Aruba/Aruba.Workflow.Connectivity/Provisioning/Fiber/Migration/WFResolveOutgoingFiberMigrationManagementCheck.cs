using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFResolveOutgoingFiberMigrationManagementCheck : WorkflowBase<DTO.ResolveOutgoingFiberMigrationManagementCheckRequest, ReadModel.FiberProvisioningOperationResult, WFResolveOutgoingFiberMigrationManagementCheckValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFResolveOutgoingFiberMigrationManagementCheck(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ResolveOutgoingFiberMigrationManagementCheckRequest operationParameter = Parameter;

            steps.Add(new OPResolveOutgoingFiberMigrationManagementCheck(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}