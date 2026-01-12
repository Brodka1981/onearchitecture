namespace Aruba.Business.Notifications.Model.DTO
{
    public class DeleteNotificationTemplateInternal
    {
        public int NotificationID { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public bool IsScoped { get; set; }
        public string Note { get; set; }
    }
}
