using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberXboxGamePassVouchersResult
    {
        public int Enqueued { get; set; }
        public int Unpaid { get; set; }
        public int Errors { get; set; }
        public List<ProcessFiberXboxGamePassVouchersProcessingResult> Details { get; set; }
    }

    public class ProcessFiberXboxGamePassVouchersProcessingResult
    {
        public int? VoucherId { get; set; }
        public string Details { get; set; }
    }
}