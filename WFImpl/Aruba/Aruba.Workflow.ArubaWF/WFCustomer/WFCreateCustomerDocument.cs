using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFCreateCustomerDocument : WorkflowBase<CreateCustomerDocumentRequestInternal, int, WFCreateCustomerDocumentValidator>
    {
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public WFCreateCustomerDocument(MessageBrokerRequest request) : base(request)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCreateCustomerDocument(Parameter));

            return steps;
        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (Result > 0 && Parameter.CommitTransaction)
            {
                ArchiveCustomerDocumentRequest request = new ArchiveCustomerDocumentRequest
                {
                    CustomerDocumentId = Result,
                    LoginId = Parameter.LoginId
                };
                base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFArchiveCustomerDocument", request);
            }
        }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}