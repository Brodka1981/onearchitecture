using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.IO;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class ProcessCostSummaryReportValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceProcessCostSummaryReportRequest>
    {
        public ProcessCostSummaryReportValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceProcessCostSummaryReportRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.CostSummaryReportId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTIDNOTSPECIFIED);
            }

            var fiberServiceCostSummaryReport = deliveryReadModelInterface.GetFiberServiceCostSummaryReport(request.CostSummaryReportId);

            if (fiberServiceCostSummaryReport.CostSummaryReportStatus == Business.ReadModel.Enums.FiberServiceCostSummaryReportStatuses.Closed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTISCLOSED);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);
        }
    }
}
