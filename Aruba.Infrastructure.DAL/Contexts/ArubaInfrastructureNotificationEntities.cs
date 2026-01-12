namespace Aruba.Infrastructure.DAL.Contexts
{
    public partial class ArubaInfrastructureNotificationEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaInfrastructureNotification.csdl|res://*/Contexts.ArubaInfrastructureNotification.ssdl|res://*/Contexts.ArubaInfrastructureNotification.msl";

        public ArubaInfrastructureNotificationEntities(string connectionString)
            : base(connectionString)
        { }

    }
}
