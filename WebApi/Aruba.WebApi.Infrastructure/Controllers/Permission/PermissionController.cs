using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Infrastructure.Controllers.Permission.Validators;
using Aruba.WebApi.Infrastructure.Extensions;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.Infrastructure.Model.DTO;
using RM = Aruba.Business.Infrastructure.Model.ReadModel;
using Aruba.WebApi.Infrastructure.Controllers.Common;
using Aruba.Business.Infrastructure.Model.Common;
using Aruba.Interfaces.Common;

namespace Aruba.WebApi.Infrastructure.Controllers.Permission
{
    public class PermissionController : InfrastructureControllerBase
    {
        protected override MessageCode DefaultGenericError
        {
            get
            {
                return MessageCodesPermission.ERR_PERMISSION_GENERIC_ERROR;
            }
        }

        #region Operations

        /// <summary>
        /// Gets all operations.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="operationId">The operation ID by which filter the result (optional)</param>
        /// <param name="permissionId">The permission ID by which filter the result (optional)</param>
        /// <param name="userId">The User ID by which filter the result (optional)</param>
        /// <param name="roleId">The Role ID by which filter the result (optional)</param>
        /// <param name="contains">A string that must match the whole or a part of operator Username value.</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// "OperationID", 
        /// "ServiceName", 
        /// "OperationName"
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// An object of type OperationsResult containing a list of all operations.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.Permission.Operation>> GetOperations(int pageNum, int pageSize, int? operationId = null, int? permissionId = null, int? userId = null, int? roleId = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch<PaginatedResult<RM.Permission.Operation>>(() =>
            {
                var readModel = new REGISTRY_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.Permission.Operation>(pageNum, pageSize, sortBy, sortMode);
                if (operationId.HasValue && operationId < 0)
                    throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_OPERATION_ID);
                if (permissionId.HasValue && permissionId < 0)
                    throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_PERMISSION_ID);

                var result = readModel.GetOperations(pageNum, pageSize, operationId, permissionId, userId, roleId, contains, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.Permission.Operation>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets all permissions.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="permissionId">The permission ID by which filter the result (optional)</param>
        /// <param name="operationId">The operation ID by which filter the result (optional)</param>
        /// <param name="roleId">The role ID by which filter the result (optional)</param>
        /// <param name="contains">A string that must match the whole or a part of operator Username value.</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// "PermissionID", 
        /// "Description"
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// An object of type OperationsResult containing a list of all permissions.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.Permission.Permission>> GetPermissions(int pageNum, int pageSize, int? permissionId = null, int? operationId = null, int? roleId = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch<PaginatedResult<RM.Permission.Permission>>(() =>
            {
                var readModel = new REGISTRY_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.Permission.Permission>(pageNum, pageSize, sortBy, sortMode);
                if (permissionId.HasValue && permissionId < 0)
                    throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_PERMISSION_ID);
                if (operationId.HasValue && operationId < 0)
                    throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_OPERATION_ID);
                if (roleId.HasValue && roleId < 0)
                    throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_ROLE_ID);

                var result = readModel.GetPermissions(pageNum, pageSize, permissionId, operationId, roleId, contains, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.Permission.Permission>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets all roles.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="roleId">The role ID by which filter the result (optional)</param>
        /// <param name="permissionId">The permission ID by which filter the result (optional)</param>
        /// <param name="contains">A string that must match the whole or a part of operator Username value.</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// "RoleID", 
        /// "Description", 
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// An object of type OperationsResult containing a list of all roles.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.Permission.Role>> GetRoles(int pageNum, int pageSize, int? roleId = null, int? permissionId = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch<PaginatedResult<RM.Permission.Role>>(() =>
            {
                var readModel = new REGISTRY_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.Permission.Role>(pageNum, pageSize, sortBy, sortMode);
                if (roleId.HasValue && roleId < 0)
                    throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_ROLE_ID);

                var result = readModel.GetRoles(pageNum, pageSize, roleId, permissionId, contains, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.Permission.Role>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Posts the PostPermission request to add a new permission.
        /// </summary>
        /// <param name="value">
        /// The PostPermission value to add. 
        /// Description is a string description of the premission. 
        /// OperationIds is the list of operations IDs associated with the permission.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PostPermission([FromBody] DTO.Permission.PostPermission value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Permission.PostPermissionInternal postPermissionInternal = new DTO.Permission.PostPermissionInternal(value);

                ExecuteWorkflow<DTO.Permission.PostPermissionInternal, bool>(postPermissionInternal, new PostPermissionValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Posts the PostRole request to add a new role.
        /// </summary>
        /// <param name="value">
        /// The PostRole value to add. 
        /// Description is a string description of the role. 
        /// PermissionIds is the list of permissions IDs associated with the role.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PostRole([FromBody] DTO.Permission.PostRole value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Permission.PostRoleInternal postRoleInternal = new DTO.Permission.PostRoleInternal(value);

                ExecuteWorkflow<DTO.Permission.PostRoleInternal, bool>(postRoleInternal, new PostRoleValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Posts the PutPermission request to modify a permission.
        /// </summary>
        /// <param name="value">
        /// The PutPermission value to modify.
        /// PermissionID is the ID of the permission to modify.
        /// Description is a string description of the premission. 
        /// OperationIds is the list of operations IDs associated with the permission.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutPermission([FromBody] DTO.Permission.PutPermission value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Permission.PutPermissionInternal putPermissionInternal = new DTO.Permission.PutPermissionInternal(value);

                ExecuteWorkflow<DTO.Permission.PutPermissionInternal, bool>(putPermissionInternal, new PutPermissionValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Posts the PutRole request to modify a role.
        /// </summary>
        /// <param name="value">
        /// The PutRole value to modify.
        /// RoleID is the ID of the role to modify.
        /// Description is a string description of the role. 
        /// PermissionIds is the list of permissions IDs associated with the role.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutRole([FromBody] DTO.Permission.PutRole value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Permission.PutRoleInternal putRoleInternal = new DTO.Permission.PutRoleInternal(value);

                ExecuteWorkflow<DTO.Permission.PutRoleInternal, bool>(putRoleInternal, new PutRoleValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Posts the PutOperationPermissions request to modify the operation-permissions relationship.
        /// </summary>
        /// <param name="value">
        /// The PutOperationPermissions value to modify.
        /// OperationID is the ID of the operation to associate to a list of permissions.
        /// PermissionIDs is the list of permissions IDs associated with the operation.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutOperationPermissions([FromBody] DTO.Permission.PutOperationPermissions value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Permission.PutOperationPermissionsInternal putOperationPermissionsInternal = new DTO.Permission.PutOperationPermissionsInternal(value);

                ExecuteWorkflow<DTO.Permission.PutOperationPermissionsInternal, bool>(putOperationPermissionsInternal, new PutOperationPermissionsValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        #endregion
    }
}