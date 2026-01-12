using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFResolveOutgoingFiberMigrationSessionCodeCheck : WorkflowBase<DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest, ReadModel.FiberProvisioningOperationResult, WFResolveOutgoingFiberMigrationSessionCodeCheckValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFResolveOutgoingFiberMigrationSessionCodeCheck(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest operationParameter = Parameter;

            steps.Add(new OPResolveOutgoingFiberMigrationSessionCodeCheck(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}