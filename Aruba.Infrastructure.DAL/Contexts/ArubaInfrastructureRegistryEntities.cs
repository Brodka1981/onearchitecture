namespace Aruba.Infrastructure.DAL.Contexts
{
    public partial class ArubaInfrastructureRegistryEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaInfrastructureRegistry.csdl|res://*/Contexts.ArubaInfrastructureRegistry.ssdl|res://*/Contexts.ArubaInfrastructureRegistry.msl";

        public ArubaInfrastructureRegistryEntities(string connectionString)
            : base(connectionString)
        { }

    }
}
