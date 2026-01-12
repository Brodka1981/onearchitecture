using Aruba.DAL.Common;
using Aruba.Managment.DAL.Contexts;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Managment.DAL.ReadDAL
{
    public class ArubaDeliveryReadDAL : DalBase
    {
        private string arubaDeliveryContextConnectionString;
        private Lazy<ArubaDeliveryEntities> arubaDeliveryContext;
        
        private ArubaDeliveryEntities ArubaDeliveryFactory()
        {
            return new ArubaDeliveryEntities(arubaDeliveryContextConnectionString);
        }

        public ArubaDeliveryEntities Context
        {
            get { return arubaDeliveryContext.Value; }
        }

        public ArubaDeliveryReadDAL()
            : base("ArubaDelivery")
        {   
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaDeliveryEntities.Metadata
            };

            arubaDeliveryContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaDeliveryContext = new Lazy<ArubaDeliveryEntities>(ArubaDeliveryFactory);            
        }
    }
}
