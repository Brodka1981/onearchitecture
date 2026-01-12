using Aruba.Interfaces.Common;
using Aruba.IntranetUsersManager.DAL;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.ReadModel;

namespace Aruba.Interfaces.ReadModel
{
    public class INTRUSRMGR_ReadModelInterface : ModelInterfaceBase
    {
        ArubaIntranetUsersManagerDAL arubaIntranetUsersManagerDAL = new ArubaIntranetUsersManagerDAL();

        public INTRUSRMGR_ReadModelInterface(UserContext userContext) : base(userContext)
        {
        }

        public List<AdministrationUser> GetUsersByServiceName(string serviceName = null)
        {
            return arubaIntranetUsersManagerDAL.Context.USP_GetUsersByServiceName(serviceName)
                .Select(user => new AdministrationUser()
                {
                    Id = user.IDUtente,
                    Name = user.NomeUtente,
                    Role = user.Funzione,
                    ServiceName = user.NomeServizio
                }).ToList();
        }
    }
}
