using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using System;
using System.Data.Entity.Core.Objects;

namespace Aruba.Interfaces.Model
{
    public class REGISTRY_ModelInterface : ModelInterfaceBase
    {
        ArubaRegistryReadDAL dal = new ArubaRegistryReadDAL();

        public REGISTRY_ModelInterface(UserContext userContext) : base(userContext)
        {
        }
        
        public int AddUser(string userName, int subjectId, int statusId, int companyId, DateTime createdOnUtc, string createdBy, DateTime modifyOnUtc, string modifiedBy, bool userDefined)
        {
            var userId = new ObjectParameter("UserId", typeof(int));
            dal.Context.AddUser(userName, subjectId, statusId, companyId, createdOnUtc, createdBy, modifyOnUtc, modifiedBy, userDefined, userId);

            return (int)userId.Value;
        }

        public void AddUserRole(string userName, string roleName)
        {
            dal.Context.AddUserRole(userName, roleName);
        }

        public void DeleteUserRole(string userName, string roleName)
        {
            dal.Context.DeleteUserRole(userName, roleName);
        }        
    }
}
