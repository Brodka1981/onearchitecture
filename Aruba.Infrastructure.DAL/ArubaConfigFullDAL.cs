using Aruba.Infrastructure.DAL.Contexts;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaConfigFullDAL : Aruba.Infrastructure.DAL.ArubaConfigReadDAL
    {
        ArubaInfrastructureConfigEntities configModel;

        public ArubaConfigFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureConfigEntities.Metadata
            };
            configModel = new ArubaInfrastructureConfigEntities(connectionStringBuilder.ToString());
        }
    }
}
