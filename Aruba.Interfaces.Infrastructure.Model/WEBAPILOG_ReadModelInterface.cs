using Aruba.Business.Infrastructure.Model.Common;
using Aruba.Business.Infrastructure.Model.ReadModel.WebApiLog;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using System;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class WEBAPILOG_ReadModelInterface : InfrastructureModelInterfaceBase
    {
        ArubaWebApiLogReadDAL dalWebApiLog = new ArubaWebApiLogReadDAL();

        public WEBAPILOG_ReadModelInterface(UserContext userContext)
                : base(userContext)
        { }

        protected void SetDal(ArubaWebApiLogReadDAL dal)
        {
            dalWebApiLog = dal;
        }

        public PaginatedResult<WebApiExecStat> GetWebApiExecStats(int pageNum, int pageSize, int? minuteDeltaTime = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalWebApiLog.Context.USP_Infrastructure_GetWebApiExecStats(minuteDeltaTime, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(q => new WebApiExecStat
                    {
                        Request_Controller = q.Request_Controller,
                        Request_Action = q.Request_Action,
                        CountRows = q.CountRows,
                        AvgExecutionTime = q.AvgExecutionTime,
                        MaxExecutionTime = q.MaxExecutionTime,
                        MinExecutionTime = q.MinExecutionTime
                    })
                    .ToList();

                return new PaginatedResult<WebApiExecStat>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<SlowWebAPIs> GetSlowWebAPIs(int pageNum, int pageSize, int hours, int maxSec, int maxAsyncSec, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalWebApiLog.Context.USP_Infrastructure_GetSlowWebAPIs(hours, maxSec, maxAsyncSec, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(q => new SlowWebAPIs
                    {
                        LogId = q.LogId,
                        LogDate = q.LogDate,
                        LogLevel = q.LogLevel,
                        Request_Date = q.Request_Date,
                        Request_Controller = q.Request_Controller,
                        Request_Action = q.Request_Action,
                        Request_Method = q.Request_Method,
                        Response_Date = q.Response_Date,
                        Response_Success = q.Response_Success,
                        Response_ResultCode = q.Response_ResultCode,
                        Response_ResultMessage = q.Response_ResultMessage,
                        Request_RequestID = q.Request_RequestID,
                        Request_IsAsync = q.Request_IsAsync
                    })
                    .ToList();

                return new PaginatedResult<SlowWebAPIs>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<FailedWebAPIs> GetFailedWebAPIs(int pageNum, int pageSize, int hours, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalWebApiLog.Context.USP_Infrastructure_GetFailedWebAPIs(hours, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(q => new FailedWebAPIs
                    {
                        LogId = q.LogId,
                        LogDate = q.LogDate,
                        LogLevel = q.LogLevel,
                        Request_Date = q.Request_Date,
                        Request_Controller = q.Request_Controller,
                        Request_Action = q.Request_Action,
                        Request_Method = q.Request_Method,
                        Response_Date = q.Response_Date,
                        Response_Success = q.Response_Success,
                        Response_ResultCode = q.Response_ResultCode,
                        Response_ResultMessage = q.Response_ResultMessage,
                        Request_RequestID = q.Request_RequestID,
                        Request_IsAsync = q.Request_IsAsync
                    })
                    .ToList();

                return new PaginatedResult<FailedWebAPIs>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }
    }
}
