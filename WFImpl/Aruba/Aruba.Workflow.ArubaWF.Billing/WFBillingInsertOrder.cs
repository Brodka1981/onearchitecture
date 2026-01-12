using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aruba.Business.Billing.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Billing
{
    public class WFBillingInsertOrder : WorkflowBase<Order, bool, NullWorkflowOperationValidator<Order>>
    {
        public override bool CanReverse
        {
            get { return false; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFBillingInsertOrder(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPBillingInsertOrder(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }


        public override void ExecuteNextWorkflowAsync()
        {

        }
    }

}
