using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice
{
    public class WFUpdateInvoice : WorkflowBase<DTO.PassiveInvoiceUpdateInvoiceRequest, ReadModel.PassiveInvoiceUpdateInvoiceResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceUpdateInvoiceRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFUpdateInvoice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPUpdateInvoice(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
