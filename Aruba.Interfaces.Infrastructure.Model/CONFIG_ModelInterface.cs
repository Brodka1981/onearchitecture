using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class CONFIG_ModelInterface : CONFIG_ReadModelInterface
    {
        ArubaConfigFullDAL configDAL = new ArubaConfigFullDAL();

        public CONFIG_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            base.SetDal(configDAL);
        }

        public void RefreshCache_Sys_RolesAndOperations()
        {
            RemapInfrastructureSqlException(() =>
            {
                configDAL.Context.RefreshCache_Sys_RolesAndOperations();
            });
        }
    }
}
