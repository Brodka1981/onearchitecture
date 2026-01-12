using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class WFSmsCheckAdminTrendoo : WorkflowBase<bool, ReadModel.CheckAdminSmsResult, NullWorkflowOperationValidator<bool>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSmsCheckAdminTrendoo(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPSmsCheckAdminTrendoo(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
