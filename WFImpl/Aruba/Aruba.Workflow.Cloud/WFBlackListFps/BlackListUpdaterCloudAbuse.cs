using System.Collections;
using System.Linq;
using Aruba.Workflow.Cloud.Common;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    class BlackListUpdaterCloudAbuse : BlackListUpdaterBase
    {
        public BlackListUpdaterCloudAbuse(IWorkflowBase wf, string stateKey, Query queryFn,
            DTO.BlacklistFps parameter)
            : base(wf, stateKey, queryFn, parameter)
        { }

        protected override void InsertInBlacklist(FPSWebApiCaller fpsWebApiCaller, ICollection accounts)
        {
            var cloudAccounts = accounts.Cast<FPSWebApiCaller.InsertInCloudBlacklistRequest>();
            fpsWebApiCaller.InsertInCloudAbuseBlacklist(cloudAccounts).ConfigureAwait(false).GetAwaiter().GetResult();
        }

        protected override void RemoveFromBlacklist(FPSWebApiCaller fpsWebApiCaller, ICollection accounts)
        {
            var cloudAccounts = accounts.Cast<string>();
            fpsWebApiCaller.RemoveFromCloudAbuseBlacklist(cloudAccounts).ConfigureAwait(false).GetAwaiter().GetResult();
        }
    }
}
