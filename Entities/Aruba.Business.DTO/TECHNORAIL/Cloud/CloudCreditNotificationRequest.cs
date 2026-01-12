using System;

namespace Aruba.Business.DTO
{
    public class CloudCreditNotificationRequest
    {
        public string EventGuid { get; set; }
        public DateTime? EventDateTime { get; set; }
        public string Username { get; set; }
        public decimal? ThresholdCredit { get; set; }
        public string CreditNotificationType { get; set; }
    }
}
