using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.Notifications.Operations;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications
{
    class WFPutNotificationTemplateDraft
        : WorkflowBase<DTO.PutNotificationTemplateDraftInternal, 
                       RM.WFPutNotificationTemplateDraftResult, 
                       NullWorkflowOperationValidator<DTO.PutNotificationTemplateDraftInternal>>
    {
        public WFPutNotificationTemplateDraft(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPPutNotificationTemplateDraft(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override RM.WFPutNotificationTemplateDraftResult GetResult()
        {
            return GetStepOperation<OPPutNotificationTemplateDraft>().Result;
        }
    }
}
