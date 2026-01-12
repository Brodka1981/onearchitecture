using Aruba.DAL.Common;
using Aruba.Managment.DAL.Contexts;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Managment.DAL.ReadDAL
{
    public class ArubaConnectivityAddressesReadDAL : DalBase
    {
        private string arubaConnectivityAddressesConnectionString;
        private Lazy<ArubaConnectivityAddressesEntities> arubaConnectivityAddressesContext;

        private ArubaConnectivityAddressesEntities ArubaConnectivityAddressesFactory()
        {
            return new ArubaConnectivityAddressesEntities(arubaConnectivityAddressesConnectionString);
        }

        public ArubaConnectivityAddressesEntities Context
        {
            get { return arubaConnectivityAddressesContext.Value; }
        }

        public ArubaConnectivityAddressesReadDAL()
            : base("ArubaConnectivityAddressesEntities")
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaConnectivityAddressesEntities.Metadata
            };

            arubaConnectivityAddressesConnectionString = managementContextConnStrBuilder.ToString();
            arubaConnectivityAddressesContext = new Lazy<ArubaConnectivityAddressesEntities>(ArubaConnectivityAddressesFactory);
        }
    }
}
