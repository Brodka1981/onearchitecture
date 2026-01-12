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
    public class ArubaCommSysReadDAL : DalBase
    {
        #region Fields

        private string arubaCommSysContextConnectionString;
        private Lazy<ArubaCommSysEntities> arubaCommSysContext;
        
        #endregion Fields

        #region Properties

        private ArubaCommSysEntities ArubaCommSysContextFactory()
        {
            return new ArubaCommSysEntities(arubaCommSysContextConnectionString);
        }

        public ArubaCommSysEntities Context
        {
            get { return arubaCommSysContext.Value; }
        }

        

        #endregion Properties

        public ArubaCommSysReadDAL()
            : base("ArubaCommSys")
        {   
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaCommSysEntities.Metadata
            };

            arubaCommSysContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaCommSysContext = new Lazy<ArubaCommSysEntities>(ArubaCommSysContextFactory);
            
        }

        
    }
}
