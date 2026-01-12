using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPBlackListCommSysFps : OperationBase<DTO.BlacklistFps, RM.BlacklistFpsResult, NullWorkflowOperationValidator<DTO.BlacklistFps>>
    {
        const string STATE_KEY = "BLACKLIST_CLOUD_INT";

        COMM_ReadModelInterface _commReadIntf;

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public OPBlackListCommSysFps(DTO.BlacklistFps parameter) : base(parameter)
        { }

        public override void Reverse()
        { }

        static bool IsToBeRemoved(RM.BlackListItemToSync b)
        {
            return b.Status == RM.Blacklist.BlacklistStatuses.Disabled || b.Status == RM.Blacklist.BlacklistStatuses.Deleted;
        }

        static bool IsToBeInserted(RM.BlackListItemToSync b)
        {
            return b.Status == RM.Blacklist.BlacklistStatuses.Enabled;
        }

        BlackListUpdaterBase.QueryResult QueryFn(DateTime fromDate, int pageNum, int batchSize)
        {
            var r = _commReadIntf.GetBlackListItemsToSync(fromDate, RM.BlacklistItemTypes.Emails, pageNum, batchSize);
            return new BlackListUpdaterBase.QueryResult
            {
                ToBeInserted = r.Items.Where(IsToBeInserted).Select(c => c.Item).ToList(),
                ToBeRemoved = r.Items.Where(IsToBeRemoved).Select(c => c.Item).ToList(),
            };
        }

        public override void Run()
        {
            _commReadIntf = new COMM_ReadModelInterface(UserContext);

            Result = new BlackListUpdaterCloudInt(
                        wf: ParentWorkflow,
                        stateKey: STATE_KEY,
                        queryFn: QueryFn,
                        parameter: Parameter
                     )
                     .Run();
        }
    }
}
