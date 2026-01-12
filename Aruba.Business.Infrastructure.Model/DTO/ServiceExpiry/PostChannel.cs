
namespace Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry
{
    public class PostChannel
    {
        public string ChannelType { get; set; }
        public string ProductCode { get; set; }
        public string AN2CompanyId { get; set; }
        public string AN2ServiceType { get; set; }
        public string AN2NotificationTypeSingle { get; set; }
        public string AN2NotificationTypeMultiple { get; set; }
        public string SendOnWeekDays { get; set; }
        public string SendBetweenHours { get; set; }
        public bool IsEnabled { get; set; }
    }
}
