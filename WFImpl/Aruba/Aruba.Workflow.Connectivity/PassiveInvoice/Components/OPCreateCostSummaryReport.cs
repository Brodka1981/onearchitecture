using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPCreateCostSummaryReport : OperationBase<DTO.PassiveInvoiceCreateCostSummaryReportRequest, ReadModel.PassiveInvoiceCreateCostSummaryReportResult, NullWorkflowOperationValidator<DTO.PassiveInvoiceCreateCostSummaryReportRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPCreateCostSummaryReport(DTO.PassiveInvoiceCreateCostSummaryReportRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceCreateCostSummaryReportResult();

            try
            {
                if (Parameter.Force == true)
                {
                    var report = deliveryReadModelInterface.GetFiberServiceCostSummaryReports(yearFrom: Parameter.Year, yearTo: Parameter.Year, monthFrom: Parameter.Month, monthTo: Parameter.Month).CostSummaryReports.FirstOrDefault();
                    
                    if (report != null)
                    {
                        deliveryModelInterface.DeleteFiberServiceCostSummaryReport(report.CostSummaryReportId);
                    }
                }

                Result.CostSummaryReportId = deliveryModelInterface.AddFiberServiceCostSummaryReport(DateTime.UtcNow, Parameter.Year, Parameter.Month, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_INSERTCOSTSUMMARYREPORT, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
