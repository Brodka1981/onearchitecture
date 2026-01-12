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
    public class OPUserInactivity : OperationBase<object, InactiveUserManagementResult, NullWorkflowOperationValidator<object>>
    {
        private const string STATE_KEY = "INACTIVE_USER_MANAGEMENT_USERINACTIVITY";

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUserInactivity() : base(null)
        {
        }

        public override void Run()
        {
            var inactiveUserManager = new InactiveUsersManager(UserContext,
                STATE_KEY,
                DTO.InactiveUserManagement.FlowType_UserInactivity,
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
                //ottiene la lista completa degli utenti da gestire richiamando più volte il metodo WsAdmin::GetUnresettedCreditUsers con i seguenti parametri:
                var getSleepingUsersResult = wsAdminClient.GetSleepingUsers(new GetSleepingUsersRequest
                {
                    Companies = companies,
                    MinInactivityDays = minGiorniScadenza,
                    Pagination = new Pagination
                    {
                        Skip = skip,
                        Take = pageSize
                    }
                });

                if (!getSleepingUsersResult.Success)
                    throw new Exception(getSleepingUsersResult.ResultMessage);

                total = getSleepingUsersResult.Value.Total;
                var users = getSleepingUsersResult.Value?.Items;
                if (users != null)
                {
                    result.AddRange(users.Select(u => new WsAdminCloudUser(u)));
                }

                skip += users.Length;

                cloudStateManager.SetInfoMessage($"Loading users from GetSleepingUsers: {skip} / {total}");

                if ((users == null || users.Length == 0) || skip >= total)
                    break;
            }

            return result;
        }

        private DateTime CalcInactivityDays(WsAdminCloudUser user)
        {
            //calcola i giorni di inattività come differenza tra la data di esecuzione e la max tra LastRechargeDate e LastDebitTransactionDate ottenute dal WsAdmin 
            var latestDate = new[] { user.LastRechargeDate, user.LastDebitDate }.Max() ?? DateTime.MinValue;
            return latestDate;
        }

        public override void Reverse()
        {

        }

       
    }
}
