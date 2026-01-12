using System;
using System.Data.Entity.Core.EntityClient;
using Aruba.DAL.Common;
using Aruba.Notifications.DAL.Contexts;

namespace Aruba.Notifications.DAL
{
    public class ArubaNotificationsReadDAL : DalBase
    {
        #region Fields

        private string arubaNotificationsContextConnectionString;
        private Lazy<ArubaNotificationsEntities> arubaNotificationsContext;

        #endregion Fields

        #region Properties

        private ArubaNotificationsEntities ArubaNotificationsContextFactory()
        {
            return new ArubaNotificationsEntities(arubaNotificationsContextConnectionString);
        }

        public ArubaNotificationsEntities Context
        {
            get { return arubaNotificationsContext.Value; }
        }

        #endregion Properties

        public ArubaNotificationsReadDAL() : 
            base("ArubaNotificationV2")
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaNotificationsEntities.Metadata
            };

            arubaNotificationsContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaNotificationsContext = new Lazy<ArubaNotificationsEntities>(ArubaNotificationsContextFactory);
        }
    }
}
