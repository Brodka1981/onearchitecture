using System.Collections.Generic;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.Notifications.Operations;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications
{
    class WFSaveNotificationTemplates
        : WorkflowBase<List<DTO.SaveNotificationTemplateItemInternal>, 
                       RM.WFSaveNotificationTemplatesResult, 
                       NullWorkflowOperationValidator<List<DTO.SaveNotificationTemplateItemInternal>>>
    {
        public WFSaveNotificationTemplates(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSaveNotificationTemplates(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
