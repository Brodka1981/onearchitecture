namespace Aruba.Notifications.DAL.Contexts
{
    public partial class ArubaNotificationsEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaNotifications.csdl|res://*/Contexts.ArubaNotifications.ssdl|res://*/Contexts.ArubaNotifications.msl";

        public ArubaNotificationsEntities(string connectionString)
            : base(connectionString)
        { }
    }
}
