using System;
using System.Data.Entity.Core.EntityClient;
using Aruba.DAL.Common;
using Aruba.Notifications.DAL.Contexts;

namespace Aruba.Notifications.DAL
{
    public class ArubaMessageBrokerReadDAL : DalBase
    {
        #region Fields

        private string arubaMessageBrokerContextConnectionString;
        private Lazy<Notifications_ArubaMessageBrokerEntities> arubaMessageBrokerContext;

        #endregion Fields

        #region Properties

        private Notifications_ArubaMessageBrokerEntities ArubaMessageBrokerContextFactory()
        {
            return new Notifications_ArubaMessageBrokerEntities(arubaMessageBrokerContextConnectionString);
        }

        public Notifications_ArubaMessageBrokerEntities Context
        {
            get { return arubaMessageBrokerContext.Value; }
        }

        #endregion Properties

        public ArubaMessageBrokerReadDAL()
            : base("ArubaMessageBroker")
        {
            var infrastructureContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = Notifications_ArubaMessageBrokerEntities.Metadata
            };

            arubaMessageBrokerContextConnectionString = infrastructureContextConnStrBuilder.ToString();
            arubaMessageBrokerContext = new Lazy<Notifications_ArubaMessageBrokerEntities>(ArubaMessageBrokerContextFactory);
        }
    }
}
