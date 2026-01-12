using Aruba.DAL.Common;
using Aruba.Infrastructure.DAL.Contexts;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaMessageBrokerReadDAL : DalBase
    {
        #region Fields

        private string arubaMessageBrokerContextConnectionString;
        private Lazy<ArubaInfrastructureMessageBrokerEntities> arubaMessageBrokerContext;

        #endregion Fields

        #region Properties

        private ArubaInfrastructureMessageBrokerEntities ArubaInfrastructureMessageBrokerContextFactory()
        {
            return new ArubaInfrastructureMessageBrokerEntities(arubaMessageBrokerContextConnectionString);
        }

        public ArubaInfrastructureMessageBrokerEntities Context
        {
            get { return arubaMessageBrokerContext.Value; }
        }

        #endregion Properties

        public ArubaMessageBrokerReadDAL()
            : base("ArubaMessageBroker")
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureMessageBrokerEntities.Metadata
            };

            arubaMessageBrokerContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaMessageBrokerContext = new Lazy<ArubaInfrastructureMessageBrokerEntities>(ArubaInfrastructureMessageBrokerContextFactory);
        }
    }
}
