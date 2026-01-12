namespace Aruba.Infrastructure.DAL.Contexts
{
    public partial class ArubaInfrastructureWebApiLogEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaInfrastructureWebApiLog.csdl|res://*/Contexts.ArubaInfrastructureWebApiLog.ssdl|res://*/Contexts.ArubaInfrastructureWebApiLog.msl";

        public ArubaInfrastructureWebApiLogEntities(string connectionString)
            : base(connectionString)
        { }

    }
}
