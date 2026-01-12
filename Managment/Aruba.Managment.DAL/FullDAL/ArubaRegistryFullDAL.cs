using System;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Core.Objects;
using Aruba.Managment.DAL.Contexts;
using Aruba.Managment.DAL.ReadDAL;

namespace Aruba.Managment.DAL.FullDAL
{
    public partial class ArubaRegistryFullDAL : Aruba.Managment.DAL.ReadDAL.ArubaRegistryReadDAL
    {
        ArubaRegistryEntities managementModel;

        public ArubaRegistryFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaRegistryEntities.Metadata
            };
            managementModel = new ArubaRegistryEntities(connectionStringBuilder.ToString());
        }


    }
}
