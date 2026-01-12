using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPUpdateTemplate : OperationBase<DTO.PassiveInvoiceUpdateTemplateRequest, ReadModel.PassiveInvoiceUpdateTemplateResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceUpdateTemplateRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPUpdateTemplate(DTO.PassiveInvoiceUpdateTemplateRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceUpdateTemplateResponse();

            try
            {
                var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(Parameter.Id);
                deliveryModelInterface.PassiveInvoiceUpdateTemplate(Parameter.Id, template.PassiveInvoiceTypeId, Parameter.Name, Parameter.Description, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_UPDATETEMPLATE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
