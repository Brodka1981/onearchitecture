using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SendExpiredReminderRequest
    {
        public SendExpiredReminderRequest()
        { }

        public IEnumerable<int> DaysToExpiration { get; set; }
    }
}
