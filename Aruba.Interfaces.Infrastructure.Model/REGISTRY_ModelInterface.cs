using Aruba.Business.Infrastructure.Model.ReadModel.Operator;
using Aruba.Business.Infrastructure.Model.ReadModel.Permission;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class REGISTRY_ModelInterface : REGISTRY_ReadModelInterface
    {
        ArubaRegistryFullDAL dalRegistry = new ArubaRegistryFullDAL();

        public REGISTRY_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            base.SetDal(dalRegistry);
        }

        public int AddUser(string userName, int subjectId, string createdBy, DateTime createdOnUtc)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var userId = new ObjectParameter("UserId", typeof(int));
                dalRegistry.Context.Infrastructure_AddUser(userName, subjectId, createdBy, createdOnUtc, userId);
                return (int)userId.Value;
            });
        }

        public void EnableUser(int userId, bool enable, string modifiedBy, DateTime modifiyOnUtc)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalRegistry.Context.Infrastructure_EnableUser(userId, enable, modifiedBy, modifiyOnUtc);
            });
        }

        public void DeleteUser(int userId, string modifiedBy, DateTime modifiyOnUtc)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalRegistry.Context.Infrastructure_DeleteUser(userId, modifiedBy, modifiyOnUtc);
            });
        }

        public void UpdateUserRoles(int userId, List<int> roles)
        {
            RemapInfrastructureSqlException(() =>
            {
                string roleIDs = null;
                if(roles != null)
                    roleIDs = string.Join("|", roles);

                dalRegistry.Context.Infrastructure_UpdateUserRoles(userId, roleIDs);
            });
        }

        public int AddPermission(string description, string operationIDs)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var permissionID = new ObjectParameter("PermissionID", typeof(int));
                dalRegistry.Context.Infrastructure_AddPermission(description, operationIDs, permissionID);
                return (int)permissionID.Value;
            });
        }

        public void UpdatePermission(int permissionID, string description, string operationIDs)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalRegistry.Context.Infrastructure_UpdatePermission(permissionID, description, operationIDs);
            });
        }

        public int AddRole(string description, string permissionIDs)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var roleID = new ObjectParameter("RoleID", typeof(int));
                dalRegistry.Context.Infrastructure_AddRole(description, permissionIDs, roleID);
                return (int)roleID.Value;
            });
        }

        public void UpdateRole(int roleID, string description, string permissionIDs)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalRegistry.Context.Infrastructure_UpdateRole(roleID, description, permissionIDs);
            });
        }

        public void UpdateOperationPermissions(int operationID, string permissionIDs)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalRegistry.Context.Infrastructure_UpdateOperationPermissions(operationID, permissionIDs);
            });
        }
    }
}
