#region Namespaces

using Aruba.Interfaces.Infrastructure.Model;
using Aruba.WebApi.Infrastructure.Controllers.MessageBroker.Validators;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using DTO = Aruba.Business.Infrastructure.Model.DTO.MessageBroker;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker;
using Aruba.Business.Infrastructure.Model.Common;
using Aruba.WebApi.Infrastructure.Controllers.Common;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Common;

#endregion

namespace Aruba.Workflow.WebApi.Controllers.MessageBroker
{
    public class MessageBrokerController : InfrastructureControllerBase
    {
        protected override MessageCode DefaultGenericError
        {
            get
            {
                return MessageCodesMessageBroker.ERR_MSGBROKER_GENERIC_ERROR;
            }
        }

        #region Operations

        /// <summary>
        /// Gets all MessageBroker configuration queues.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="name">A string that must match the whole or a part of ConfigQueue name.</param>
        /// <param name="isEnabled">A boolean useful to retrieve only enabled/disabled queues</param>
        /// <param name="sortBy">The field on which order the result.
        /// This parameter can assume only the following values, case invariants:
        /// QueueName,
        /// QueueNameDL,
        /// ConsumerInstances,
        /// ExchangeName,
        /// ExchangeNameDL,
        /// DeadLetterQueueTTLSec,
        /// IsDefault,
        /// IsEnabled.
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode.
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants).
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// An object of type ConfigQueuesResult containing a list of all MessageBroker configuration queues.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.ConfigQueue>> GetConfigQueues(int pageNum, int pageSize, string name = null, bool? isEnabled = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new MSGBROKER_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.ConfigQueue>(pageNum, pageSize, sortBy, sortMode);

                var result = readModel.GetConfigQueues(pageNum, pageSize, name, isEnabled, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.ConfigQueue>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets all MessageBroker configuration queues.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="schedulerID">The ID of the scheduler to retrieve (may be null)</param>
        /// <param name="name">A string that must match the whole or a part of ConfigQueue name.</param>
        /// <param name="enabled">A boolean useful to retrieve only enabled/disabled schedulers</param>
        /// <param name="sortBy">The field on which order the result.
        /// This parameter can assume only the following values, case invariants:
        /// SchedulerID,
        /// Name,
        /// ConsoleID,
        /// CompanyID,
        /// BrandID,
        /// Login,
        /// WorkflowClassAssembly,
        /// WorkflowClassName,
        /// MessageBrokerRequest,
        /// Enabled, InitialDate,
        /// NextDate,
        /// ExpiryDate,
        /// LastExecutionDate,
        /// UM,
        /// NextQuantity,
        /// IsRunning,
        /// CurrentSchedulerExecutionsID,
        /// DeltaTryExecutionQuantity,
        /// DeltaTryExecutionUM,
        /// UpdateDate.
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode.
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants).
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// An object of type SchedulersResult containing a list of all MessageBroker schedulers.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.Scheduler>> GetSchedulers(int pageNum, int pageSize, int? schedulerID = null, string name = null, bool? enabled = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new MSGBROKER_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.Scheduler>(pageNum, pageSize, sortBy, sortMode);

