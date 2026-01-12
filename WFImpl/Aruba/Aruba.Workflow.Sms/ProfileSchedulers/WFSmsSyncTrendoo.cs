using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class WFSmsSyncTrendoo : WorkflowBase<bool, ReadModel.ProfileSchedulerResult, NullWorkflowOperationValidator<bool>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSmsSyncTrendoo(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            
            steps.Add(new OPSmsSyncTrendoo(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
