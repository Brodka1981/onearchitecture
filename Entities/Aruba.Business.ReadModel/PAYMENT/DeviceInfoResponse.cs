using System;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class DeviceInfoResponse
    {
        public PaymentDeviceStatus State { get; set; }
        public string Description { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class DeviceInfoResponse<T> : DeviceInfoResponse
    {
        public T Metedata { get; set; }
    }

    public class MandateDeviceInfoResponse
    {
        public DateTime? StoredDatetime { get; set; }
        public DateTime? CancelledDatetime { get; set; }
        public DateTime? ExpiredDatetime { get; set; }
        public string DebitorName { get; set; }
        public string DebitorIban { get; set; }
        public string MandateType { get; set; }
        public string PaymentFrequency { get; set; }
        public DateTime? LastRequestedPaymentDate { get; set; }
        public string PreSignedDocumentUrl { get; set; }
    }
}
