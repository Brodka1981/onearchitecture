using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFUpdateCustomerCore : WFCustomerBase<UpdateCustomerValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFUpdateCustomerCore(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPUpdateCustomerCore(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            base.InsertContractSignatures();
            base.SendMailGDPR();
        }

        public override int GetCustomerIdLoginTechnorail()
        {
            return UserContext.IDLoginTechnorail.Value;
        }

        public override int GetCustomerIdAnagraficaTechnorail()
        {
            return UserContext.IDAnagraficaTechnorail.Value;
        }
    }
}