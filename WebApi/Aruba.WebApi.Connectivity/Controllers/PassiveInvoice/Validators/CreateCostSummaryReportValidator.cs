using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class CreateCostSummaryReportValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceCreateCostSummaryReportRequest>
    {
        public CreateCostSummaryReportValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceCreateCostSummaryReportRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            var report = deliveryReadModelInterface.GetFiberServiceCostSummaryReports(yearFrom: request.Year, yearTo: request.Year, monthFrom: request.Month, monthTo: request.Month).CostSummaryReports.FirstOrDefault();

            if (report != null && report.CostSummaryReportStatus == Business.ReadModel.Enums.FiberServiceCostSummaryReportStatuses.Closed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTISCLOSED);
            }

            var reportAlredyExist = report != null;

            if (reportAlredyExist && request.Force != true)
            { 
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTALREDYEXISTANDISCLOSED);
            }


            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);
        }
    }
}
