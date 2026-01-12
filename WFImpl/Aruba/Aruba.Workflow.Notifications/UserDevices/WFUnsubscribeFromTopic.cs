using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.UserDevices
{
    public sealed class WFUnsubscribeFromTopic : WorkflowBase<DTO.UnsubscribeFromTopic,
        RM.WFSubscribeToTopicResult, NullWorkflowOperationValidator<DTO.UnsubscribeFromTopic>>
    {
        public WFUnsubscribeFromTopic(MessageBrokerRequest message) 
            : base(message)
        { }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPUnsubscribeFromTopic(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
