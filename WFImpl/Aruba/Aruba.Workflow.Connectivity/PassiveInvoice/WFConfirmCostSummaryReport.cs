using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.PassiveInvoice
{
    public class WFConfirmCostSummaryReport : WorkflowBase<DTO.PassiveInvoiceConfirmCostSummaryReportRequest, ReadModel.PassiveInvoiceConfirmCostSummaryReportResult, NullWorkflowOperationValidator<DTO.PassiveInvoiceConfirmCostSummaryReportRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFConfirmCostSummaryReport(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPConfirmCostSummaryReport(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
