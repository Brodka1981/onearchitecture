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
    public class OPUserSuspended : OperationBase<object, InactiveUserManagementResult, NullWorkflowOperationValidator<object>>
    {
        private const string STATE_KEY = "INACTIVE_USER_MANAGEMENT_USERSUSPENDED";

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUserSuspended() : base(null)
        {
        }

        public override void Run()
        {
            var inactiveUserManager = new InactiveUsersManager(UserContext,
                STATE_KEY,
                DTO.InactiveUserManagement.FlowType_UserSuspended,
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
                var getSuspendedUsersResult = wsAdminClient.GetSuspendedUsers(new GetSuspendedUsersRequest
                {
                    Companies = companies,
                    MinDays = minGiorniScadenza,
                    Pagination = new Pagination
                    {
                        Skip = skip,
                        Take = pageSize
                    }
                });

                if (!getSuspendedUsersResult.Success)
                    throw new Exception(getSuspendedUsersResult.ResultMessage);

                total = getSuspendedUsersResult.Value.Total;
                var users = getSuspendedUsersResult.Value?.Items;
                if (users != null)
                {
                    result.AddRange(users.Select(u => new WsAdminCloudUser(u)));
                }

                skip += users.Length;

                cloudStateManager.SetInfoMessage($"Loading users from GetSuspendedUsers: {skip} / {total}");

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
