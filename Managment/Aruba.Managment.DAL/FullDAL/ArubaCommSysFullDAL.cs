using System;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Core.Objects;
using Aruba.Managment.DAL.Contexts;
using Aruba.Managment.DAL.ReadDAL;

namespace Aruba.Managment.DAL.FullDAL
{
    public class ArubaCommSysFullDAL : Aruba.Managment.DAL.ReadDAL.ArubaCommSysReadDAL
    {
        ArubaCommSysEntities managementModel;

        public ArubaCommSysFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaCommSysEntities.Metadata
            };
            managementModel = new ArubaCommSysEntities(connectionStringBuilder.ToString());
        }


    }
}
