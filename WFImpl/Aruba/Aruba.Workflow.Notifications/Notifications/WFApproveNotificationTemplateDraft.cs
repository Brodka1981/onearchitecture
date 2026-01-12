using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.Notifications.Operations;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications
{
    class WFApproveNotificationTemplateDraft
        : WorkflowBase<DTO.ApproveNotificationTemplateDraftInternal, 
                       RM.WFApproveNotificationTemplateDraftResult, 
                       NullWorkflowOperationValidator<DTO.ApproveNotificationTemplateDraftInternal>>
    {
        public WFApproveNotificationTemplateDraft(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPApproveNotificationTemplateDraft(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
