using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessVoucherNotificationsResult
    {
        public int ToProcess { get; set; }
        public int Sent { get; set; }
        public int Failed { get; set; }
        public List<ProcessVoucherNotificationDetail> Details { get; set; }
    }

    public class ProcessVoucherNotificationDetail
    {
        public int FiberServiceVoucherId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}
