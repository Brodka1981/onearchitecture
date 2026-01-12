
namespace Aruba.Business.DTO
{
    public class SendUnpaidOrderReminderRequest
    {
        public SendUnpaidOrderReminderRequest()
        { }

        public int SendFrequencyDays { get; set; }
        public int StartDaysFromOrder { get; set; }
        public int EndDaysFromOrder { get; set; }
    }
}
