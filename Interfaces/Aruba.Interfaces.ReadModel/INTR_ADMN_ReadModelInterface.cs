using Aruba.Interfaces.Common;
using Aruba.Intranet_Administration.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;

namespace Aruba.Interfaces.ReadModel
{
    public class INTR_ADMN_ReadModelInterface : ModelInterfaceBase
    {
        ArubaIntranet_AdministrationDAL arubaIntranetAdministrationDAL = new ArubaIntranet_AdministrationDAL();

        public INTR_ADMN_ReadModelInterface(UserContext userContext) : base(userContext)
        {
        }

        public List<AdministrationUser> GetUsersByServiceName(string serviceName = null)
        {
            return arubaIntranetAdministrationDAL.Context.USP_GetUsersByServiceName(serviceName)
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
