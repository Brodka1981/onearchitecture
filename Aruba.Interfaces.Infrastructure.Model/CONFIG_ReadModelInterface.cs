using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class CONFIG_ReadModelInterface : InfrastructureModelInterfaceBase
    {
        ArubaConfigReadDAL configDAL = new ArubaConfigReadDAL();

        public CONFIG_ReadModelInterface(UserContext userContext)
            : base(userContext)
        { }

        protected void SetDal(ArubaConfigReadDAL dal)
        {
            configDAL = dal;
        }
    }
}
