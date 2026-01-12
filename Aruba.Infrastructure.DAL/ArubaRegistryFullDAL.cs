using Aruba.Infrastructure.DAL.Contexts;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaRegistryFullDAL : Aruba.Infrastructure.DAL.ArubaRegistryReadDAL
    {
        ArubaInfrastructureRegistryEntities registryModel;

        public ArubaRegistryFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureRegistryEntities.Metadata
            };
            registryModel = new ArubaInfrastructureRegistryEntities(connectionStringBuilder.ToString());
        }


    }
}
