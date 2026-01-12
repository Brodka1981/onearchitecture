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
using Aruba.Interfaces.ReadModel;

namespace Aruba.WebApi.Notifications.Controllers.ServiceTypes
{
    public class QueuesController : NotificationsControllerBase
    {
        /// <summary>
        /// Gets basic informations about all queues .
        /// </summary>
        /// <returns></returns>
        public ApiResponse<List<RM.QueueBase>> GetQueuesBase()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetQueuesBase();
                return new ApiResponse<List<RM.QueueBase>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Returns a list of queues.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - QueueID
        /// - QueueName
        /// - Description
        /// - CreatedOnUtc
        /// - CreatedBy
        /// - ModifiedOnUtc
        /// - ModifiedBy
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        public ApiResponse<PaginatedResult<RM.QueueInfo>> GetQueues(int pageNum, int pageSize,
            string contains = null,
            string sortBy = null,
            string sortMode = null)
        { 
            return ExecuteAndCatch(() =>
            {
                ValidatePaginationAndSortingParameters<RM.QueueInfo>(pageNum, pageSize, sortBy, sortMode);
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetQueues(contains,sortBy, sortMode, pageNum, pageSize);
                return new ApiResponse<PaginatedResult<RM.QueueInfo>>
                {
                    Success = true,
                    Body = result
                };
            });
        }




        /// <summary>
        /// Returns a single queue.
        /// </summary>
        /// <param name="queueID">The queue id.</param>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="contains">The keyword.</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - NotificationTypeCode
        /// - ServiceTypeCode
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        public ApiResponse<PaginatedResult<RM.QueueNotifications>> GetQueueNotifications(int queueID, int pageNum, int pageSize,
            string contains = null,
            string sortBy = null,
            string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetQueueNotifications(queueID, contains, sortBy, sortMode, pageNum, pageSize);
                return new ApiResponse<PaginatedResult<RM.QueueNotifications>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

    }
}
