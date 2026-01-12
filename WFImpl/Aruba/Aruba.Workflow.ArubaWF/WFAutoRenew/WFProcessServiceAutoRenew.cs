using Aruba.Business.ReadModel;
using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFAutoRenew
{
    public abstract class WFProcessServiceAutoRenew : WorkflowBase<OrderToRenew, GetOrdersToRenewResult, WFProcessServiceAutoRenewValidator>
    {
        public WFProcessServiceAutoRenew(MessageBrokerRequest message)
            : base(message)
        { }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPAutoRenewServiceOrder(new GetOrdersToRenewResult()));
            
            return steps;
        }

        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }
    }
}
