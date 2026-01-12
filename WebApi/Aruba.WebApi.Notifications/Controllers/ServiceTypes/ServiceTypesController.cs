using Aruba.WebApi.Notifications.Controllers.Common;
using Aruba.Interfaces.Common;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Entities;
using System.Collections.Generic;
using System.Web.Http;
using Aruba.Interfaces.Notifications.Model;
using Aruba.WebApi.Notifications.Controllers.ServiceTypes.Validators;
using Aruba.WebApi.Notifications.Extensions;

namespace Aruba.WebApi.Notifications.Controllers.ServiceTypes
{
    public class ServiceTypesController : NotificationsControllerBase
    {
        /// <summary>
        /// Gets basic informations about all service types.
        /// </summary>
        /// <returns></returns>
        public ApiResponse<List<RM.ServiceTypeBase>> GetServiceTypesBase()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetServiceTypesBase();
                return new ApiResponse<List<RM.ServiceTypeBase>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        public ApiResponse<List<RM.ServiceTypeBase>> GetScopedServiceTypesBase()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetScopedServiceTypesBase(UserContext.UserName);
                return new ApiResponse<List<RM.ServiceTypeBase>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Performs a search among service types.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - ServiceTypeID
        /// - ServiceTypeCode
        /// - Description
        /// - CreatedOnUtc
        /// - CreatedBy
        /// - ModifiedOnUtc
        /// - ModifiedBy
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of service types.</returns>
        public ApiResponse<PaginatedResult<RM.ServiceType>> GetServiceTypes(int pageNum, int pageSize,
            string contains = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.ServiceType>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetServiceTypes(pageNum, pageSize, contains, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.ServiceType>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        public ApiResponse<PaginatedResult<RM.ServiceType>> GetScopedServiceTypes(int pageNum, int pageSize,
            string contains = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.ServiceType>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetScopedServiceTypes(pageNum, pageSize, contains, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.ServiceType>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns the details of a specific service type.
        /// </summary>
        /// <param name="serviceTypeID">The service type id.</param>
        public ApiResponse<RM.ServiceTypeDetails> GetServiceTypeDetails(int serviceTypeID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetServiceTypeDetails(serviceTypeID);
                return new ApiResponse<RM.ServiceTypeDetails>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        public ApiResponse<RM.ServiceTypeDetails> GetScopedServiceTypeDetails(int serviceTypeID)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetScopedServiceTypeDetails(serviceTypeID);
                return new ApiResponse<RM.ServiceTypeDetails>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Inserts a new service type.
        /// </summary>
        /// <param name="postServiceTypeDTO">
        /// A dto with the following fields:
        /// - ServiceTypeCode
        /// - Description
        /// - DeliveryProviders
        /// </param>
        public ApiResponse PostServiceType(DTO.PostServiceType postServiceTypeDTO)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PostServiceType, RM.WFPostServiceTypeResult>(postServiceTypeDTO, new PostServiceTypeValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Updates an existing service type.
        /// </summary>
        /// <param name="putServiceTypeDTO">
        /// A dto with the following fields:
        /// - ServiceTypeCode
        /// - ServiceTypeID
        /// - Description
        /// - DeliveryProviders
        /// </param>
        /// <returns></returns>
        public ApiResponse PutServiceType(DTO.PutServiceType putServiceTypeDTO)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.PutServiceTypeInternal(putServiceTypeDTO);
                ExecuteWorkflow<DTO.PutServiceTypeInternal, RM.WFPutServiceTypeResult>(dto, new PutServiceTypeValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        public ApiResponse PutScopedServiceType(DTO.PutScopedServiceType putScopedServiceTypeDTO)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.PutServiceTypeInternal(putScopedServiceTypeDTO);
                ExecuteWorkflow<DTO.PutServiceTypeInternal, RM.WFPutServiceTypeResult>(dto, new PutServiceTypeValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes a service type.
        /// </summary>
        /// <param name="serviceTypeID">The service type id.</param>
        public ApiResponse DeleteServiceType(int serviceTypeID)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.DeleteServiceTypeInternal
                {
                    ServiceTypeID = serviceTypeID
                };
                ExecuteWorkflow<DTO.DeleteServiceTypeInternal, RM.WFDeleteServiceTypeResult>(dto,
                    new DeleteServiceTypeValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Returns all the users (from registry DB).
        /// </summary>
        /// <returns>A list of usernames.</returns>
        public ApiResponse<List<string>> GetUsers()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new REGISTRY_ReadModelInterface(UserContext);
                var result = readModel.GetUsers();
                return new ApiResponse<List<string>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Performs a search among the service type users.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="serviceTypeID">Service type id</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - ServiceTypeUserID
        /// - ServiceTypeCode
        /// - Username
        /// - CreatedOnUTC
        /// - CreatedBy
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of service type users.</returns>
        public ApiResponse<PaginatedResult<RM.ServiceTypeUser>> GetServiceTypeUsers(int pageNum, int pageSize,
            int? serviceTypeID = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.ServiceTypeUser>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetServiceTypeUsers(pageNum, pageSize, serviceTypeID, contains, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.ServiceTypeUser>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        public ApiResponse<PaginatedResult<RM.ServiceTypeUser>> GetScopedServiceTypeUsers(int pageNum, int pageSize,
            int? serviceTypeID = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.ServiceTypeUser>(pageNum, pageSize, sortBy, sortMode);

                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetScopedServiceTypeUsers(pageNum, pageSize, UserContext.UserName, serviceTypeID, contains, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<RM.ServiceTypeUser>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Inserts a new service type user.
        /// </summary>
        /// <param name="dto">
        /// A dto with the following fields:
        /// - ServiceTypeID
        /// - Username
        /// </param>
        public ApiResponse PostServiceTypeUser(DTO.PostServiceTypeUser dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.PostServiceTypeUser, RM.WFPostServiceTypeUserResult>(dto,
                    new PostServiceTypeUserValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Deletes a specific service type user.
        /// </summary>
        /// <param name="serviceTypeUserID">The service type user id.</param>
        public ApiResponse DeleteServiceTypeUser([FromUri] int serviceTypeUserID)
        {
            return ExecuteAndCatch(() =>
            {
                var dto = new DTO.DeleteServiceTypeUserInternal
                {
                    ServiceTypeUserID = serviceTypeUserID
                };
                ExecuteWorkflow<DTO.DeleteServiceTypeUserInternal, RM.WFDeleteServiceTypeUserResult>(dto,
                    new DeleteServiceTypeUserValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }
    }
}
