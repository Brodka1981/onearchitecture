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
    public partial class ArubaNotificationReadDAL : DalBase
    {
        #region Fields

        private string arubaNotificationContextConnectionString;
        private Lazy<ArubaNotificationEntities> arubaNotificationContext;
        
        #endregion Fields

        #region Properties

        private ArubaNotificationEntities ArubaNotificationFactory()
        {
            return new ArubaNotificationEntities(arubaNotificationContextConnectionString);
        }

        public ArubaNotificationEntities Context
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
                Metadata = ArubaNotificationEntities.Metadata
            };

            arubaNotificationContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaNotificationContext = new Lazy<ArubaNotificationEntities>(ArubaNotificationFactory);
            
        }

        
    }
}
