namespace Aruba.Infrastructure.DAL.Contexts
{
    public partial class ArubaInfrastructureConfigEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaInfrastructureConfig.csdl|res://*/Contexts.ArubaInfrastructureConfig.ssdl|res://*/Contexts.ArubaInfrastructureConfig.msl";

        public ArubaInfrastructureConfigEntities(string connectionString)
            : base(connectionString)
        { }
    }
}
