using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceRenewInfo
    {
        public int? AutoPaymentDeviceId { get; set; }
        public DeviceType? AutoPaymentDeviceType { get; set; }
        public bool? AutoPaymentEnabled { get; set; }
        public bool IsLastOrderPaid { get; set; }
        public DateTime LastOrderDate { get; set; }
        public string BillingRateCode { get; set; }
        public bool IsStandardBillingRate { get; set; }
    }
}