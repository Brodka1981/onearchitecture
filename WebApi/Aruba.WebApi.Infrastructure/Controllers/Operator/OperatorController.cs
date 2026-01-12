using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.WebApi.Infrastructure.Controllers.Operator.Validators;
using Aruba.WebApi.Infrastructure.Extensions;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using DTO = Aruba.Business.Infrastructure.Model.DTO;
using RM = Aruba.Business.Infrastructure.Model.ReadModel;
using Aruba.Business.Infrastructure.Model.Common;
using Aruba.WebApi.Infrastructure.Controllers.Common;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using Aruba.Interfaces.Common;

namespace Aruba.WebApi.Infrastructure.Controllers.Operator
{
    public class OperatorController : InfrastructureControllerBase
    {
        protected override MessageCode DefaultGenericError
        {
            get
            {
                return MessageCodesOperator.ERR_OPERATOR_GENERIC_ERROR;
            }
        }

        #region Operations

        /// <summary>
        /// Gets all operators.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="userId">The user ID by which filter the result (optional)</param>
        /// <param name="statusId">the new operator status.
        /// This parameter refers to an enum which can assumes the following values: 
        /// Creating (0),
        /// Active (1),
        /// Inactive (2),
        /// Activating (3),
        /// Importing (4),
        /// Deleted (99)
        /// </param>
        /// <param name="roleId">The Role ID to be filtered (optional)</param>
        /// <param name="contains">A string that must match the whole or a part of operator Username value.</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// "UserId", 
        /// "Username", 
        /// "SubjectId", 
        /// "Status", 
        /// "CompanyId", 
        /// "CreatedOnUtc", 
        /// "CreatedBy", 
        /// "ModifyOnUtc", 
        /// "ModifiedBy"
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// An object of type OperatorsResult containing a list of all operators.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.Operator.Operator>> GetOperators(int pageNum, int pageSize, int? userId = null, int? statusId = null, int? roleId = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch<PaginatedResult<RM.Operator.Operator>>(() =>
            {
                var readModel = new REGISTRY_ReadModelInterface(UserContext);
        
                ValidatePaginationAndSortingParameters<RM.Operator.Operator>(pageNum, pageSize, sortBy, sortMode);
                if (userId.HasValue && userId < 0)
                    throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_USER_ID);

                var result = readModel.GetOperators(pageNum, pageSize, userId, statusId, roleId, contains, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.Operator.Operator>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets all subjects which identify operator users.
        /// </summary>
        /// <returns>
        /// An object of type OperatorSubjectsResult containing a list of all subjects which identify operator users.
        /// </returns>
        public ApiResponse<List<RM.Operator.OperatorSubject>> GetOperatorSubjects()
        {
            return ExecuteAndCatch<List<RM.Operator.OperatorSubject>>(() =>
            {
                var readModel = new COMMSYS_ReadModelInterface(UserContext);

                var result = readModel.GetOperatorSubjects();

                return new ApiResponse<List<RM.Operator.OperatorSubject>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Posts the PostOperator request to add a new operator.
        /// </summary>
        /// <param name="value">
        /// The PostOperator value to add. 
        /// Username is a string representing the operator username. 
        /// CompanyId is the ID of the operator company.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse<DTO.Operator.PostOperatorResult> PostOperator([FromBody] DTO.Operator.PostOperator value)
        {
            return ExecuteAndCatch<DTO.Operator.PostOperatorResult>(() =>
            {
                DTO.Operator.PostOperatorInternal postOperatorInternal = new DTO.Operator.PostOperatorInternal(value);

                var result = ExecuteWorkflow<DTO.Operator.PostOperatorInternal, DTO.Operator.PostOperatorResult>(postOperatorInternal, new PostOperatorValidator(this));
                result.ThrowExceptionIfFailed();
                return result;
            });
        }

        /// <summary>
        /// Posts the PutOperatorRoles request to associate new roles to the operator.
        /// </summary>
        /// <param name="value">
        /// The PutOperatorRoles value containing a list of roles to be associated to the operator. 
        /// UserId is the ID of the operator. 
        /// RoleIds is the list of roles to be associated to the operator.
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutOperatorRoles([FromBody] DTO.Operator.PutOperatorRoles value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Operator.PutOperatorRolesInternal putRolesInternal = new DTO.Operator.PutOperatorRolesInternal(value);

                ExecuteWorkflow<DTO.Operator.PutOperatorRolesInternal, bool>(putRolesInternal, new PutOperatorRolesValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Posts the PutOperatorStatus request to update the operator status.
        /// </summary>
        /// <param name="value">
        /// The PutOperatorStatus value. 
        /// UserId is the ID of the operator. 
        /// StatusId is the new operator status. 
        /// This parameter refers to an enum which can assumes the following values: 
        /// Active (1),
        /// Inactive (2),
        /// Deleted (99)
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PutOperatorStatus([FromBody] DTO.Operator.PutOperatorStatus value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Operator.PutOperatorStatusInternal putStatusInternal = new DTO.Operator.PutOperatorStatusInternal(value);

                ExecuteWorkflow<DTO.Operator.PutOperatorStatusInternal, bool>(putStatusInternal, new PutOperatorStatusValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        #endregion
    }
}