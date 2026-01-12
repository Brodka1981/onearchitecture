using Aruba.Infrastructure.DAL.Contexts;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaMessageBrokerFullDAL : Aruba.Infrastructure.DAL.ArubaMessageBrokerReadDAL
    {
        ArubaInfrastructureMessageBrokerEntities managementModel;

        public ArubaMessageBrokerFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureMessageBrokerEntities.Metadata
            };
            managementModel = new ArubaInfrastructureMessageBrokerEntities(connectionStringBuilder.ToString());
        }


    }
}
