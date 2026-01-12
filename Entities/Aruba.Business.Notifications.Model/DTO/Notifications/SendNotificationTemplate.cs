namespace Aruba.Business.Notifications.Model.DTO
{
    public class SendNotificationTemplate
    {
        public int NotificationID { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public string Address { get; set; }
        public SendNotificationParametersCollection Parameters { get; set; }
    }
}
