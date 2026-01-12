namespace Aruba.Business.Notifications.Model.DTO
{
    public class SendNotificationTemplateDraft
    {
        public int NotificationTemplateDraftId { get; set; }
        public string Address { get; set; }
        public SendNotificationParametersCollection Parameters { get; set; }
    }
}
