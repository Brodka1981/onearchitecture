using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.PassiveInvoice
{
    public class WFUploadCostSummaryReportInvoiceFile : WorkflowBase<DTO.PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest, ReadModel.PassiveInvoiceUploadCostSummaryReportInvoiceFileResult, NullWorkflowOperationValidator<DTO.PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFUploadCostSummaryReportInvoiceFile(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPUploadCostSummaryReportInvoiceFile(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
