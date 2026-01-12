using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.Notifications.Operations;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications
{
    class WFPostNotificationTemplate 
        : WorkflowBase<DTO.PostNotificationTemplateInternal, 
                       RM.WFPostNotificationTemplateInternalResult, 
                       NullWorkflowOperationValidator<DTO.PostNotificationTemplateInternal>>
    {
        public WFPostNotificationTemplate(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPPostNotificationTemplate(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override RM.WFPostNotificationTemplateInternalResult GetResult()
        {
            return GetStepOperation<OPPostNotificationTemplate>().Result;
        }
    }
}
