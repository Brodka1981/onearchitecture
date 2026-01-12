using Aruba.Managment.DAL.Contexts;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Managment.DAL.FullDAL
{
    public class ArubaConnectivityAddressesFullDAL : ReadDAL.ArubaConnectivityAddressesReadDAL
    {
        ArubaConnectivityAddressesEntities arubaConnectivityAddressesModel;

        public ArubaConnectivityAddressesFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaDeliveryEntities.Metadata
            };
            arubaConnectivityAddressesModel = new ArubaConnectivityAddressesEntities(connectionStringBuilder.ToString());
        }
    }
}
