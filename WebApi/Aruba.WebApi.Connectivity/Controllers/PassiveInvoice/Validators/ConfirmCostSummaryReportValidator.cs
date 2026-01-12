using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class ConfirmCostSummaryReportValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceConfirmCostSummaryReportRequest>
    {
        public ConfirmCostSummaryReportValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceConfirmCostSummaryReportRequest request)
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

            var fiberServiceCostSummaryReportInvoiceFiles = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFiles(request.CostSummaryReportId);
            var atLeastOneFileIsProcessed = fiberServiceCostSummaryReportInvoiceFiles.Where(w => w.CostSummaryReportInvoiceFileStatus == Business.ReadModel.Enums.FiberServiceCostSummaryReportInvoiceFileStatuses.Processed).Count() > 0;

            if (!atLeastOneFileIsProcessed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTATLEASTONEFILEMUSTBEPROCESSED);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);
        }
    }
}
