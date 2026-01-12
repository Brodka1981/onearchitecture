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
    public class ArubaMessageBrokerReadDAL : DalBase
    {
        #region Fields

        private string arubaMessageBrokerContextConnectionString;
        private Lazy<ArubaMessageBrokerEntities> arubaMessageBrokerContext;
        
        #endregion Fields

        #region Properties

        private ArubaMessageBrokerEntities ArubaMessageBrokerContextFactory()
        {
            return new ArubaMessageBrokerEntities(arubaMessageBrokerContextConnectionString);
        }

        public ArubaMessageBrokerEntities Context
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
                Metadata = ArubaMessageBrokerEntities.Metadata
            };

            arubaMessageBrokerContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaMessageBrokerContext = new Lazy<ArubaMessageBrokerEntities>(ArubaMessageBrokerContextFactory);
            
        }

        
    }
}
