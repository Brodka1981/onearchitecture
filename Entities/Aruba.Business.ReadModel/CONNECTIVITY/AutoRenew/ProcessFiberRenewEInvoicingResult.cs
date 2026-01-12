using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberRenewEInvoicingResult
    {
        public bool IsCompleted { get; set; }
        public List<string> ProcessingDetails { get; set; }
    }
}