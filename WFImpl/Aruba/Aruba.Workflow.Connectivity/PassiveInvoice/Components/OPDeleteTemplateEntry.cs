using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPDeleteTemplateEntry : OperationBase<DTO.PassiveInvoiceDeleteTemplateEntryRequest, ReadModel.PassiveInvoiceDeleteTemplateEntryResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceDeleteTemplateEntryRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPDeleteTemplateEntry(DTO.PassiveInvoiceDeleteTemplateEntryRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceDeleteTemplateEntryResponse();

            var templateEntry = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntry(Parameter.Id);
            var invoicesToReset = InvoiceHelpers.GetInvoicesToResetFromTemplateId(deliveryReadModelInterface, templateEntry.PassiveInvoiceTemplateId);
            List<PassiveInvoiceDetail> invoicesExecutionToReset = new List<PassiveInvoiceDetail>();
            foreach (var invoice in invoicesToReset)
            {
                invoicesExecutionToReset.Add(InvoiceHelpers.GetInvoiceExecutionToReset(deliveryReadModelInterface, invoice.PassiveInvoiceId));
            }

            deliveryModelInterface.BeginTransaction();

            try
            {
                deliveryModelInterface.PassiveInvoiceDeleteTemplateEntryMatchCriterias(Parameter.Id);
                deliveryModelInterface.PassiveInvoiceDeleteTemplateEntryExclusions(Parameter.Id);
                deliveryModelInterface.PassiveInvoiceDeleteTemplateEntry(Parameter.Id, Parameter.OperatorName);
                deliveryModelInterface.PassiveInvoiceDeleteTemplateEntryCheckCriteriaParameters(Parameter.Id);

                foreach (var invoiceExecutionToReset in invoicesExecutionToReset)
                {
                    InvoiceHelpers.ResetInvoiceExecutions(deliveryModelInterface, invoiceExecutionToReset);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_DELETETEMPLATEENTRY, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
