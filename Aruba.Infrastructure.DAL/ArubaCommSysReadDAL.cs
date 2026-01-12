using Aruba.DAL.Common;
using Aruba.Infrastructure.DAL.Contexts;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Infrastructure.DAL
{
    public class ArubaCommSysReadDAL : DalBase
    {
        #region Fields

        private string arubaCommSysContextConnectionString;
        private Lazy<ArubaInfrastructureCommSysEntities> arubaCommSysContext;

        #endregion Fields

        #region Properties

        private ArubaInfrastructureCommSysEntities ArubaInfrastructureCommSysContextFactory()
        {
            return new ArubaInfrastructureCommSysEntities(arubaCommSysContextConnectionString);
        }

        public ArubaInfrastructureCommSysEntities Context
        {
            get { return arubaCommSysContext.Value; }
        }

        #endregion Properties

        public ArubaCommSysReadDAL()
            : base("ArubaCommSys")
        {
            var infrastructureContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaInfrastructureCommSysEntities.Metadata
            };

            arubaCommSysContextConnectionString = infrastructureContextConnStrBuilder.ToString();
            arubaCommSysContext = new Lazy<ArubaInfrastructureCommSysEntities>(ArubaInfrastructureCommSysContextFactory);
        }
    }
}
