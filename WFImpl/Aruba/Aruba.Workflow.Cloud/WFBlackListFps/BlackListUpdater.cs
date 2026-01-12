using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    class BlackListUpdater
    {
        public class QueryResult
        {
            public List<string> ToBeInserted { get; set; }
            public List<string> ToBeRemoved { get; set; }

            public bool HasItems => ToBeInserted.Any() || ToBeRemoved.Any();
        }

        static readonly DateTime MinAllowedDate = new DateTime(1970, 1, 1);

        public delegate QueryResult Query(DateTime fromDate, int pageIdx, int batchSize);

        readonly string _stateKey;
        readonly Query _queryFn;
        readonly IWorkflowBase _wf;
        readonly DTO.BlacklistFps _parameter;
        readonly FPSWebApiEndpointType _fpsWebApiEndpointType;

        public BlackListUpdater(IWorkflowBase wf, string stateKey, Query queryFn, DTO.BlacklistFps parameter, FPSWebApiEndpointType fpsWebApiEndpointType)
        {
            _stateKey = stateKey;
            _queryFn = queryFn;
            _wf = wf;
            _parameter = parameter;
            _fpsWebApiEndpointType = fpsWebApiEndpointType;
        }

        public RM.BlacklistFpsResult Run()
        {
            var result = new RM.BlacklistFpsResult() { Batches = new List<RM.BlacklistBatch>() };

            var batchSize = _parameter.BatchSize.GetValueOrDefault(DTO.BlacklistFps.DEFAULT_BATCH_SIZE);

            using (var cloudState = CloudStateManager.BeginWork(_stateKey, _wf?.Message?.MessageId, _parameter.ForceExecution.GetValueOrDefault()))
            using (var fpsWebApiCaller = new FPSWebApiCaller(_fpsWebApiEndpointType))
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
                        if (queryResult.ToBeInserted.Any())
                        {
                            fpsWebApiCaller.InsertInBlacklist(queryResult.ToBeInserted).ConfigureAwait(false).GetAwaiter().GetResult();
                        }
                        batch.InsertedInBlacklist = queryResult.ToBeInserted;

                        // Utenti da rimuovere dalla black list
                        if (queryResult.ToBeRemoved.Any())
                        {
                            fpsWebApiCaller.RemoveFromBlacklist(queryResult.ToBeRemoved).ConfigureAwait(false).GetAwaiter().GetResult();
                        }
                        batch.RemovedFromBlacklist = queryResult.ToBeRemoved;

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
    }
}
