using System.Linq;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;

namespace Aruba.Interfaces.ReadModel
{
    public class REGISTRY_ReadModelInterface : ModelInterfaceBase
    {
        ArubaRegistryReadDAL dal = new ArubaRegistryReadDAL();
        public REGISTRY_ReadModelInterface(UserContext userContext) : base(userContext)
        {
        }

        public bool? IsOperatorUserDefined(string username)
        {
            return dal.Context.Operator_IsUserDefined(username).SingleOrDefault();
        }
    }
}
