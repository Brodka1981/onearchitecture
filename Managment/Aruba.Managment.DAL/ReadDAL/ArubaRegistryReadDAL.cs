using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.Core.EntityClient;
using Aruba.Managment.DAL.Contexts;
using Aruba.DAL.Common;

namespace Aruba.Managment.DAL.ReadDAL
{
    public class ArubaRegistryReadDAL : DalBase
    {
        #region Fields

        private string arubaRegistryContextConnectionString;
        private Lazy<ArubaRegistryEntities> arubaRegistrytContext;
        
        #endregion Fields

        #region Properties

        private ArubaRegistryEntities ArubaRegistryEntitiesFactory()
        {
            return new ArubaRegistryEntities(arubaRegistryContextConnectionString);
        }

        public ArubaRegistryEntities Context
        {
            get { return arubaRegistrytContext.Value; }
        }

        

        #endregion Properties

        public ArubaRegistryReadDAL()
            : base("ArubaRegistry")
        {   
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaRegistryEntities.Metadata
            };

            arubaRegistryContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaRegistrytContext = new Lazy<ArubaRegistryEntities>(ArubaRegistryEntitiesFactory);
            
        }

        
    }
}
