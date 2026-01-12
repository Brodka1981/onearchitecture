using System;
using System.Data.Entity.Core.EntityClient;
using Aruba.DAL.Common;
using Aruba.Infrastructure.DAL.Contexts;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaNotificationReadDAL : DalBase
    {
        #region Fields

        private string arubaNotificationContextConnectionString;
        private Lazy<ArubaInfrastructureNotificationEntities> arubaNotificationContext;

        #endregion Fields

        #region Properties

        private ArubaInfrastructureNotificationEntities ArubaInfrastructureNotificationContextFactory()
        {
            return new ArubaInfrastructureNotificationEntities(arubaNotificationContextConnectionString);
        }

        public ArubaInfrastructureNotificationEntities Context
        {
            get { return arubaNotificationContext.Value; }
        }

        #endregion Properties

        public ArubaNotificationReadDAL() 
            : base("ArubaNotification")
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureNotificationEntities.Metadata
            };

            arubaNotificationContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaNotificationContext = new Lazy<ArubaInfrastructureNotificationEntities>(ArubaInfrastructureNotificationContextFactory);
        }
    }
}
