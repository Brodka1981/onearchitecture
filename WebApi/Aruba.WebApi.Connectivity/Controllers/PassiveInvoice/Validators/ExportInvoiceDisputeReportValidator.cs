using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class ExportInvoiceDisputeReportValidator : ApiControllerValidatorBase<DTO.ExportInvoiceDisputeReportParameters>
    {
        public ExportInvoiceDisputeReportValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ExportInvoiceDisputeReportParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.InvoiceId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEIDNOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            var invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(request.InvoiceId);
            if (invoice == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICENOTEXIST);
            }

            if (invoice.LastReconciliationExecutionId.HasValue)
            {
                var execution = deliveryReadModelInterface.PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
                if (execution != null)
                {
                    if ((PassiveInvoiceReconciliationExecutionStatus)execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Scheduled ||
                        (PassiveInvoiceReconciliationExecutionStatus)execution.ExecutionStatusId == PassiveInvoiceReconciliationExecutionStatus.Running)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_STATUSSCHEDULER_MISMATCH);
                    }
                }
            }
        }
    }
}