using Aruba.DAL.Common;
using Aruba.Infrastructure.DAL.Contexts;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaWebApiLogReadDAL : DalBase
    {
        #region Fields

        private string arubaWebApiLogContextConnectionString;
        private Lazy<ArubaInfrastructureWebApiLogEntities> arubaWebApiLogContext;

        #endregion Fields

        #region Properties

        private ArubaInfrastructureWebApiLogEntities ArubaInfrastructureWebApiLogContextFactory()
        {
            return new ArubaInfrastructureWebApiLogEntities(arubaWebApiLogContextConnectionString);
        }

        public ArubaInfrastructureWebApiLogEntities Context
        {
            get { return arubaWebApiLogContext.Value; }
        }

        #endregion Properties

        public ArubaWebApiLogReadDAL()
            : base("ArubaWebApiLog")
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureWebApiLogEntities.Metadata
            };

            arubaWebApiLogContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaWebApiLogContext = new Lazy<ArubaInfrastructureWebApiLogEntities>(ArubaInfrastructureWebApiLogContextFactory);
        }
    }
}
