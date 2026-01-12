using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice
{
    public class WFExportInvoiceDisputeReport : WorkflowBase<DTO.ExportInvoiceDisputeReportParameters, ReadModel.ExportInvoiceDisputeReportResult, NullWorkflowOperationValidator<DTO.ExportInvoiceDisputeReportParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFExportInvoiceDisputeReport(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPExportInvoiceDisputeReport(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
