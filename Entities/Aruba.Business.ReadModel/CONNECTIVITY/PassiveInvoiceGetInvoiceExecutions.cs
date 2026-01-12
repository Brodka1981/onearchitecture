using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetInvoiceExecutions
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
