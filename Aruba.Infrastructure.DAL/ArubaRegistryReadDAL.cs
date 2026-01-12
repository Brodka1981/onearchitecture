using Aruba.DAL.Common;
using Aruba.Infrastructure.DAL.Contexts;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaRegistryReadDAL : DalBase
    {
        #region Fields

        private string arubaRegistryContextConnectionString;
        private Lazy<ArubaInfrastructureRegistryEntities> arubaRegistryContext;

        #endregion Fields

        #region Properties

        private ArubaInfrastructureRegistryEntities ArubaInfrastructureRegistryContextFactory()
        {
            return new ArubaInfrastructureRegistryEntities(arubaRegistryContextConnectionString);
        }

        public ArubaInfrastructureRegistryEntities Context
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
                Metadata = ArubaInfrastructureRegistryEntities.Metadata
            };

            arubaRegistryContextConnectionString = infrastructureContextConnStrBuilder.ToString();
            arubaRegistryContext = new Lazy<ArubaInfrastructureRegistryEntities>(ArubaInfrastructureRegistryContextFactory);
        }
    }
}
