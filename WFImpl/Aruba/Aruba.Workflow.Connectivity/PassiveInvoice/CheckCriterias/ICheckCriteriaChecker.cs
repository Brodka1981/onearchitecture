using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias
{
    public interface ICheckCriteriaChecker
    {
        ReconciliateRowResult Check(InvoiceItemContext invoiceItemContext);
    }
}
