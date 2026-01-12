using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class CancelInvoiceReconciliationScheduleValidator : ApiControllerValidatorBase<DTO.CancelInvoiceReconciliationScheduleRequest>
    {
        public CancelInvoiceReconciliationScheduleValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.CancelInvoiceReconciliationScheduleRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.InvoiceId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEIDNOTSPECIFIED);
            }

            var invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(request.InvoiceId);
            if (invoice == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICENOTEXIST);
            }

            if (!invoice.LastReconciliationExecutionId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_LASTRECONCILIATIONEXECUTIONNOTEXIST);
            }

            var execution = deliveryReadModelInterface.PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
            if (execution == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_EXECUTIONNOTEXIST);
            }

            if ((PassiveInvoiceReconciliationExecutionStatus)execution.ExecutionStatusId != PassiveInvoiceReconciliationExecutionStatus.Scheduled)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_STATUSSCHEDULER_MISMATCH);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);
        }
    }
}