using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPDeleteTemplate : OperationBase<DTO.PassiveInvoiceDeleteTemplateRequest, ReadModel.PassiveInvoiceDeleteTemplateResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceDeleteTemplateRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPDeleteTemplate(DTO.PassiveInvoiceDeleteTemplateRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceDeleteTemplateResponse();

            try
            {
                deliveryModelInterface.PassiveInvoiceDeleteTemplate(Parameter.Id, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_DELETETEMPLATE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
