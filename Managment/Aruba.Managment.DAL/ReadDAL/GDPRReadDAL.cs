using Aruba.DAL.Common;
using Aruba.Managment.DAL.Contexts;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Managment.DAL.ReadDAL
{
    public class GDPRReadDAL : DalBase
    {
        private string GDPRConnectionString;
        private Lazy<GDPREntities> GDPRContext;

        private GDPREntities GDPRFactory()
        {
            return new GDPREntities(GDPRConnectionString);
        }

        public GDPREntities Context
        {
            get { return GDPRContext.Value; }
        }

        public GDPRReadDAL()
            : base("GDPR")
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = GDPREntities.Metadata
            };

            GDPRConnectionString = managementContextConnStrBuilder.ToString();
            GDPRContext = new Lazy<GDPREntities>(GDPRFactory);
        }
    }
}
