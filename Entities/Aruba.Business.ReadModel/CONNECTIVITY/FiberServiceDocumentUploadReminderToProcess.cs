using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceDocumentUploadReminderToProcess
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public DateTime ActivationOrderConfirmedOnUtc { get; set; }
    }
}