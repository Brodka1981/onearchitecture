using Aruba.DAL.Common;
using Aruba.Infrastructure.DAL.Contexts;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaConfigReadDAL : DalBase
    {
        #region Fields

        private string arubaConfigContextConnectionString;
        private Lazy<ArubaInfrastructureConfigEntities> arubaConfigContext;

        #endregion Fields

        #region Properties

        private ArubaInfrastructureConfigEntities ArubaInfrastructureConfigContextFactory()
        {
            return new ArubaInfrastructureConfigEntities(arubaConfigContextConnectionString);
        }

        public ArubaInfrastructureConfigEntities Context
        {
            get { return arubaConfigContext.Value; }
        }

        #endregion Properties

        public ArubaConfigReadDAL()
            : base("ArubaConfig")
        {
            var infrastructureContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureConfigEntities.Metadata
            };

            arubaConfigContextConnectionString = infrastructureContextConnStrBuilder.ToString();
            arubaConfigContext = new Lazy<ArubaInfrastructureConfigEntities>(ArubaInfrastructureConfigContextFactory);
        }
    }
}
