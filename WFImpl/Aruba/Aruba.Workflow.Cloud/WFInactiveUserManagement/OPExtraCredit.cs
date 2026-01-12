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
    public class OPExtraCredit : OperationBase<object, InactiveUserManagementResult, NullWorkflowOperationValidator<object>>
    {
        private const string STATE_KEY = "INACTIVE_USER_MANAGEMENT_EXTRACREDIT";

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPExtraCredit() : base(null)
        {
        }

        public override void Run()
        {
            var inactiveUserManager = new InactiveUsersManager(UserContext,
                STATE_KEY,
                DTO.InactiveUserManagement.FlowType_ExtraCredit,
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
                var getUnresettedUsersResult = wsAdminClient.GetUnresettedCreditUsers(new ServiceReferences.WsAdminService.GetUnresettedCreditUsersRequest
                {
                    Companies = companies,
                    MinDays = minGiorniScadenza,
                    Pagination = new Pagination
                    {
                        Skip = skip,
                        Take = pageSize
                    }
                });

                if (!getUnresettedUsersResult.Success)
                    throw new Exception(getUnresettedUsersResult.ResultMessage);

                total = getUnresettedUsersResult.Value.Total;
                var users = getUnresettedUsersResult.Value?.Items;
                if (users != null)
                {
                    result.AddRange(users.Select(u => new WsAdminCloudUser(u)));
                }
                
                skip += users.Length;

                cloudStateManager.SetInfoMessage($"Loading users from GetUnresettedCreditUsers: {skip} / {total}");

                if ((users == null || users.Length == 0) || skip >= total)
                    break;
            }

            return result;
        }


        private DateTime CalcInactivityDays(WsAdminCloudUser user)
        {
            //calcola i giorni di inattività come differenza tra la data di esecuzione e la LastRechargeDate ottenute dal WsAdmin
            var lastRechargeDate = user.LastRechargeDate ?? DateTime.MinValue;
            return lastRechargeDate;
        }

        public override void Reverse()
        {

        }

       
    }
}
