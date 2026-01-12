namespace Aruba.Infrastructure.DAL.Contexts
{
    public partial class ArubaInfrastructureMessageBrokerEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaInfrastructureMessageBroker.csdl|res://*/Contexts.ArubaInfrastructureMessageBroker.ssdl|res://*/Contexts.ArubaInfrastructureMessageBroker.msl";

        public ArubaInfrastructureMessageBrokerEntities(string connectionString)
            : base(connectionString)
        { }

    }
}
