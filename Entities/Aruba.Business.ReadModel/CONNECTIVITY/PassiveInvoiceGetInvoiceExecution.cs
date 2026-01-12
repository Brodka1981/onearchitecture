using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetInvoiceExecution
    {
        public int PassiveInvoiceReconciliationExecutionId { get; set; }
        public int PassiveInvoiceId { get; set; }
        public PassiveInvoiceReconciliationExecutionStatus ExecutionStatusId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ExitCode { get; set; }
        public string ExitDescription { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? CancelledOnUtc { get; set; }
        public string CancelledByUser { get; set; }
    }
}
