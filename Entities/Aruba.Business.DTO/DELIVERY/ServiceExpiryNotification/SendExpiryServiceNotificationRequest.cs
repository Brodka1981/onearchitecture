using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SendExpiryServiceNotificationRequest
    {
        public List<ReadModel.ServiceExpiryNotificationItem> NotificationsToSend { get; set; }
        public string ChannelType { get; set; }
        public string ProductCode { get; set; }
        public string LanguageCode { get; set; }
        public string ProductTypeTag { get; set; }
        public System.Guid WindowId { get; set; }
    }
}
