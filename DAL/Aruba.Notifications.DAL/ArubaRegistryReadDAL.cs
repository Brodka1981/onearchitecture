using System;
using System.Data.Entity.Core.EntityClient;
using Aruba.DAL.Common;
using Aruba.Notifications.DAL.Contexts;

namespace Aruba.Notifications.DAL
{
    public class ArubaRegistryReadDAL : DalBase
    {
        #region Fields

        private string arubaRegistryContextConnectionString;
        private Lazy<Notifications_ArubaRegistryEntities> arubaRegistryContext;

        #endregion Fields

        #region Properties

        private Notifications_ArubaRegistryEntities ArubaRegistryContextFactory()
        {
            return new Notifications_ArubaRegistryEntities(arubaRegistryContextConnectionString);
        }

        public Notifications_ArubaRegistryEntities Context
        {
            get { return arubaRegistryContext.Value; }
        }

        #endregion Properties

        public ArubaRegistryReadDAL()
            : base("ArubaRegistry")
        {
            var infrastructureContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = Notifications_ArubaRegistryEntities.Metadata
            };

            arubaRegistryContextConnectionString = infrastructureContextConnStrBuilder.ToString();
            arubaRegistryContext = new Lazy<Notifications_ArubaRegistryEntities>(ArubaRegistryContextFactory);
        }
    }
}
