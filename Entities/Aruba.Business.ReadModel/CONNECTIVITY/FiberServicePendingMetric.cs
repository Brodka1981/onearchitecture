using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServicePendingMetric
    {
        public int ServiceId { get; set; }
        public DateTime? ArubaActivationRequestDate { get; set; }
        public DateTime? ArubaActivationCompleteDate { get; set; }
        public DateTime? ProviderActivationCompleteDate { get; set; }
        public DateTime? AgreedActivationCompleteDate { get; set; }
        public int? ProviderActivationDurationDays { get; set; }
        public int? ArubaActivationDurationDays { get; set; }
        public int? ProviderActivationDelayDays { get; set; }
        public int? ArubaActivationDelayDays { get; set; }
        public DateTime? LastUpdateDateUtc { get; set; }
        public bool IsFinalized { get; set; }
        public string Errors { get; set; }
    }
}
