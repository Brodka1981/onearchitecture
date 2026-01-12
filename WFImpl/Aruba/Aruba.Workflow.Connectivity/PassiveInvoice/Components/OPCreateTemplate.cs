using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPCreateTemplate : OperationBase<DTO.PassiveInvoiceCreateTemplateRequest, ReadModel.PassiveInvoiceCreateTemplateResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceCreateTemplateRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPCreateTemplate(DTO.PassiveInvoiceCreateTemplateRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceCreateTemplateResponse();

            try
            {
                Result.Id = deliveryModelInterface.PassiveInvoiceInsertTemplate(Parameter.TemplateTypeId,
                    Parameter.Name, Parameter.Description, Parameter.OperatorName);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_CREATETEMPLATE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
