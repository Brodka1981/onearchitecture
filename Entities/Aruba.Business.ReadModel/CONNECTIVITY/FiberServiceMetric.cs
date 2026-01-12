using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceMetric
    {
        public int ServiceId { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public string ResourceId { get; set; }
        public string OrderCodeOlo { get; set; }
        public DateTime ArubaOrderDate { get; set; }
        public DateTime? ArubaActivationRequestDate { get; set; }
        public DateTime? ArubaActivationCompleteDate { get; set; }
        public DateTime? ProviderActivationRequestDate { get; set; }
        public DateTime? ProviderActivationCompleteDate { get; set; }
        public DateTime? AgreedActivationCompleteDate { get; set; }
        public int? ProviderActivationDurationDays { get; set; }
        public int? ArubaActivationDurationDays { get; set; }
        public int? ProviderActivationDelayDays { get; set; }
        public int? ArubaActivationDelayDays { get; set; }
        public bool? IsProviderActivationWithinSla { get; set; }
        public bool? IsArubaActivationWithinSla { get; set; }
        public bool? IsPerformanceMeasurable { get; set; }
        public int? ActivationDurationDays { get; set; }
        public int? ProviderPerformance { get; set; }
        public int? NetPerformance { get; set; }
        public int? ProviderSuspensionDays { get; set; }
        public int? OloSuspensionDays { get; set; }
        public int? OloDacDelayDays { get; set; }
        public string AreaCode { get; set; }
    }
}
