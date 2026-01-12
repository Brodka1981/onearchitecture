using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.PassiveInvoice
{
    public class WFProcessCostSummaryReport : WorkflowBase<DTO.PassiveInvoiceProcessCostSummaryReportRequest, ReadModel.PassiveInvoiceProcessCostSummaryReportResult, NullWorkflowOperationValidator<DTO.PassiveInvoiceProcessCostSummaryReportRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessCostSummaryReport(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPProcessCostSummaryReport(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
