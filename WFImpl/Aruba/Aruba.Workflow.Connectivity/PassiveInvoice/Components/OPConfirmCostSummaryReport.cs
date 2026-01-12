using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPConfirmCostSummaryReport : OperationBase<DTO.PassiveInvoiceConfirmCostSummaryReportRequest, ReadModel.PassiveInvoiceConfirmCostSummaryReportResult, NullWorkflowOperationValidator<DTO.PassiveInvoiceConfirmCostSummaryReportRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPConfirmCostSummaryReport(DTO.PassiveInvoiceConfirmCostSummaryReportRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceConfirmCostSummaryReportResult();

            try
            {
                deliveryModelInterface.SetFiberServiceCostSummaryReportClosed(Parameter.CostSummaryReportId);
                deliveryModelInterface.SetFiberServiceCostSummaryReportModified(Parameter.CostSummaryReportId, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_DELETECOSTSUMMARYREPORT, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
