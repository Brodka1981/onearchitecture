using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

using Aruba.Business.Billing.DTO;
using Aruba.MessageBrokerSystem.Entities;


namespace Aruba.Workflow.ArubaWF.Billing
{
    public class WFBillingInsertOrderPayment: WorkflowBase<OrderPayment, bool, NullWorkflowOperationValidator<OrderPayment>>
    {
          public override bool CanReverse
        {
            get { return false; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFBillingInsertOrderPayment(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPBillingInsertOrderPayment(operationPar));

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
