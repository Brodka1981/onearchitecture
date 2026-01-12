using Aruba.Managment.DAL.Contexts;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Managment.DAL.FullDAL
{
    public class ArubaVoucherFullDAL : Aruba.Managment.DAL.ReadDAL.ArubaVoucherReadDAL
    {
        ArubaVoucherEntities managementModel;

        public ArubaVoucherFullDAL()
            : base()
        {
            var connectionStringBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaVoucherEntities.Metadata
            };
            managementModel = new ArubaVoucherEntities(connectionStringBuilder.ToString());
        }
    }
}
