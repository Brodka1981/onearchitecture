using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyBuildingCoverageReminder : WorkflowBase<DTO.BuildingCoverageNotification, ReadModel.BuildingCoverageReminderResult, NullWorkflowOperationValidator<DTO.BuildingCoverageNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFNotifyBuildingCoverageReminder(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.BuildingCoverageNotification operationParameter = Parameter;

            steps.Add(new OPNotifyBuildingCoverageToCustomer(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}