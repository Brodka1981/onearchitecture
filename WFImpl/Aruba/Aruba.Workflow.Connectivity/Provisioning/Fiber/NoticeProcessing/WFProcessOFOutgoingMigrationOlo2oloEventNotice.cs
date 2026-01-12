using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFOutgoingMigrationOlo2oloEventNotice : WorkflowBase<DTO.OFOutgoingMigrationOlo2oloEventNotice, ReadModel.OFOlo2oloNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFOutgoingMigrationOlo2oloEventNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFOutgoingMigrationOlo2oloEventNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.OFOutgoingMigrationOlo2oloEventNotice operationParameter = Parameter;

            steps.Add(new OPProcessOFOutgoingMigrationOlo2oloEventNotice(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}