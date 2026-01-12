using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPEnqueueInvoiceReconciliationSchedule : OperationBase<DTO.EnqueueInvoiceReconciliationScheduleRequest, ReadModel.EnqueueInvoiceReconciliationScheduleResponse, NullWorkflowOperationValidator<DTO.EnqueueInvoiceReconciliationScheduleRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPEnqueueInvoiceReconciliationSchedule(DTO.EnqueueInvoiceReconciliationScheduleRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.EnqueueInvoiceReconciliationScheduleResponse();

            try
            {
                deliveryModelInterface.PassiveInvoiceCreateInvoiceExecution(Parameter.InvoiceId, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_ENQUEUEINVOICERECONCILIATIONSCHEDULE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
