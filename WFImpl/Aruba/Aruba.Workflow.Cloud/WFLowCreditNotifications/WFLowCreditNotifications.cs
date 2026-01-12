using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class WFLowCreditNotifications : 
        WorkflowBase<DTO.LowCreditNotificationsSettings, RM.LowCreditNotificationsResult, NullWorkflowOperationValidator<DTO.LowCreditNotificationsSettings>>
    {
        public WFLowCreditNotifications(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPLowCreditNotifications(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
