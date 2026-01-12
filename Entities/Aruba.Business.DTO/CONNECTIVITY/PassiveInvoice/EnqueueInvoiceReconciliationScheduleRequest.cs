namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class EnqueueInvoiceReconciliationScheduleRequest
    {
        public int InvoiceId { get; set; }
        public string OperatorName { get; set; }
    }
}
