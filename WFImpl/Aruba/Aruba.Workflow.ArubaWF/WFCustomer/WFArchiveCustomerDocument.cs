using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFArchiveCustomerDocument : WorkflowBase<ArchiveCustomerDocumentRequest, bool, WFArchiveCustomerDocumentValidator>
    {
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public WFArchiveCustomerDocument(MessageBrokerRequest request) : base(request)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPArchiveCustomerDocument(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}