using Aruba.Business.Infrastructure.Model.ReadModel.Operator;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using System;
using System.Linq;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class COMMSYS_ModelInterface : COMMSYS_ReadModelInterface
    {
        ArubaCommSysFullDAL dalCommSys = new ArubaCommSysFullDAL();

        public COMMSYS_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            base.SetDal(dalCommSys);
        }


        public void AddUser(int userId, string userName, int subjectId, string createdBy, DateTime createdOnUtc)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalCommSys.Context.Infrastructure_AddUser(userId, userName, subjectId, createdBy, createdOnUtc);
            });
        }

        public void EnableUser(int userId, string userName, bool enable, string modifiedBy, DateTime modifiyOnUtc)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalCommSys.Context.Infrastructure_EnableUser(userId, userName, enable, modifiedBy, modifiyOnUtc);
            });
        }

        public void DeleteUser(int userId, string userName, string modifiedBy, DateTime modifiyOnUtc)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalCommSys.Context.Infrastructure_DeleteUser(userId, userName, modifiedBy, modifiyOnUtc);
            });
        }
    }
}
