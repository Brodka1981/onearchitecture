using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using Newtonsoft.Json;
using RS;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Sms
{
    public class OPSmsClearProfileCredit : OperationBase<SmsClearProfileCreditInternal, SmsClearProfileCreditResult, NullWorkflowOperationValidator<SmsClearProfileCreditInternal>>
    {
        public OPSmsClearProfileCredit(SmsClearProfileCreditInternal parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public override void Reverse()
        {
        }

        private string _trendooHost = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Host"];
        private string _trendooAdminUserName = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Username"];
        private string _trendooAdminPassword = System.Configuration.ConfigurationManager.AppSettings["Trendoo_Password"];

        public override void Run()
        {
            Result = new SmsClearProfileCreditResult { IdSmsMobyt = Parameter.IdSmsMobyt, ProfileName = Parameter.ProfileName };

            bool isProfileDeactivated = false;
            var technorailDal = new ArubaTechnorailDAL();
            decimal remainingCreditsEuro = 0;
            try
            {
                if (Parameter.IsTrendoo)
                {
                    if (!Parameter.IdSubAccount.HasValue)
                    {
                        throw new WorkflowOperationException(MessageCodesSms.ERR_SMSMIGRATION_CLEARPROFILCREDIT_SUBACCOUNTNOTEXISTS.AddPar(Parameter.IdSmsMobyt));
                    }

                    ISmsRestConnection adminClient;
                    adminClient = ExecutionCallWrapper(() => ServiceManager.GetTrendooRestClient(), "GetTrendooRestClient", "(null)");

                    var subaccountInfo = new Subaccount { Login = Parameter.ProfileName, IdSubaccount = Parameter.IdSubAccount.Value };
                    remainingCreditsEuro = ExecutionCallWrapper(() => GetTrendooCreditEuro(subaccountInfo), "GetTrendooCreditEuro", JsonConvert.SerializeObject(subaccountInfo));

                    if (remainingCreditsEuro > 0)
                    {
                        ClearTrendooCredit(Parameter.LastClearCreditDate, adminClient, subaccountInfo);
                    }
                    technorailDal.ArubaTechnorailContext.USP_SmsCart_SetProfileCreditsCleared(Parameter.IdSmsMobyt, remainingCreditsEuro);
                    isProfileDeactivated = true;
                    BlockTrendooProfile(adminClient, subaccountInfo);
                }
                else
                {
                    var servReadModel = new SERV_ReadModelInterface(UserContext);

                    CheckMobytUserStatusResult mobytUserStatus = ExecutionCallWrapper(() => servReadModel.CheckMobytUserStatus(Parameter.MobytIdentifier), "CheckMobytUserStatus", Parameter.MobytIdentifier);

                    if (mobytUserStatus.Success && mobytUserStatus.Enabled)
                    {
                        remainingCreditsEuro = mobytUserStatus.Credit;
                    }

                    technorailDal.ArubaTechnorailContext.USP_SmsCart_SetProfileCreditsCleared(Parameter.IdSmsMobyt, remainingCreditsEuro);
                    isProfileDeactivated = true;
                    ExecutionCallWrapper(() => servReadModel.BlockMobytProfile(Parameter.MobytIdentifier), "BlockMobytProfile", Parameter.MobytIdentifier);
                }
                Result.IsSuccess = true;
            }
            catch (WorkflowOperationException ex)
            {
                Result.IsSuccess = false;
                Result.ErrorMessage = ex.Message;
                Result.Exception = ex;
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;
                Result.ErrorMessage = MessageCodesSms.ERR_SMSMIGRATION_CLEARPROFILCREDIT_GENERALEXCEPTION.Message;
                Result.Exception = new WorkflowOperationException(MessageCodesSms.ERR_SMSMIGRATION_CLEARPROFILCREDIT_FAILED.AddPar(Parameter.IdSmsMobyt))
                {
                    SystemException = ex
                };
            }

            try
            {
                if (!isProfileDeactivated)
                {
                    technorailDal.ArubaTechnorailContext.USP_SmsCart_SetProfileCreditsCleared(Parameter.IdSmsMobyt, null);
                }
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;
                Result.ErrorMessage = MessageCodesSms.ERR_SMSMIGRATION_CLEARPROFILCREDIT_FAILED.Message;
                Result.Exception = new WorkflowOperationException(MessageCodesSms.ERR_SMSMIGRATION_CLEARPROFILCREDIT_FAILED.AddPar(Parameter.IdSmsMobyt))
                {
                    SystemException = ex
                };
            }

            if (!Result.IsSuccess)
                throw Result.Exception;
        }

        private void ClearTrendooCredit(DateTime? lastClearCreditDate, ISmsRestConnection adminClient, Subaccount subaccountInfo)
        {
            List<CreditMovement> purchases = ExecutionCallWrapper(() => adminClient.GetPurchases(subaccountInfo), "GetPurchases", JsonConvert.SerializeObject(subaccountInfo));

            IEnumerable<CreditMovement> purchasesToDelete = purchases.Where(purchase => purchase.Super_to_sub && !purchases.Any(comparedPurchase => !comparedPurchase.Super_to_sub && comparedPurchase.Id_purchase == purchase.Id_purchase));
            if (lastClearCreditDate.HasValue)
            {
                purchasesToDelete = purchasesToDelete.Where(purchase => purchase.Recording_date.Date >= lastClearCreditDate.Value.Date);
            }

            foreach (CreditMovement purchaseToDelete in purchasesToDelete)
            {
                ExecutionCallWrapper(() => adminClient.DeletePurchase(purchaseToDelete), "DeletePurchase", JsonConvert.SerializeObject(new { purchaseToDelete.Id_purchase, purchaseToDelete.Amount, purchaseToDelete.AvailableAmount }));
            }
        }

        public void BlockTrendooProfile(ISmsRestConnection adminClient, Subaccount profile)
        {
            SSO_ReadModelInterface ssoModel = new SSO_ReadModelInterface(UserContext);
            var Trendoo_blocked_account_Password = System.Configuration.ConfigurationManager.AppSettings["Trendoo.BlockedAccounts.Password"];
            ExecutionCallWrapper(() => ssoModel.SmsResetPassword(new Business.DTO.SmsResetPassword() { SmsLogin = profile.Login, NewPassword = new SecureString(Trendoo_blocked_account_Password) }, _trendooHost, _trendooAdminUserName, _trendooAdminPassword), "SmsResetPassword", "(null)");

            //need to pass RegistrationEmail  as null -> can be set only once and in put method trendoo don't check if it didn't have changed
            Subaccount subaccount = ExecutionCallWrapper(() => adminClient.GetSubaccount(profile.IdSubaccount), "GetSubaccount", profile.IdSubaccount);

            subaccount.RegistrationEmail = null;
            ExecutionCallWrapper(() => adminClient.LockSubaccount(subaccount), "LockSubaccount", JsonConvert.SerializeObject(subaccount));
        }

        private decimal GetTrendooCreditEuro(Subaccount profile)
        {
            SSO_ReadModelInterface ssoModel = new SSO_ReadModelInterface(UserContext);
            return ssoModel.SmsGetSubAccountCreditEuro(profile.IdSubaccount, _trendooHost, _trendooAdminUserName, _trendooAdminPassword);
        }

        private TResult ExecutionCallWrapper<TResult>(Func<TResult> caller, string methodName, object methodParameter)
        {
            try
            {
                return caller();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMSMIGRATION_CLEARPROFILCREDIT_REMOTEREQUESTFAILED.AddPar(methodName, methodParameter), ex);
            }
        }
        private void ExecutionCallWrapper(Action caller, string methodName, object methodParameter)
        {
            try
            {
                caller();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMSMIGRATION_CLEARPROFILCREDIT_REMOTEREQUESTFAILED.AddPar(methodName, methodParameter), ex);
            }
        }
    }
}