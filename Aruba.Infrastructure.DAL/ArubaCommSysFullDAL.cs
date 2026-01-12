using Aruba.Infrastructure.DAL.Contexts;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaCommSysFullDAL : Aruba.Infrastructure.DAL.ArubaCommSysReadDAL
    {
        ArubaInfrastructureCommSysEntities commSysModel;

        public ArubaCommSysFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureCommSysEntities.Metadata
            };
            commSysModel = new ArubaInfrastructureCommSysEntities(connectionStringBuilder.ToString());
        }


    }
}
