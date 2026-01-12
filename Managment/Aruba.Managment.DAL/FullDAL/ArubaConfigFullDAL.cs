using System;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Core.Objects;
using Aruba.Managment.DAL.Contexts;
using Aruba.Managment.DAL.ReadDAL;

namespace Aruba.Managment.DAL.FullDAL
{
    public class ArubaConfigFullDAL : Aruba.Managment.DAL.ReadDAL.ArubaConfigReadDAL
    {
        ArubaConfigEntities managementModel;

        public ArubaConfigFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaConfigEntities.Metadata
            };
            managementModel = new ArubaConfigEntities(connectionStringBuilder.ToString());
        }


    }
}
