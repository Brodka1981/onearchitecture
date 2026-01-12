namespace Aruba.Business.Notifications.Model.DTO
{
    public sealed class OPSendNotification : OPSendNotificationBase
    {
        public long? DeliveryDataID { get; set; }
        public long? NotificationEventID { get; set; }
    }
}
