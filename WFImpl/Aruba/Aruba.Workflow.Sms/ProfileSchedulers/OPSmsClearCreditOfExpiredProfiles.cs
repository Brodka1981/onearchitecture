using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using Aruba.Workflow.Sms.Helpers;
using RS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPSmsClearCreditOfExpiredProfiles : OperationBase<bool, ReadModel.ProfileSchedulerResult, NullWorkflowOperationValidator<bool>>
    {
        public OPSmsClearCreditOfExpiredProfiles(bool parameter) : base(parameter)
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
            Result = new ReadModel.ProfileSchedulerResult();

            try
            {
                var periodMonth = int.Parse(ConfigurationManager.AppSettings["Sms.Trendoo.ClearCreditOfExpiredProfiles.LastUsePeriodMonth"]);
                
                var profileBatchSize = int.Parse(ConfigurationManager.AppSettings["Sms.Trendoo.ClearCreditOfExpiredProfiles.ProfileProcessingBatchSize"]);

                var technorailDal = new ArubaTechnorailDAL();
                var trendooProfiles = technorailDal.ArubaTechnorailContext.USP_SmsCart_GetTrendooProfilesForExpiredCreditsClear(periodMonth).ToArray();

                int processedProfileCount = 0;

                while (true)
                {
                    var profileBatch = trendooProfiles.Skip(processedProfileCount).Take(profileBatchSize).ToArray();
#if DEBUG
                    //var profileName = "Sms58995";
                    //profileBatch = trendooProfiles.Where(p => p.ProfileName == profileName).ToArray();
#endif
                    if (profileBatch.Length == 0)
                    {
                        break;
                    }
                    Task<ReadModel.ProfileSchedulerResult.ProfileInfo>[] clearProfileCreditsTasks =
                        profileBatch.Select(profile => Task.Run(() => ClearProfileCredits(profile.ProfileName, profile.IDSmsMobyt, profile.IdentificativoMobyt, profile.LastClearCreditDate, profile.Email, profile.FlagUsaTrendoo, profile.IDSubAccount))).ToArray();
                    Task.WaitAll(clearProfileCreditsTasks);

                    Result.ProcessedProfiles.AddRange(clearProfileCreditsTasks.Select(task => task.Result));

                    processedProfileCount = processedProfileCount + profileBatch.Length;
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_CLEARCREDIT_EXPIREDPROFILE_PROCESS_FAILURE)
                {
                    SystemException = e
                };
            }

            var profilesWithError = Result.ProcessedProfiles.Where(profile => !profile.Success).ToList();
            if (profilesWithError.Count > 0)
            {
                var profilesError = string.Join(", ", profilesWithError.Select(profile => "ProfileName: " + profile.ProfileName + ", Error: " + profile.Error));

                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_CLEARCREDIT_EXPIREDPROFILE_PROFILE_FAILURE, profilesError);
            }
        }

        ReadModel.ProfileSchedulerResult.ProfileInfo ClearProfileCredits(string profileName, int idSmsMobyt, string identificativoMobyt, DateTime? lastClearCreditDate, string customerEmail, bool isTrendoo, int? idSubAccount)
        {
            var result = new ReadModel.ProfileSchedulerResult.ProfileInfo
            {
                ProfileName = profileName,
                SmsMobytId = idSmsMobyt,
                Success = true
            };

            try
            {
                var technorailDal = new ArubaTechnorailDAL();
                decimal remainingCreditsEuro = 0;

                if (isTrendoo)
                {
                    ISmsRestConnection adminClient;
                    try
                    {
                        adminClient = ServiceManager.GetTrendooRestClient();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Error doing ServiceManager.GetTrendooRestClient()", ex);
                    }
                    

                    var subaccountInfo = new Subaccount { Login = profileName };

                    if (idSubAccount.HasValue)
                    {
                        subaccountInfo.IdSubaccount = idSubAccount.Value;

                        try
                        {
                            remainingCreditsEuro = GetTrendooCreditEuro(subaccountInfo);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception("Error doing GetTrendooCreditEuro", ex);
                        }
                        

                        if (remainingCreditsEuro > 0)
                        {
                            try
                            {
                                ClearTrendooCredit(profileName, lastClearCreditDate, adminClient, subaccountInfo);
                            }
                            catch (Exception ex)
                            {
                                throw new Exception("Error doing ClearTrendooCredit", ex);
                            }
                        }

                        try
                        {
                            SendExpiredNotification(profileName, customerEmail);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception("Error doing SendExpiredNotification", ex);
                        }

                        try
                        {
                            technorailDal.ArubaTechnorailContext.USP_SmsCart_SetProfileCreditsCleared(idSmsMobyt, remainingCreditsEuro);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception("Error doing USP_SmsCart_SetProfileCreditsCleared", ex);
                        }

                        try
                        {
                            BlockTrendooProfile(adminClient, subaccountInfo);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception("Error doing BlockTrendooProfile", ex);
                        }
                        
                    }
                    else
                    {
                        throw new Exception("idSubAccount mancante.");
                    }
                }
                else
                {
                    var servReadModel = new SERV_ReadModelInterface(UserContext);

                    var mobytUserStatus = servReadModel.CheckMobytUserStatus(identificativoMobyt);
                    if (mobytUserStatus.Success && mobytUserStatus.Enabled)
                    {
                        remainingCreditsEuro = mobytUserStatus.Credit;
                    }

                    SendExpiredNotification(profileName, customerEmail);

                    technorailDal.ArubaTechnorailContext.USP_SmsCart_SetProfileCreditsCleared(idSmsMobyt, remainingCreditsEuro);

                    servReadModel.BlockMobytProfile(identificativoMobyt);
                }
            }
            catch (Exception e)
            {
                result.Success = false;
                result.Error = e.ToString();
            }

            return result;
        }

        private void ClearTrendooCredit(string profileName, DateTime? lastClearCreditDate, ISmsRestConnection adminClient, Subaccount subaccountInfo)
        {
            List<CreditMovement> purchases = adminClient.GetPurchases(subaccountInfo);

            IEnumerable<CreditMovement> purchasesToDelete = purchases.Where(purchase => purchase.Super_to_sub && !purchases.Any(comparedPurchase => !comparedPurchase.Super_to_sub && comparedPurchase.Id_purchase == purchase.Id_purchase));
            if (lastClearCreditDate.HasValue)
            {
                purchasesToDelete = purchasesToDelete.Where(purchase => purchase.Recording_date.Date >= lastClearCreditDate.Value.Date);
            }

            var subaccount = adminClient.GetSubaccount(subaccountInfo.IdSubaccount);

            foreach (CreditMovement purchaseToDelete in purchasesToDelete)
            {
                adminClient.DeletePurchase(purchaseToDelete);

                //try
                //{
                //    adminClient.DeletePurchase(purchaseToDelete);
                //}
                ////catch (SMSCRemoteException e)
                //{
                //    //OLD   if (e.ErrorCode != 104 && e.ErrorCode != 7) // 104 = no credit to delete (if purchase is partially used)
                //    if (e.ErrorCode != 404) // 404 = no credit to delete (if purchase is partially used)
                //    {
                //        throw;
                //    }
                //}
            }
        }

        public void BlockTrendooProfile(ISmsRestConnection adminClient, Subaccount profile)
        {
            SSO_ReadModelInterface ssoModel = new SSO_ReadModelInterface(UserContext);
            var Trendoo_blocked_account_Password = System.Configuration.ConfigurationManager.AppSettings["Trendoo.BlockedAccounts.Password"];

            ssoModel.SmsResetPassword(new Business.DTO.SmsResetPassword() { SmsLogin = profile.Login, NewPassword = new SecureString(Trendoo_blocked_account_Password) }, _trendooHost, _trendooAdminUserName, _trendooAdminPassword);
            //adminClient.Token = "";
            
            //need to pass RegistrationEmail  as null -> can be set only once and in put method trendoo don't check if it didn't have changed
            profile.RegistrationEmail = null;
            adminClient.LockSubaccount(profile);
        }

        private decimal GetTrendooCreditEuro(Subaccount profile)
        {
            SSO_ReadModelInterface ssoModel = new SSO_ReadModelInterface(UserContext);
            return ssoModel.SmsGetSubAccountCreditEuro(profile.IdSubaccount, _trendooHost, _trendooAdminUserName, _trendooAdminPassword);
        }


        private decimal GetNewTrendooCreditQuantity(ISmsRestConnection adminClient, Subaccount profile)
        {
            List<RS.Credit> _return = adminClient.GetSubaccountCredits(profile);

            var credit = _return.Sum(creditInfo => creditInfo.Count);

            return credit;
        }


        private void SendExpiredNotification(string profileName, string customerEmail)
        {
            //var postNotificationEvent = new DTO.PostNotificationEvent()
            //{
            //    DeliveryData = new[]
            //    {
            //            new DTO.PostDeliveryData
            //            {
            //                ChannelID = (int)DTO.Enums.DeliveryChannel.Mail,
            //                Recipient = customerEmail,
            //                ID = Guid.NewGuid()
            //            }
            //        },
            //    CompanyCode = "ARUBA",
            //    BrandCode = "Aruba",
            //    Username = UserContext.UserName,
            //    LanguageID = 1,
            //    NotificationTypeID = (int)DTO.Enums.NotificationType.SMS_Send_Expired_Alert,
            //    NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            //        {
            //            new DTO.PostNotificationEventParameter() { Name = "USERNAMEMOBYT", Value = profileName }
            //        }
            //};

            ////execute workflow async to send email notification
            //ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", postNotificationEvent);

            NotificationsHelper.SMS_Set_Clear_Expired_Credit(profileName, customerEmail);
        }


    }
}