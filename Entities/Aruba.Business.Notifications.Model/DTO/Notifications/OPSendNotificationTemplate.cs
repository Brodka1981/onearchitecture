namespace Aruba.Business.Notifications.Model.DTO
{
    public sealed class OPSendNotificationTemplate : OPSendNotificationBase
    {
        public int? MasterTemplateID { get; set; }
        public int NotificationID { get; set; }
    }
}
