using System;

namespace Aruba.Business.ReadModel
{
    public class EsecurityErrorNotification
    {
        public int OrderId { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? ServiceId { get; set; }
        public string Email { get; set; }
        public string MultiOrderId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerLastNameOrBusinessName { get; set; }
        public string ProductName { get; set; }
    }

    public class EsecurityErrorNotificationSetUp
    {
        public string ErrMessageBackend { get; set; }
        public EsecurityErrorNotification ErrorNotification { get; set; }
    }
}
