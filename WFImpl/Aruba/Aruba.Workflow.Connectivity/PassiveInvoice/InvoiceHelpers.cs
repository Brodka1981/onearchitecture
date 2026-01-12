using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Connectivity.PassiveInvoice
{
    public static class InvoiceHelpers
    {
        public static IEnumerable<PassiveInvoiceGetInvoice> GetInvoicesToResetFromTemplateId(DELIVERY_ReadModelInterface deliveryReadModelInterface, int templateId)
        {
            if (!deliveryReadModelInterface.PassiveInvoiceTemplateShouldResetInvoices(templateId))
            {
                return Enumerable.Empty<PassiveInvoiceGetInvoice>();
            }

            return deliveryReadModelInterface.PassiveInvoiceGetInvoices(templateId: templateId);
        }

        // OP02
        public static void ResetInvoiceExecutions(DELIVERY_ModelInterface deliveryModelInterface, PassiveInvoiceDetail oggettoDaLavorare)
        {
            oggettoDaLavorare.Executions.ForEach(e => deliveryModelInterface.PassiveInvoiceDeleteExecutions(e.PassiveInvoiceReconciliationExecutionId));

            deliveryModelInterface.PassiveInvoiceUpdateInvoiceReconciliationStatus(oggettoDaLavorare.InvoiceId,
               PassiveInvoiceReconciliationStatus.ToBeReconciliate, null, null);

            foreach (var item in oggettoDaLavorare.Items)
            {
                deliveryModelInterface.PassiveInvoiceUpdateInvoiceItemReconciliationStatus(item.PassiveInvoiceItemId, null,
                    PassiveInvoiceReconciliationStatus.ToBeReconciliate, null, null, null, null);
            }
        }

        public static PassiveInvoiceDetail GetInvoiceExecutionToReset(DELIVERY_ReadModelInterface deliveryReadModelInterface, int invoiceId)
        {
            PassiveInvoiceDetail invoiceExecution = new PassiveInvoiceDetail();
            invoiceExecution.InvoiceId = invoiceId;
            invoiceExecution.Executions = deliveryReadModelInterface.PassiveInvoiceGetInvoiceExecutions(invoiceId);
            invoiceExecution.Items = deliveryReadModelInterface.PassiveInvoiceGetInvoiceItems(invoiceId);
            return invoiceExecution;
        }
    }
}
