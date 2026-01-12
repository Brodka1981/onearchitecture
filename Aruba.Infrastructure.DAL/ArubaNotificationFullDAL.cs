using System.Data.Entity.Core.EntityClient;
using Aruba.Infrastructure.DAL.Contexts;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaNotificationFullDAL : ArubaNotificationReadDAL
    {
        ArubaInfrastructureNotificationEntities managementModel;

        public ArubaNotificationFullDAL()
            : base()
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureNotificationEntities.Metadata
            };
            managementModel = new ArubaInfrastructureNotificationEntities(managementContextConnStrBuilder.ToString());
        }
    }
}
