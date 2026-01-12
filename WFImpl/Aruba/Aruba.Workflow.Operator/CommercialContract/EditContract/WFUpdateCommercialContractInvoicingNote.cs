using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFUpdateCommercialContractInvoicingNote : WorkflowBase<DTO.UpdateCommercialContractInvoicingNoteRequest, ReadModel.UpdateCommercialContractInvoicingNoteResult, NullWorkflowOperationValidator<DTO.UpdateCommercialContractInvoicingNoteRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFUpdateCommercialContractInvoicingNote(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPUpdateCommercialContractInvoicingNote(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}