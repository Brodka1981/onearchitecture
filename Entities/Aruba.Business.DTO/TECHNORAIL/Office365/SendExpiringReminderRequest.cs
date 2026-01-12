using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SendExpiringReminderRequest
    {
        public SendExpiringReminderRequest()
        { }

        public IEnumerable<NotificationConfiguration> NotificationConfiguration { get; set; }
    }

    public class NotificationConfiguration
    {
        public int DaysToExpiration { get; set; }
        public int NotificationTypeID { get; set; }
    }
}