using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberMigrationStatusExpired : WorkflowBase<DTO.ProcessFiberMigrationStatusExpiredParameter, ReadModel.ProcessFiberMigrationStatusExpiredResult, NullWorkflowOperationValidator<DTO.ProcessFiberMigrationStatusExpiredParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberMigrationStatusExpired(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberMigrationStatusExpiredParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberMigrationStatusExpired(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}