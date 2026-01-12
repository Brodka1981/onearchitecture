using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Common;
using Aruba.Notifications.DAL;

namespace Aruba.Interfaces.Notifications.Model
{
    public class REGISTRY_ReadModelInterface : NotificationsModelInterfaceBase
    {
        ArubaRegistryReadDAL dalRegistry = new ArubaRegistryReadDAL();

        public REGISTRY_ReadModelInterface(UserContext userContext)
                : base(userContext)
        { }        

        public List<string> GetUsers()
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalRegistry.Context.USP_Notifications_GetUsers().ToList();
            });
        }
    }
}
