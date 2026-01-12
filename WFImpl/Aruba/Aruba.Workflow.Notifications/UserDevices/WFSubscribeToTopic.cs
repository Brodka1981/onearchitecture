using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.UserDevices
{
    public sealed class WFSubscribeToTopic : WorkflowBase<DTO.SubscribeToTopic,
        RM.WFSubscribeToTopicResult, NullWorkflowOperationValidator<DTO.SubscribeToTopic>>
    {
        public WFSubscribeToTopic(MessageBrokerRequest message) 
            : base(message)
        { }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSubscribeToTopic(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
