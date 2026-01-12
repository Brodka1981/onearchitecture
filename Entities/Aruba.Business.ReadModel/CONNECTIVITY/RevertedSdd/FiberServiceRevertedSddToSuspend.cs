using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceRevertedSddToSuspend
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsAutoSuspensionEnabled { get; set; }
    }
}