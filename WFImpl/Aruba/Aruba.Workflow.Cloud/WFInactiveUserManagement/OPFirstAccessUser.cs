using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using Aruba.ServiceReferences.WsAdminService;
using static Aruba.Workflow.Cloud.InactiveUsersManager;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class OPFirstAccessUser : OperationBase<object, InactiveUserManagementResult, NullWorkflowOperationValidator<object>>
    {
        private const string STATE_KEY = "INACTIVE_USER_MANAGEMENT_FIRSTACCESS";

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPFirstAccessUser() : base(null)
        {
        }

        public override void Run()
        {
            var inactiveUserManager = new InactiveUsersManager(UserContext,
                STATE_KEY,
                DTO.InactiveUserManagement.FlowType_FirstAccessUser,
                ParentWorkflow?.Message?.MessageId,
                GetCloudUsers,
                CalcInactivityDays);

            Result = inactiveUserManager.Run();
        }

        private IReadOnlyCollection<WsAdminCloudUser> GetCloudUsers(CloudStateManager cloudStateManager, WsAdminClient wsAdminClient,
            string[] companies, ConfigEvento[] eventsConfigs, int pageSize)
        {
            var result = new List<WsAdminCloudUser>();

            var minGiorniScadenza = eventsConfigs.Min(e => e.GiorniScadenza);

            var skip = 0;
            long total;
            while (true)
            {
                var getFirstAccessUsersResult = wsAdminClient.GetFirstAccessUsers(new GetFirstAccessUsersRequest
                {
                    Companies = companies,
                    MinDays = minGiorniScadenza,
                    Pagination = new Pagination
                    {
                        Skip = skip,
                        Take = pageSize
                    }
                });

                if (!getFirstAccessUsersResult.Success)
                    throw new Exception(getFirstAccessUsersResult.ResultMessage);

                total = getFirstAccessUsersResult.Value.Total;
                var users = getFirstAccessUsersResult.Value?.Items;
                if (users != null)
                {
                    result.AddRange(users.Select(u => new WsAdminCloudUser(u)));
                }

                skip += users.Length;

                cloudStateManager.SetInfoMessage($"Loading users from GetFirstAccessUsers: {skip} / {total}");

                if ((users == null || users.Length == 0) || skip >= total)
                    break;
            }

            return result;
        }

        private DateTime CalcInactivityDays(WsAdminCloudUser user)
        {
            //non devo controllare nessuna data in questo flusso
            return DateTime.MinValue;
        }

        public override void Reverse()
        {

        }

       
    }
}
