using Aruba.Managment.DAL.Contexts;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Managment.DAL.FullDAL
{
    public class GDPRFullDAL : ReadDAL.GDPRReadDAL
    {
        GDPREntities arubaConnectivityAddressesModel;

        public GDPRFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = GDPREntities.Metadata
            };
            arubaConnectivityAddressesModel = new GDPREntities(connectionStringBuilder.ToString());
        }
    }
}
