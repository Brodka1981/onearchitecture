namespace Aruba.Business.Notifications.Model.DTO
{
    public class DeleteNotificationTemplate
    {
        public int NotificationID { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public string Note { get; set; }
    }
}
