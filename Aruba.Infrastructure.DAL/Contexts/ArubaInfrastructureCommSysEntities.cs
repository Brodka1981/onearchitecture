namespace Aruba.Infrastructure.DAL.Contexts
{
    public partial class ArubaInfrastructureCommSysEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaInfrastructureCommSys.csdl|res://*/Contexts.ArubaInfrastructureCommSys.ssdl|res://*/Contexts.ArubaInfrastructureCommSys.msl";

        public ArubaInfrastructureCommSysEntities(string connectionString)
            : base(connectionString)
        { }

    }
}
