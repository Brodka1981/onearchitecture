using System;
using System.Data.Entity.Core.EntityClient;
using Aruba.Managment.DAL.Contexts;
using Aruba.DAL.Common;

namespace Aruba.Managment.DAL.ReadDAL
{
    public class ArubaConfigReadDAL : DalBase
    {
        #region Fields
        
        private string arubaConfigContextConnectionString;
        private Lazy<ArubaConfigEntities> arubaConfigContext;
        
        #endregion Fields

        #region Properties

        private ArubaConfigEntities ArubaConfigContextFactory()
        {
            return new ArubaConfigEntities(arubaConfigContextConnectionString);
        }

        public ArubaConfigEntities Context
        {
            get { return arubaConfigContext.Value; }
        }

        

        #endregion Properties

        public ArubaConfigReadDAL()
            : base("ArubaConfig")
        {   
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaConfigEntities.Metadata
            };
            
            arubaConfigContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaConfigContext = new Lazy<ArubaConfigEntities>(ArubaConfigContextFactory);
            
        }

        
    }
}
