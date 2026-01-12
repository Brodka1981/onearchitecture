using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFIncomingMigrationWhsEventNotice : WorkflowBase<DTO.OFIncomingMigrationWhsEventNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFIncomingMigrationWhsEventNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFIncomingMigrationWhsEventNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.OFIncomingMigrationWhsEventNotice operationParameter = Parameter;

            steps.Add(new OPProcessOFIncomingMigrationWhsEventNotice(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}