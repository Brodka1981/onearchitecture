using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPDeleteInvoice : OperationBase<DTO.PassiveInvoiceDeleteInvoiceRequest, ReadModel.PassiveInvoiceDeleteInvoiceResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceDeleteInvoiceRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPDeleteInvoice(DTO.PassiveInvoiceDeleteInvoiceRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceDeleteInvoiceResponse();

            try
            {
                deliveryModelInterface.PassiveInvoiceDeleteInvoice(Parameter.Id);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_DELETEINVOICE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
