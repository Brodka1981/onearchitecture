using System;
using System.Collections.ObjectModel;
using System.Linq;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.Notifications.Operations;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications
{
    public class WFSendNotificationTemplateDraft : WorkflowBase<DTO.OPSendNotificationTemplate,
        RM.WFSendNotificationResult, NullWorkflowOperationValidator<DTO.OPSendNotificationTemplate>>
    {
        public WFSendNotificationTemplateDraft(MessageBrokerRequest message)
            : base(message)
        { }

        public override bool CanRetry
        {
            get
            {
                return false;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return false;
            }
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSendNotificationTemplate(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
