using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice
{
    public class WFDeleteTemplateEntry : WorkflowBase<DTO.PassiveInvoiceDeleteTemplateEntryRequest, ReadModel.PassiveInvoiceDeleteTemplateEntryResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceDeleteTemplateEntryRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFDeleteTemplateEntry(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPDeleteTemplateEntry(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
