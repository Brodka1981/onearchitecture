using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class WFGetMigrationStatus : WorkflowBase<Business.DTO.UsernameRequest, Aruba.Business.DTO.MigrationStatusResponse, NullWorkflowOperationValidator<Business.DTO.UsernameRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFGetMigrationStatus(MessageBrokerRequest message): base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPGetMigrationStatus(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
