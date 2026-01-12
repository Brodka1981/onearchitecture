using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberDeletePaymentDeviceCustomerNotificationResult
    {
        public List<FiberDeletePaymentDeviceCustomerNotificationResultDetail> Details { get; set; }
    }

    public class FiberDeletePaymentDeviceCustomerNotificationResultDetail
    {
        public int ServiceId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}