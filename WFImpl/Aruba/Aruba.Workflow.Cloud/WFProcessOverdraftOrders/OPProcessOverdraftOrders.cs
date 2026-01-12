using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CloudComputing;
using Aruba.ServiceReferences.WsAdminMaster;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPProcessOverdraftOrders 
        : OperationBase<DTO.ProcessOverdraftOrders, RM.ProcessOverdraftOrdersResult, NullWorkflowOperationValidator<DTO.ProcessOverdraftOrders>>
    {
        const string STATE_KEY = "PROCESS_OVERDRAFT_ORDERS";

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public OPProcessOverdraftOrders(DTO.ProcessOverdraftOrders parameter) : base(parameter)
        {
        }

        public override void Reverse()
        { }

        public override void Run()
        {
            Result = new RM.ProcessOverdraftOrdersResult() { Success = false };
            var logs = new StringBuilder();
            uint cnt = 0;

            using (var wsCloud = new ServiceManager().GetCloudComputingService())
            using (var cloudState = CloudStateManager.BeginWork(STATE_KEY, ParentWorkflow?.Message?.MessageId, false))
            {
                try
                {

                    #region DEPRECATED - I contratti commerciali non sono più gestiti
                    //#region Commercial order

                    //var referenceDay = DateTime.Now;

                    //var commercialUsers = wsCloud.GetCommercialUsersToBalance(referenceDay);

                    //if (!commercialUsers.Success)
                    //    throw new Exception(string.Format("GetCommercialUsersToBalance error: {0}", commercialUsers.ResultMessage));

                    //var userToIgnore = new List<int>();
                    //foreach (var commercialUser in commercialUsers.Value)
                    //{
                    //    cloudState.SetInfoMessage($"BalanceContractualResources: {(++cnt).ToString()} / {commercialUsers.Value.Length.ToString()}");

                    //    var balanceRes = wsCloud.BalanceContractualResources(commercialUser, referenceDay);
                    //    if (!balanceRes.Success)
                    //    {
                    //        if (!Parameter.ForceNegative.GetValueOrDefault())
                    //        {
                    //            userToIgnore.Add(commercialUser);
                    //        }
                    //        logs.AppendFormat("BalanceContractualResources error for user {0} : {1}", commercialUser, balanceRes.ResultMessage);
                    //    }
                    //}


                    //#endregion Commercial order

                    //var nextCommercialUsersToBalance = wsCloud.GetCommercialUsersToBalance(referenceDay.AddMonths(1));

                    //if (!nextCommercialUsersToBalance.Success)
                    //    throw new Exception(string.Format("GetCommercialUsersToBalance_next error: {0}", nextCommercialUsersToBalance.ResultMessage));

                    //var usersNotYetBalanced = nextCommercialUsersToBalance.Value.Where(x => !commercialUsers.Value.Contains(x)).ToList();
                    #endregion

                    #region Recupero gli account che stanno utlizzando un fido

                    //Elaborazione utenti con credito negativo...

                    var users = wsCloud.GetNegativeBalanceUsers();

                    if (!users.Success)
                        throw new Exception(string.Format("GetNegativeBalanceUsers error: {0}", users.ResultMessage));

                    #endregion

                    #region Per ogni utente effettuo una ricarica pari al fido utilizzato
                    cnt = 0;
                    foreach (var user in users.Value)
                    {
                        cloudState.SetInfoMessage($"OverdraftRecharge: {(++cnt).ToString()} / {users.Value.Length.ToString()}");

                        #region DEPRECATED - I contratti commerciali non sono più gestiti
                        // avoid users from commercial orders that is created in current month
                        //if (usersNotYetBalanced.Contains(user.ID)) continue;

                        // If balance for user was failed and ForceNegative is off - we need to skip user
                        //if (!Parameter.ForceNegative.GetValueOrDefault() && user.UserType == AdminUserType.User && userToIgnore.Contains(user.ID))
                        //{
                        //    logs.AppendFormat("[{0}] -" + user.UserType.ToString() + "{1}, User could not be processed because of error in BalanceContractualResources", this.GetType().Name, user.ID);
                        //    continue;
                        //}
                        #endregion

                        OverdraftRecharge recharge = new OverdraftRecharge()
                        {
                            Amount = user.Balance,
                            ID = user.ID,
                            IpRequest = GetIP(),
                            UserType = user.UserType == AdminUserType.Reseller ? UserType.Reseller : UserType.User,
                            ReferenceDate = null
                        };
                        var result = wsCloud.SaveOverdraftRecharge(recharge);
                        if (result.Success)
                        {
                            if (result.Value.IDordine == 0)
                                logs.AppendFormat("Overdraft recharge called for User {0} when it was a recharge order has already generated for this period.", user.ID);
                        }
                        else
                        {
                            logs.AppendFormat("[{0}] -" + user.UserType.ToString() + "{1}, Errore: {2}", this.GetType().Name, user.ID, result.ResultMessage);
                        }
                    }
                    #endregion

                    Result.Success = true;
                    cloudState.SetInfoMessage(null);
                    cloudState.UpdateLastSyncDate(DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    cloudState.SetError(ex);
                    throw;
                }
                finally
                {
                    Result.Logs = logs.ToString();
                }
            }
        }

        private string GetIP()
        {
            string strHostName = "";
            strHostName = System.Net.Dns.GetHostName();
            System.Net.IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
            var ipv4IPs = ipEntry.AddressList.Where(a => a.AddressFamily != AddressFamily.InterNetworkV6).ToList();
            return ipv4IPs.Last().ToString();
        }
    }
}

