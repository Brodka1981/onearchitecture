using Aruba.DAL.Common;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.IntranetUsersManager.DAL
{
    public class ArubaIntranetUsersManagerDAL : DalBase
    {
        #region Fields

        string arubaIntranetUsersManagerContextConnectionString;
        Lazy<ArubaIntranetUsersManagerEntities> arubaIntranetUsersManagerContext;

        #endregion Fields

        #region Properties

        ArubaIntranetUsersManagerEntities ArubaIntranetUsersManagerEntitiesFactory()
        {
            return new ArubaIntranetUsersManagerEntities(arubaIntranetUsersManagerContextConnectionString);
        }

        public ArubaIntranetUsersManagerEntities Context
        {
            get { return arubaIntranetUsersManagerContext.Value; }
        }

        #endregion Properties

        public ArubaIntranetUsersManagerDAL() : base("ArubaIntranetUsersManager")
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaIntranetUsersManagerEntities.Metadata
            };

            arubaIntranetUsersManagerContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaIntranetUsersManagerContext = new Lazy<ArubaIntranetUsersManagerEntities>(ArubaIntranetUsersManagerEntitiesFactory);
        }
    }

}
