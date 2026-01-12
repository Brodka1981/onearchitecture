using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPCancelInvoiceReconciliationSchedule : OperationBase<DTO.CancelInvoiceReconciliationScheduleRequest, ReadModel.CancelInvoiceReconciliationScheduleResponse, NullWorkflowOperationValidator<DTO.CancelInvoiceReconciliationScheduleRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPCancelInvoiceReconciliationSchedule(DTO.CancelInvoiceReconciliationScheduleRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.CancelInvoiceReconciliationScheduleResponse();

            try
            {
                var invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(Parameter.InvoiceId);
                var execution = deliveryReadModelInterface.PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
                deliveryModelInterface.PassiveInvoiceCancelInvoiceExecution(execution.PassiveInvoiceReconciliationExecutionId, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_CANCELINVOICERECONCILIATIONSCHEDULE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}

