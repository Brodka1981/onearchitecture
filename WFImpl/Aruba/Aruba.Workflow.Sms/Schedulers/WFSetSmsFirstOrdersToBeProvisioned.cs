using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Sms
{
    public class WFSetSmsFirstOrdersToBeProvisioned : WorkflowBase<SetSmsOrdersToBeProvisioned, SetSmsOrderToProvisionResult, NullWorkflowOperationValidator<SetSmsOrdersToBeProvisioned>>
    {
        public WFSetSmsFirstOrdersToBeProvisioned(MessageBrokerRequest message)
            : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OpGetSmsFirstOrderToProvision(this.Parameter));
            steps.Add(new OpSetSmsOrderToProvision(new SetSmsOrderToProvisionResult()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    {
                        var currentStep = operation as OpSetSmsOrderToProvision;

                        var previousParameter = (previousOperation as OpGetSmsFirstOrderToProvision).Result;

                        currentStep.Parameter.Orders = previousParameter.Orders;
                        break;
                    }
            }
        }

        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }
    }
}
