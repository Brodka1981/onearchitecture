using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using Aruba.ServiceReferences.WsAdminService;
using static Aruba.Workflow.Cloud.InactiveUsersManager;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class OPUsersWithoutAutorecharge : OperationBase<object, InactiveUserManagementResult, NullWorkflowOperationValidator<object>>
    {
        private const string STATE_KEY = "INACTIVE_USER_MANAGEMENT_USERSWITHOUTAUTORECHARGE";

        public OPUsersWithoutAutorecharge() : base(null)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override void Run()
        {
            var inactiveUserManager = new InactiveUsersManager(UserContext,
                STATE_KEY,
                DTO.InactiveUserManagement.FlowType_Autorecharge,
                ParentWorkflow?.Message?.MessageId,
                GetCloudUsers,
                CalcInactivityDays,
                true);

            Result = inactiveUserManager.Run();
        }

        private IReadOnlyCollection<WsAdminCloudUser> GetCloudUsers(CloudStateManager cloudStateManager, WsAdminClient wsAdminClient,
          string[] companies, ConfigEvento[] eventsConfigs, int pageSize)
        {
            var cloudRM = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var result = new List<WsAdminCloudUser>();

            // ottengo da technorail gli utenti con autoricarica disattivata
            var usersWithoutAutorecharge = cloudRM.GetUsersWithoutAutorecharge()
                .Where(uwa => uwa.UserID != null).ToList();

            var skip = 0;
            long total = usersWithoutAutorecharge.Count;
            while (true)
            {
                var fromTechnorail = usersWithoutAutorecharge.Skip(skip).Take(pageSize);

                // passo l'elendo degli userid al wsadmin per fare la join con gli utenti attivi (balance>0 e lasttransactiondate<>creationdate)
                var getUsersToProcess = wsAdminClient.CheckUsersAccountActivity(fromTechnorail
                    .Select(uwa => uwa.UserID.Value)
                    .ToArray());
                
                
                if (!getUsersToProcess.Success)
                    throw new Exception(getUsersToProcess.ResultMessage);

                var users = getUsersToProcess.Value;
                if (users != null)
                    result.AddRange(users.Select(u => new WsAdminCloudUser(u, fromTechnorail.FirstOrDefault(ut => ut.UserID == u.UserID).LastEnabledOrDisabledDate)));

                skip += pageSize;

                cloudStateManager.SetInfoMessage($"Loading users from CheckUsersAccountActivity: {skip} / {total}");

                if (skip >= total)
                    break;
            }

            return result;
        }

        private DateTime CalcInactivityDays(WsAdminCloudUser user)
        {
            var latestDate = new[] { user.LastEnabledOrDisabledDate, user.LastEventLogDate }.Max() ?? DateTime.MinValue;
            return latestDate;
        }

        public override void Reverse()
        {
        }
    }
}
