using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceReconciliateResponse
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }
        public List<PassiveInvoiceReconciliateLineDetail> Details { get; set; }
    }

    public class PassiveInvoiceReconciliateLineDetail
    {
        public int ReconciliationExecutionId { get; set; }
        public int InvoiceId { get; set; }

        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
        public string ProcessingFail { get; set; }
    }

}