                var result = readModel.GetSchedulers(pageNum, pageSize, schedulerID, name, enabled, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.Scheduler>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets MessageQueue execution statistics.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="minuteDeltaTime">A numeric delta interval in minutes.</param>
        /// <param name="sortBy">The field on which order the result.
        /// This parameter can assume only the following values, case invariants:
        /// WorkflowClassName,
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
        /// An object of type MessageQueueStatsResult containing a list of all MessageQueue execution statistics.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.MessageQueueExecStat>> GetMessageQueueExecStats(int pageNum, int pageSize, int? minuteDeltaTime = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new MSGBROKER_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.MessageQueueExecStat>(pageNum, pageSize, sortBy, sortMode);

                var result = readModel.GetMessageQueueExecStats(pageNum, pageSize, minuteDeltaTime, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.MessageQueueExecStat>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets ReloadConfigCache values.
        /// </summary>
        /// <returns>
        /// An object of type ReloadConfigCacheResult containing a ReloadConfigCache value.
        /// </returns>
        public ApiResponse<RM.ReloadConfigCache> GetReloadConfigCache()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new MSGBROKER_ReadModelInterface(UserContext);

                var result = readModel.GetReloadConfigCache();

                return new ApiResponse<RM.ReloadConfigCache>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        public ApiResponse PutConfigQueue([FromBody] DTO.PutConfigQueue value)
        {
            return ExecuteAndCatch(() =>
            {
                var model = new MSGBROKER_ModelInterface(UserContext);

                new PutConfigQueueValidator(this).Validate(value);

                model.PutConfigQueue(value.Name, value.ConsumerInstances);
            });
        }

        public ApiResponse PutScheduler([FromBody] DTO.PutScheduler value)
        {
            return ExecuteAndCatch(() =>
            {
                var model = new MSGBROKER_ModelInterface(UserContext);

                new PutSchedulerValidator(this).Validate(value);

                model.PutScheduler(value.SchedulerID, value.Enabled, value.NextDate, value.InitialDate, value.NextQuantity, value.UM, value.ConsoleID, value.ExpiryDate);
            });
        }

        public ApiResponse PutReloadConfigCacheUpdate()
        {
            return ExecuteAndCatch(() =>
            {
                var model = new MSGBROKER_ModelInterface(UserContext);

                model.PutReloadConfigCacheUpdate();
            });
        }

        /// <summary>
        /// Gets all slow messages queues.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="hours">The max number of hours a message in the queue ended since now (must be greater than 0).</param>
        /// <param name="maxSec">The max number of seconds passed between start and end of a non-async message (must be greater than or equal to 0).</param>
        /// <param name="maxAsyncSec">The max number of seconds passed between start and end of an async message (must be greater than or equal to 0).</param>
        /// <param name="sortBy">The field on which order the result.
        /// This parameter can assume only the following values, case invariants:
        /// MessageID
        /// WorkflowClassAssembly
        /// WorkflowClassName
        /// IsAsync
        /// IsProcessed
        /// IsSuccess
        /// IsRunning
        /// IsToRetry
        /// NextAttempDelaySec
        /// CurrentStep
        /// TotalSteps
        /// CurrentAttemp
        /// MaxAttemps
        /// IsReversing
        /// HasError
        /// HasReverseError
        /// IsReversed
        /// InsertDate
        /// UpdateDate
        /// StartDate
        /// EndDate
        /// AppName.
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode.
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants).
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// A paginated result of SlowMessageQueue objects containing a list of all slow messages.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.SlowMessageQueue>> GetSlowMessageQueues(int pageNum, int pageSize, int hours, int maxSec, int maxAsyncSec, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new MSGBROKER_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.SlowMessageQueue>(pageNum, pageSize, sortBy, sortMode);
                if (hours <= 0)
                    throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_HOUR);
                if (maxSec < 0)
                    throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_MAX_SEC);
                if (maxAsyncSec < 0)
                    throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_MAX_ASYNC_SEC);

                var result = readModel.GetSlowMessageQueues(pageNum, pageSize, hours, maxSec, maxAsyncSec, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.SlowMessageQueue>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Gets all failed messages queues.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 1).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="hours">The max number of hours a message in the queue ended since now (must be greater than 0).</param>
        /// <param name="sortBy">The field on which order the result.
        /// This parameter can assume only the following values, case invariants:
        /// MessageID
        /// WorkflowClassAssembly
        /// WorkflowClassName
        /// IsAsync
        /// IsProcessed
        /// IsSuccess
        /// IsRunning
        /// IsToRetry
        /// NextAttempDelaySec
        /// CurrentStep
        /// TotalSteps
        /// CurrentAttemp
        /// MaxAttemps
        /// IsReversing
        /// HasError
        /// HasReverseError
        /// IsReversed
        /// InsertDate
        /// UpdateDate
        /// StartDate
        /// EndDate
        /// AppName.
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode.
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants).
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// A paginated result of FailedMessageQueues objects containing a list of all failed messages.
        /// </returns>
        public ApiResponse<PaginatedResult<RM.FailedMessageQueue>> GetFailedMessageQueues(int pageNum, int pageSize, int hours, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new MSGBROKER_ReadModelInterface(UserContext);

                ValidatePaginationAndSortingParameters<RM.FailedMessageQueue>(pageNum, pageSize, sortBy, sortMode);
                if  (hours <= 0)
                    throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_HOUR);

                var result = readModel.GetFailedMessageQueues(pageNum, pageSize, hours, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<RM.FailedMessageQueue>>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        #endregion
    }
}