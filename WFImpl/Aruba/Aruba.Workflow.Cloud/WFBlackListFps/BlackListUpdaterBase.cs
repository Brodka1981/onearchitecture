using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    abstract class BlackListUpdaterBase
    {
        public class QueryResult
        {
            public ICollection ToBeInserted { get; set; }
            public ICollection ToBeRemoved { get; set; }

            public bool HasItems => ToBeInserted.Count > 0 || ToBeRemoved.Count > 0;
        }

        static readonly DateTime MinAllowedDate = new DateTime(1970, 1, 1);

        public delegate QueryResult Query(DateTime fromDate, int pageIdx, int batchSize);

        readonly string _stateKey;
        readonly Query _queryFn;
        readonly IWorkflowBase _wf;
        readonly DTO.BlacklistFps _parameter;

        public BlackListUpdaterBase(IWorkflowBase wf, string stateKey, Query queryFn, DTO.BlacklistFps parameter)
        {
            _stateKey = stateKey;
            _queryFn = queryFn;
            _wf = wf;
            _parameter = parameter;
        }

        public RM.BlacklistFpsResult Run()
        {
            var result = new RM.BlacklistFpsResult() { Batches = new List<RM.BlacklistBatch>() };

            var batchSize = _parameter.BatchSize.GetValueOrDefault(DTO.BlacklistFps.DEFAULT_BATCH_SIZE);

            using (var cloudState = CloudStateManager.BeginWork(_stateKey, _wf?.Message?.MessageId, _parameter.ForceExecution.GetValueOrDefault()))
            using (var fpsWebApiCaller = new FPSWebApiCaller())
            {
                try
                {
                    RM.BlacklistBatch batch;
                    DateTime lastQueryDate;

                    var fromDate = cloudState.LastSyncedDate ?? MinAllowedDate;
                    for (int pageNum = 1; true; pageNum++)
                    {
                        lastQueryDate = DateTime.UtcNow;
                        var queryResult = _queryFn(fromDate, pageNum, batchSize);

                        if (!queryResult.HasItems)
                            break;

                        batch = new RM.BlacklistBatch();

                        // Utenti da inserire in black list
                        if (queryResult.ToBeInserted.Count > 0)
                        {
                            InsertInBlacklist(fpsWebApiCaller, queryResult.ToBeInserted);
                        }
                        batch.InsertedInBlacklist = queryResult.ToBeInserted.Cast<object>().ToList();

                        // Utenti da rimuovere dalla black list
                        if (queryResult.ToBeRemoved.Count > 0)
                        {
                            RemoveFromBlacklist(fpsWebApiCaller, queryResult.ToBeRemoved);
                        }
                        batch.RemovedFromBlacklist = queryResult.ToBeRemoved.Cast<object>().ToList();

                        result.Batches.Add(batch);
                    }

                    cloudState.UpdateLastSyncDate(lastQueryDate);
                }
                catch (Exception ex)
                {
                    cloudState.SetError(ex);
                    throw;
                }
            }

            return result;
        }

        protected abstract void InsertInBlacklist(FPSWebApiCaller fpsWebApiCaller, ICollection o);

        protected abstract void RemoveFromBlacklist(FPSWebApiCaller fpsWebApiCaller, ICollection o);
    }
}
