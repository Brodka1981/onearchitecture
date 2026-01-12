using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFInvoice
{
    public class WFSetCustomerAreaInvoiceData : WorkflowBase<DTO.SetCustomerAreaInvoiceDataRequest, bool, NullWorkflowOperationValidator<DTO.SetCustomerAreaInvoiceDataRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSetCustomerAreaInvoiceData(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSetCustomerAreaInvoiceData(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }
    }
}
