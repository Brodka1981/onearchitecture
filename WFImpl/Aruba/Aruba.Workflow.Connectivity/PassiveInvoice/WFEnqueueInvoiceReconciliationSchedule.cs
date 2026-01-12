using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice
{
    public class WFEnqueueInvoiceReconciliationSchedule : WorkflowBase<DTO.EnqueueInvoiceReconciliationScheduleRequest, ReadModel.EnqueueInvoiceReconciliationScheduleResponse, NullWorkflowOperationValidator<DTO.EnqueueInvoiceReconciliationScheduleRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFEnqueueInvoiceReconciliationSchedule(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPEnqueueInvoiceReconciliationSchedule(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
