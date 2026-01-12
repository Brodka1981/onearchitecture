using System;
using System.Linq;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.WsAdminMaster;
using Aruba.Workflow.Cloud.Common;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPBlackListFps : OperationBase<DTO.BlacklistFps, RM.BlacklistFpsResult, NullWorkflowOperationValidator<DTO.BlacklistFps>>
    {
        const string STATE_KEY = "BLACKLIST_LOGIN_CLOUD";

        WsAdminMasterClient _adminMasterClient;

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public OPBlackListFps(DTO.BlacklistFps parameter) : base(parameter)
        {
        }

        public override void Reverse()
        { }

        static bool IsToBeRemoved(MasterUser mu)
        {
            var status = mu.Status.ToLowerInvariant();
            return status == "reactivated";
        }

        static bool IsToBeInserted(MasterUser mu)
        {
            var status = mu.Status.ToLowerInvariant();
            return status == "suspended" || status == "deleted";
        }

        BlackListUpdaterBase.QueryResult QueryFn(DateTime fromDate, int pageNum, int batchSize)
        {
            var r = _adminMasterClient.GetArubaUsersWithChangedStatus(new GetArubaUsersWithChangedStatusFilters
            {
                DtRiferimento = fromDate,
                Pagination = new Pagination { Take = batchSize, Skip = (pageNum - 1) * batchSize }
            });

            if (!r.Success)
                throw new Exception($"WsAdminMaster Response: {r.ResultCode} - {r.ResultMessage}");

            return new BlackListUpdaterBase.QueryResult
            {
                ToBeInserted = r.Value.Items.Where(IsToBeInserted).Select(c => c.Username).ToList(),
                ToBeRemoved = r.Value.Items.Where(IsToBeRemoved).Select(c => c.Username).ToList(),
            };
        }

        public override void Run()
        {
            using (_adminMasterClient = new ServiceManager().GetWsAdminMasterClient())
            {
                Result = new BlackListUpdaterLoginCloud(
                            wf: ParentWorkflow,
                            stateKey: STATE_KEY,
                            queryFn: QueryFn,
                            parameter: Parameter
                         )
                         .Run();
            }
        }
    }
}
