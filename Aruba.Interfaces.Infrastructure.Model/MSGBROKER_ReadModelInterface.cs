using Aruba.Business.Infrastructure.Model.Common;
using Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using System;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class MSGBROKER_ReadModelInterface : InfrastructureModelInterfaceBase
    {
        ArubaMessageBrokerReadDAL dalMessageBroker = new ArubaMessageBrokerReadDAL();

        public MSGBROKER_ReadModelInterface(UserContext userContext)
                : base(userContext)
        { }

        protected void SetDal(ArubaMessageBrokerReadDAL dal)
        {
            dalMessageBroker = dal;
        }


        public PaginatedResult<ConfigQueue> GetConfigQueues(int pageNum, int pageSize, string name = null, bool? isEnabled = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalMessageBroker.Context.USP_Infrastructure_GetConfigQueues(name, isEnabled, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(q => new ConfigQueue
                    {
                        Name = q.Name,
                        QueueName = q.QueueName,
                        QueueNameDL = q.QueueNameDL,
                        ConsumerInstances = q.ConsumerInstances,
                        ExchangeName = q.ExchangeName,
                        ExchangeNameDL = q.ExchangeNameDL,
                        DeadLetterQueueTTLSec = q.DeadLetterQueueTTLSec,
                        IsDefault = q.IsDefault,
                        IsEnabled = q.IsEnabled
                    })
                    .ToList();

                return new PaginatedResult<ConfigQueue>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<Scheduler> GetSchedulers(int pageNum, int pageSize, int? schedulerId = null, string name = null, bool? enabled = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalMessageBroker.Context.USP_Infrastructure_GetSchedulers(schedulerId, name, enabled, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(s =>
                    {
                        SchedulerUmTypes? um = null;
                        if (s.UM != null)
                        {
                            SchedulerUmTypes enumValue;
                            Enum.TryParse(s.UM, out enumValue);
                            um = enumValue;
                        }

                        SchedulerUmTypes? deltaTryExecutionUM = null;
                        if (s.DeltaTryExecutionUM != null)
                        {
                            SchedulerUmTypes enumValue;
                            Enum.TryParse(s.DeltaTryExecutionUM, out enumValue);
                            deltaTryExecutionUM = enumValue;
                        }

                        return new Scheduler
                        {
                            SchedulerID = s.SchedulerID,
                            Name = s.Name,
                            ConsoleID = s.ConsoleID,
                            CompanyID = s.CompanyID,
                            BrandID = s.BrandID,
                            Login = s.Login,
                            WorkflowClassAssembly = s.WorkflowClassAssembly,
                            WorkflowClassName = s.WorkflowClassName,
                            MessageBrokerRequest = s.MessageBrokerRequest,
                            Enabled = s.Enabled,
                            InitialDate = s.InitialDate,
                            NextDate = s.NextDate,
                            ExpiryDate = s.ExpiryDate,
                            LastExecutionDate = s.LastExecutionDate,
                            UM = um,
                            NextQuantity = s.NextQuantity,
                            IsRunning = s.IsRunning,
                            CurrentSchedulerExecutionsID = s.CurrentSchedulerExecutionsID,
                            DeltaTryExecutionQuantity = s.DeltaTryExecutionQuantity,
                            DeltaTryExecutionUM = deltaTryExecutionUM,
                            UpdateDate = s.UpdateDate
                        };
                    })
                    .ToList();

                return new PaginatedResult<Scheduler>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<MessageQueueExecStat> GetMessageQueueExecStats(int pageNum, int pageSize, int? minuteDeltaTime = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalMessageBroker.Context.USP_Infrastructure_GetMessageQueueExecStats(minuteDeltaTime, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(q => new MessageQueueExecStat
                    {
                        WorkflowClassName = q.WorkflowClassName,
                        CountRows = q.CountRows,
                        AvgQueueTime = q.AvgQueueTime,
                        MaxQueueTime = q.MaxQueueTime,
                        MinQueueTime = q.MinQueueTime,
                        AvgExecutionTime = q.AvgExecutionTime,
                        MaxExecutionTime = q.MaxExecutionTime,
                        MinExecutionTime = q.MinExecutionTime
                    })
                    .ToList();

                return new PaginatedResult<MessageQueueExecStat>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public ReloadConfigCache GetReloadConfigCache()
        {
            return RemapInfrastructureSqlException(() =>
            {
                var item = dalMessageBroker.Context.USP_Infrastructure_GetReloadConfigCache()
                    .Select(q => new ReloadConfigCache
                    {
                        ReloadConfigCacheID = q.ReloadConfigCacheID,
                        ReloadCacheKey = q.ReloadCacheKey,
                        LastReloadDate = q.LastReloadDate
                    })
                    .SingleOrDefault();

                return item;
            });
        }

        public PaginatedResult<SlowMessageQueue> GetSlowMessageQueues(int pageNum, int pageSize, int hours, int maxSec, int maxAsyncSec, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalMessageBroker.Context.USP_Infrastructure_GetSlowMessageQueues(hours, maxSec, maxAsyncSec, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(q => new SlowMessageQueue
                    {
                        MessageID = q.MessageID,
                        WorkflowClassAssembly = q.WorkflowClassAssembly,
                        WorkflowClassName = q.WorkflowClassName,
                        IsAsync = q.IsAsync,
                        IsProcessed = q.IsProcessed,
                        IsSuccess = q.IsSuccess,
                        IsRunning = q.IsRunning,
                        IsToRetry = q.IsToRetry,
                        NextAttempDelaySec = q.NextAttempDelaySec,
                        CurrentStep = q.CurrentStep,
                        TotalSteps = q.TotalSteps,
                        CurrentAttemp = q.CurrentAttemp,
                        MaxAttemps = q.MaxAttemps,
                        IsReversing = q.IsReversing,
                        HasError = q.HasError,
                        HasReverseError = q.HasReverseError,
                        IsReversed = q.IsReversed,
                        InsertDate = q.InsertDate,
                        UpdateDate = q.UpdateDate,
                        StartDate = q.StartDate,
                        EndDate = q.EndDate,
                        AppName = q.AppName,
                        RequestID = q.RequestID
                    })
                    .ToList();

                return new PaginatedResult<SlowMessageQueue>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<FailedMessageQueue> GetFailedMessageQueues(int pageNum, int pageSize, int hours, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalMessageBroker.Context.USP_Infrastructure_GetFailedMessageQueues(hours, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(q => new FailedMessageQueue
                    {
                        MessageID = q.MessageID,
                        WorkflowClassAssembly = q.WorkflowClassAssembly,
                        WorkflowClassName = q.WorkflowClassName,
                        IsAsync = q.IsAsync,
                        IsProcessed = q.IsProcessed,
                        IsSuccess = q.IsSuccess,
                        IsRunning = q.IsRunning,
                        IsToRetry = q.IsToRetry,
                        NextAttempDelaySec = q.NextAttempDelaySec,
                        CurrentStep = q.CurrentStep,
                        TotalSteps = q.TotalSteps,
                        CurrentAttemp = q.CurrentAttemp,
                        MaxAttemps = q.MaxAttemps,
                        IsReversing = q.IsReversing,
                        HasError = q.HasError,
                        HasReverseError = q.HasReverseError,
                        IsReversed = q.IsReversed,
                        InsertDate = q.InsertDate,
                        UpdateDate = q.UpdateDate,
                        StartDate = q.StartDate,
                        EndDate = q.EndDate,
                        AppName = q.AppName,
                        RequestID = q.RequestID
                    })
                    .ToList();

                return new PaginatedResult<FailedMessageQueue>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }
    }
}
