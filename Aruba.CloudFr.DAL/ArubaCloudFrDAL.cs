using Aruba.DAL.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.EntityClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.CloudFr.DAL
{
    public class ArubaCloudFrDAL : DalBase
    {
        private string arubaCloudFrContextConnectionString;
        private Lazy<ArubaCloudFrEntities> arubaCloudFrContext;

        private ArubaCloudFrEntities ArubaCloudFrEntitiesFactory()
        {
            return new ArubaCloudFrEntities(arubaCloudFrContextConnectionString);
        }

        public ArubaCloudFrEntities ArubaCloudFrContext
        {
            get { return arubaCloudFrContext.Value; }
        }


        public ArubaCloudFrDAL() 
            : base("ArubaCloudFr")
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaCloudFrEntities.Metadata
            };

            arubaCloudFrContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaCloudFrContext = new Lazy<ArubaCloudFrEntities>(ArubaCloudFrEntitiesFactory);

        }
    }
}
