using System;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Core.Objects;
using Aruba.Managment.DAL.Contexts;
using Aruba.Managment.DAL.ReadDAL;

namespace Aruba.Managment.DAL.FullDAL
{
    public class ArubaNotificationFullDAL : Aruba.Managment.DAL.ReadDAL.ArubaNotificationReadDAL
    {
        ArubaNotificationEntities managementModel;

        public ArubaNotificationFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaNotificationEntities.Metadata
            };
            managementModel = new ArubaNotificationEntities(connectionStringBuilder.ToString());
        }


    }
}
