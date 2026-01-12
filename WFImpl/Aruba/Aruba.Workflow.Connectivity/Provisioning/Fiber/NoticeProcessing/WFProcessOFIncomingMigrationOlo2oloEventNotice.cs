using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFIncomingMigrationOlo2oloEventNotice : WorkflowBase<DTO.OFIncomingMigrationOlo2oloEventNotice, ReadModel.OFOlo2oloNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFIncomingMigrationOlo2oloEventNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFIncomingMigrationOlo2oloEventNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.OFIncomingMigrationOlo2oloEventNotice operationParameter = Parameter;

            steps.Add(new OPProcessOFIncomingMigrationOlo2oloEventNotice(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}