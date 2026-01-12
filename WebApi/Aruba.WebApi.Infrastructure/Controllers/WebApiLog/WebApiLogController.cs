#region Namespaces

using Aruba.Interfaces.Infrastructure.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Entities;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.WebApiLog;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.WebApi.Infrastructure.Controllers.Common;
using Aruba.Business.Infrastructure.Model.Common;
using Aruba.Interfaces.Common;

#endregion

namespace Aruba.Workflow.WebApi.Controllers.WebApiLog
{
    public class WebApiLogController : InfrastructureControllerBase
    {
        protected override MessageCode DefaultGenericError
        {
            get
            {
                return MessageCodesWebApiLog.ERR_WEBAPILOG_GENERIC_ERROR;
            }
        }

        #region Operations

        /// <summary>
        /// Gets WebApi execution statistics.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="minuteDeltaTime">A numeric delta interval in minutes.</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// Request_Controller, 
        /// Request_Action, 
        /// CountRows,
        /// AvgExecutionTime,
        /// MaxExecutionTime,
        /// MinExecutionTime.
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// An object of type WebApiExecStatsResult containing a list of all WebApiLog execution statistics.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.WebApiExecStat>> GetWebApiExecStats(int pageNum, int pageSize, int? minuteDeltaTime = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new WEBAPILOG_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.WebApiExecStat>(pageNum, pageSize, sortBy, sortMode);

                var result = readModel.GetWebApiExecStats(pageNum, pageSize, minuteDeltaTime, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.WebApiExecStat>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets all slow WebApis responses.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="hours">The max number of hours a web api response logged since now (must be greater than 0).</param>
        /// <param name="maxSec">The max number of seconds passed between the request date and the respose date of a non-async request (must be greater than or equal to 0).</param>
        /// <param name="maxAsyncSec">The max number of seconds passed between the request date and the respose date of an async request (must be greater than or equal to 0).</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// LogId,
        /// LogDate,
        /// LogLevel,
        /// Request_Date,
        /// Request_Controller,
        /// Request_Action,
        /// Request_Method,
        /// Response_Date,
        /// Response_Success,
        /// Response_ResultCode,
        /// Response_ResultMessage,
        /// Request_IsAsync.
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// A paginated result of SlowWebAPIs objects containing a list of all slow WebApis responses.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.SlowWebAPIs>> GetSlowWebAPIs(int pageNum, int pageSize, int hours, int maxSec, int maxAsyncSec, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new WEBAPILOG_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.SlowWebAPIs>(pageNum, pageSize, sortBy, sortMode);
                if (hours <= 0)
                    throw new WorkflowOperationException(MessageCodesWebApiLog.VLD_WEBAPILOG_INVALID_HOUR);
                if (maxSec < 0)
                    throw new WorkflowOperationException(MessageCodesWebApiLog.VLD_WEBAPILOG_INVALID_MAX_SEC);
                if (maxAsyncSec < 0)
                    throw new WorkflowOperationException(MessageCodesWebApiLog.VLD_WEBAPILOG_INVALID_MAX_ASYNC_SEC);

                var result = readModel.GetSlowWebAPIs(pageNum, pageSize, hours, maxSec, maxAsyncSec, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.SlowWebAPIs>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets all failed WebApis responses.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="hours">The max number of hours a web api response logged since now (must be greater than 0).</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// LogId,
        /// LogDate,
        /// LogLevel,
        /// Request_Date,
        /// Request_Controller,
        /// Request_Action,
        /// Request_Method,
        /// Response_Date,
        /// Response_Success,
        /// Response_ResultCode,
        /// Response_ResultMessage,
        /// Request_IsAsync.
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// A paginated result of FailedWebAPIs objects containing a list of all failed WebApis responses.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.FailedWebAPIs>> GetFailedWebAPIs(int pageNum, int pageSize, int hours, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new WEBAPILOG_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.FailedWebAPIs>(pageNum, pageSize, sortBy, sortMode);
                if (hours <= 0)
                    throw new WorkflowOperationException(MessageCodesWebApiLog.VLD_WEBAPILOG_INVALID_HOUR);

                var result = readModel.GetFailedWebAPIs(pageNum, pageSize, hours, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.FailedWebAPIs>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        #endregion
    }
}