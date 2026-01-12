using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class EnqueueInvoiceReconciliationScheduleValidator : ApiControllerValidatorBase<DTO.EnqueueInvoiceReconciliationScheduleRequest>
    {
        public EnqueueInvoiceReconciliationScheduleValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.EnqueueInvoiceReconciliationScheduleRequest request)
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

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);
        }
    }
}