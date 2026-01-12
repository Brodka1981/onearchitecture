using Aruba.Infrastructure.DAL.Contexts;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaWebApiLogFullDAL : Aruba.Infrastructure.DAL.ArubaWebApiLogReadDAL
    {
        ArubaInfrastructureWebApiLogEntities managementModel;

        public ArubaWebApiLogFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureWebApiLogEntities.Metadata
            };
            managementModel = new ArubaInfrastructureWebApiLogEntities(connectionStringBuilder.ToString());
        }


    }
}
