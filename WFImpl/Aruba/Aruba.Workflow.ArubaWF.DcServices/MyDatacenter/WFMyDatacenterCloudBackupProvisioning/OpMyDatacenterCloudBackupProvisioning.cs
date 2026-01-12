using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Net.Mail;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.IO;
using Aruba.Interfaces.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterCloudBackupProvisioning : OperationBase<DTO.MyDatacenterCloudBackupProvisioningParameter, ReadModel.MyDatacenterCloudBackupProvisioningResult, NullWorkflowOperationValidator<DTO.MyDatacenterCloudBackupProvisioningParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterCloudBackupProvisioning(DTO.MyDatacenterCloudBackupProvisioningParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = new ReadModel.MyDatacenterCloudBackupProvisioningResult() { Details = new List<ReadModel.MyDatacenterCloudBackupProvisioningResultDetail>() };

                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

                var pendingMyDatacenterCloudBackupProvisionings = technoCloudReadModelInterface.GetPendingMyDatacenterCloudBackupProvisionings(Parameter.NumMaxRecordsToProvisioning, Parameter.NumMaxRetryProvisioning);
                var cloudBackupService = ServiceManager.GetWsBackupService();
                var regionId = ConfigurationManager.AppSettings["CloudWsBackup_RegionId"].ToInt();
                var regions = cloudBackupService.GetRegions().Value;
                ServiceReferences.CloudWsBackup.Region region = null;
                if (regions != null)
                {
                    region = regions.FirstOrDefault(r => r.RegionID == regionId && r.BackupType == ServiceReferences.CloudWsBackup.EnumsBackupType.COMMVault);
                    if (region == null)
                    {
                        //Log error
                        throw new Exception(string.Format("Region {0} not found", regionId));
                    }
                }

                List<Aruba.ServiceReferences.CloudWsBackup.BackupPricingType> backupPricingTypes = null;
                var backupPricingTypesResult = cloudBackupService.GetBackupPricingTypes(regionId, region.BackupType);

                //Get All backupPricingTypes
                if (backupPricingTypesResult != null && backupPricingTypesResult.Value != null && backupPricingTypesResult.Value.Any())
                {
                    backupPricingTypes = backupPricingTypesResult.Value.ToList();
                }
                else
                {
                    //Log error
                    throw new Exception(string.Format("BackupPricingTypes for region {0} and backupType {1} not found", regionId, region.BackupType.ToString()));
                }

                foreach (ReadModel.PendingMyDatacenterCloudBackupProvisioning pendingMyDatacenterCloudBackupProvisioning in pendingMyDatacenterCloudBackupProvisionings)
                {
                    try
                    {
                        int? actualCloudBackupAccountId;
                        int? actualCloudBackupArticleId;
                        string nomeCognomeOragioneSociale = "";
                        string customerLogin = "";

                        //Get User Info
                        var customerInfo = technoCustReadModelInterface.GetAnagraficaByLoginId(pendingMyDatacenterCloudBackupProvisioning.IDLogin);

                        //Data needed for emails:
                        if (customerInfo.FirstName != "") { nomeCognomeOragioneSociale = customerInfo.FirstName + " " + customerInfo.BusinessName; }
                        else { nomeCognomeOragioneSociale = customerInfo.BusinessName; }
                        customerLogin = technoCustReadModelInterface.GetLoginByLoginId(pendingMyDatacenterCloudBackupProvisioning.IDLogin)?.Login;

                        //GetActual info
                        var cloudBackupAccountDetails = technoServReadModelInterface.GetDedicatedServerCloudBackupDetails(pendingMyDatacenterCloudBackupProvisioning.ServiceId);

                        if (cloudBackupAccountDetails == null)
                        {
                            //Disabled Server?
                            actualCloudBackupAccountId = pendingMyDatacenterCloudBackupProvisioning.CloudBackupAccountId;
                            actualCloudBackupArticleId = pendingMyDatacenterCloudBackupProvisioning.CloudBackupArticleId;
                        }
                        else
                        {
                            actualCloudBackupAccountId = cloudBackupAccountDetails.AccountId;
                            actualCloudBackupArticleId = cloudBackupAccountDetails.ArticleID;
                        }

                        //Get Cloud ProductId
                        var cloudProductId = technoCloudReadModelInterface.GetCloudProductId(pendingMyDatacenterCloudBackupProvisioning.ArticleId);
                        if (cloudProductId.HasValue && cloudProductId.Value > 0)
                        {
                            var backupPricingTypeID = GetBackupPricingTypesForArticleId(backupPricingTypes, cloudProductId.Value);
                            if (!backupPricingTypeID.HasValue)
                            {
                                //Log error
                                throw new Exception(string.Format("BackupPricingTypeID for CloudProductId {0} Not found", cloudProductId.Value));
                            }

                            if (pendingMyDatacenterCloudBackupProvisioning.ProvisioningType == ReadModel.Enums.PendingMyDatacenterCloudBackupProvisioningType.Activation)
                            {
                                if (actualCloudBackupAccountId.HasValue && actualCloudBackupArticleId != pendingMyDatacenterCloudBackupProvisioning.ArticleId)
                                {
                                    int cloudBackupAccountId = actualCloudBackupAccountId.Value;

                                    if (!pendingMyDatacenterCloudBackupProvisioning.IsActive)
                                    {
                                        throw new Exception(string.Format("MyDatacenter CloudBackup {0} Not Active", pendingMyDatacenterCloudBackupProvisioning.ServiceId));
                                    }

                                    //Upgrade Backup Service
                                    var result = cloudBackupService.SetUpgradeBackupAccountPlan(cloudBackupAccountId, backupPricingTypeID.Value, ServiceReferences.CloudWsBackup.EnumsOverLimitBehavior.Disable);

                                    if (result.Success)
                                    {
                                        var modifiedService = cloudBackupService.GetBackupAccount(cloudBackupAccountId);

                                        string url = null;
                                        string username = null;

                                        if (modifiedService.Success)
                                        {
                                            username = modifiedService.Value.WebCCUserName;
                                            url = modifiedService.Value.WebCCUrl;
                                        }

                                        //Set the new cloudBackup in table
                                        //var activationDate = DateTime.Now;
                                        //var expiringDate = activationDate.AddMonths(pendingMyDatacenterCloudBackupProvisioning.DurationMonths);

                                        //TBD: on renew I always activate service???
                                        bool? activateService = true;
                                        technoServModelInterface.SetMyDatacenterCloudBackup(pendingMyDatacenterCloudBackupProvisioning.ServiceId, cloudBackupAccountDetails.ActivationDate.Value, 
                                                    cloudBackupAccountDetails.ExpiringDate.Value, pendingMyDatacenterCloudBackupProvisioning.ArticleId, actualCloudBackupAccountId.Value, username, url, activateService);

                                        //Set the provisioning record as Processed
                                        technoServModelInterface.SetPendingMyDatacenterCloudBackupProvisionings(pendingMyDatacenterCloudBackupProvisioning.PendingMyDatacenterCloudBackupProvisioningId, true, DateTime.Now, null);

                                        //TODO: rimuovere vecchia Mail?
                                        //SendMailUpgradeBackup(customerInfo.Email, pendingMyDatacenterCloudBackupProvisioning.OrderId, pendingMyDatacenterCloudBackupProvisioning.ServiceName);


                                        var upgradeEmailParameters = new DTO.MyDatacenterSendOrderUpgradeNotificationParameters()
                                        {
                                            OrderID = pendingMyDatacenterCloudBackupProvisioning.OrderId
                                        };
                                        
                                        ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSendOrderUpgradeNotification", upgradeEmailParameters);

                                        var reactivedBackup = false;
                                        if (modifiedService.Value.BackupAccountStatus == ServiceReferences.CloudWsBackup.BackupAccountStatus.Suspended)
                                        {
                                            if (modifiedService.Value.TotalStorage > modifiedService.Value.UsedStorage)
                                            {
                                                cloudBackupService.SetBackupAccountStatusAsActive(cloudBackupAccountId);
                                                reactivedBackup = true;
                                            }
                                        }

                                        Result.Details.Add(new ReadModel.MyDatacenterCloudBackupProvisioningResultDetail()
                                        {
                                            ServiceId = pendingMyDatacenterCloudBackupProvisioning.ServiceId,
                                            ProcessAction = "UPGRADE" + (reactivedBackup ? " - SET ACTIVE AFTER OVERQUOTE" : ""),
                                            Success = true
                                        });

                                    }
                                    else
                                    {
                                        //Log error
                                        throw new Exception(string.Format("SetUpgradeBackupAccountPlan Fails and Return Code:{0} - Message:{1} - Error:{2}", result.ResultCode, result.ResultMessage, result.ExceptionInfo != null ? result.ExceptionInfo._fullString : ""));
                                    }
                                }
                                else if (!actualCloudBackupAccountId.HasValue)
                                {

                                    var password = GetRandomPassword();

                                    //New Activation Backup Service
                                    var result = cloudBackupService.SetCreateBackupAccountExt(new ServiceReferences.CloudWsBackup.BackupAccountToCreate()
                                    {
                                        AutoRenewal = true,
                                        BackupPricingTypeID = backupPricingTypeID.Value,
                                        OverLimitBehavior = ServiceReferences.CloudWsBackup.EnumsOverLimitBehavior.Disable,
                                        RegionID = regionId,
                                        UserName = pendingMyDatacenterCloudBackupProvisioning.ServiceName,
                                        Password = password,
                                        PrimaryContactEmail = customerInfo.Email
                                    });

                                    if (result.Success && result.Value != null && result.Value.BackupAccountID > 0)
                                    {
                                        int cloudBackupAccountId = result.Value.BackupAccountID;

                                        var createdService = cloudBackupService.GetBackupAccount(cloudBackupAccountId);

                                        string url = null;
                                        string username = null;

                                        if (createdService.Success)
                                        {
                                            username = createdService.Value.WebCCUserName;
                                            url = createdService.Value.WebCCUrl;
                                        }

                                        //Set the new cloudBackup in table
                                        
                                        var activationDate = DateTime.Now;
                                        var expiringDate = activationDate.AddMonths(pendingMyDatacenterCloudBackupProvisioning.DurationMonths);

                                        //now is taking the value from provisioning table, but we also need to evaluate if the order is made by auto-provisionable objects (cloudBackup/VDS)
                                        bool? activateService = pendingMyDatacenterCloudBackupProvisioning.ActivateImmediatly;
                                        technoServModelInterface.SetMyDatacenterCloudBackup(pendingMyDatacenterCloudBackupProvisioning.ServiceId, activationDate, expiringDate, pendingMyDatacenterCloudBackupProvisioning.ArticleId, cloudBackupAccountId, username, url, activateService);

                                        //Set the provisioning record as Processed
                                        technoServModelInterface.SetPendingMyDatacenterCloudBackupProvisionings(pendingMyDatacenterCloudBackupProvisioning.PendingMyDatacenterCloudBackupProvisioningId, true, DateTime.Now, null);

                                        Result.Details.Add(new ReadModel.MyDatacenterCloudBackupProvisioningResultDetail()
                                        {
                                            ServiceId = pendingMyDatacenterCloudBackupProvisioning.ServiceId,
                                            ProcessAction = "CREATED NEW",
                                            Success = true
                                        });

                                        //Send mail only if isn't a first purchase                                            
                                        if (!IsFirstOrderMyDatacenter(pendingMyDatacenterCloudBackupProvisioning.ServiceName, pendingMyDatacenterCloudBackupProvisioning.OrderId))
                                        {
                                            var prodInfo = commReadModelInterface.GetProductByTechnorailArticleId(pendingMyDatacenterCloudBackupProvisioning.ArticleId);

                                            SendMailActivationBackup(customerInfo.Email, pendingMyDatacenterCloudBackupProvisioning.OrderId, username, url,
                                                pendingMyDatacenterCloudBackupProvisioning.ServiceName, prodInfo.ProductName);
                                        }

                                        //Send Mail with password
                                        SendMailActivationBackupPassword(customerInfo.Email, nomeCognomeOragioneSociale, customerLogin, username, password, customerInfo.CommLanguage, pendingMyDatacenterCloudBackupProvisioning.OrderId);

                                    }
                                    else
                                    {
                                        //throw error
                                        throw new Exception(string.Format("SetCreateBackupAccount Fails and Return Code:{0} - Message:{1} - Error:{2}", result.ResultCode, result.ResultMessage, result.ExceptionInfo != null ? result.ExceptionInfo._fullString : ""));
                                    }

                                }
                                else
                                {
                                    //Probably Duplicate item
                                    //Set the provisioning record as Processed
                                    technoServModelInterface.SetPendingMyDatacenterCloudBackupProvisionings(pendingMyDatacenterCloudBackupProvisioning.PendingMyDatacenterCloudBackupProvisioningId, true, DateTime.Now, null);
                                    Result.Details.Add(new ReadModel.MyDatacenterCloudBackupProvisioningResultDetail()
                                    {
                                        ServiceId = pendingMyDatacenterCloudBackupProvisioning.ServiceId,
                                        ProcessAction = "IGNORED",
                                        Success = true
                                    });
                                }
                            }
                            else if (pendingMyDatacenterCloudBackupProvisioning.ProvisioningType == ReadModel.Enums.PendingMyDatacenterCloudBackupProvisioningType.Delete)
                            {
                                if (actualCloudBackupAccountId.HasValue && pendingMyDatacenterCloudBackupProvisioning.ArticleId == pendingMyDatacenterCloudBackupProvisioning.CloudBackupArticleId)
                                {
                                    //if not present also a record of activation Is a Delete - else ignore record
                                    if (!pendingMyDatacenterCloudBackupProvisionings.Any(b => b.ServiceId == pendingMyDatacenterCloudBackupProvisioning.ServiceId && b.ProvisioningType == ReadModel.Enums.PendingMyDatacenterCloudBackupProvisioningType.Activation))
                                    {
                                        //Delete
                                        var result = cloudBackupService.SetBackupAccountStatusAsDeleted(actualCloudBackupAccountId.Value);

                                        if (result.Success)
                                        {
                                            //Set the new cloudBackup in table
                                            technoServModelInterface.DeleteMyDatacenterCloudBackup(pendingMyDatacenterCloudBackupProvisioning.ServiceId, pendingMyDatacenterCloudBackupProvisioning.ArticleId);

                                            //Set the provisioning record as Processed
                                            technoServModelInterface.SetPendingMyDatacenterCloudBackupProvisionings(pendingMyDatacenterCloudBackupProvisioning.PendingMyDatacenterCloudBackupProvisioningId, true, DateTime.Now, null);

                                            Result.Details.Add(new ReadModel.MyDatacenterCloudBackupProvisioningResultDetail()
                                            {
                                                ServiceId = pendingMyDatacenterCloudBackupProvisioning.ServiceId,
                                                ProcessAction = "DELETED",
                                                Success = true
                                            });
                                        }
                                        else
                                        {
                                            //throw error
                                            throw new Exception(string.Format("SetBackupAccountStatusAsDeleted Fails and Return Code:{0} - Message:{1} - Error:{2}", result.ResultCode, result.ResultMessage, result.ExceptionInfo != null ? result.ExceptionInfo._fullString : ""));
                                        }
                                    }
                                    else
                                    {
                                        //Set the provisioning record as Processed / Ignored
                                        technoServModelInterface.SetPendingMyDatacenterCloudBackupProvisionings(pendingMyDatacenterCloudBackupProvisioning.PendingMyDatacenterCloudBackupProvisioningId, true, DateTime.Now, null);
                                        Result.Details.Add(new ReadModel.MyDatacenterCloudBackupProvisioningResultDetail()
                                        {
                                            ServiceId = pendingMyDatacenterCloudBackupProvisioning.ServiceId,
                                            ProcessAction = "IGNORED",
                                            Success = true
                                        });
                                    }
                                }
                                else
                                {
                                    //Set the provisioning record as Processed / Ignored
                                    technoServModelInterface.SetPendingMyDatacenterCloudBackupProvisionings(pendingMyDatacenterCloudBackupProvisioning.PendingMyDatacenterCloudBackupProvisioningId, true, DateTime.Now, null);
                                    Result.Details.Add(new ReadModel.MyDatacenterCloudBackupProvisioningResultDetail()
                                    {
                                        ServiceId = pendingMyDatacenterCloudBackupProvisioning.ServiceId,
                                        ProcessAction = "IGNORED",
                                        Success = true
                                    });
                                }
                            }

                        }
                        else
                        {
                            //throw error
                            throw new Exception(string.Format("CloudProduct for ArticleId {0} Not found", pendingMyDatacenterCloudBackupProvisioning.ArticleId));
                        }

                    }
                    catch (Exception ex)
                    {
                        //Log error in table
                        technoServModelInterface.SetPendingMyDatacenterCloudBackupProvisionings(pendingMyDatacenterCloudBackupProvisioning.PendingMyDatacenterCloudBackupProvisioningId, false, DateTime.Now, ex.ToString());

                        Result.Details.Add(new ReadModel.MyDatacenterCloudBackupProvisioningResultDetail()
                        {
                            ServiceId = pendingMyDatacenterCloudBackupProvisioning.ServiceId,
                            Success = false,
                            Error = ex.Message
                        });
                    }
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_CLOUDBACKUP_PROVISIONING, e);
            }
        }

        public override void Reverse()
        {

        }

        private bool IsFirstOrderMyDatacenter(string serverName, int orderId)
        {
            return serverName.Contains(orderId.ToString());
        }


        private void SendMailActivationBackup(string customerEmail, int orderId, string username, string url, string servername, string plan)
        {
            var recipients = new List<NTF.Recipient>
            {
                new NTF.Recipient(customerEmail, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>
            {
                new NTF.Parameter("ORDERID", orderId),
                new NTF.Parameter("USERNAME", username),
                new NTF.Parameter("SERVERNAME", servername),
                new NTF.Parameter("PLAN", plan),
                new NTF.Parameter("URL", url)
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.DCSERVICE,
                notificationType: NTF.NotificationTypes.CloudBackupActivated,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: "it"
            );
        }

        private void SendMailActivationBackupPassword(string customerEmail, string customerName, string login, string username, string password, string commLanguage, int orderId)
        {
            var recipients = new List<NTF.Recipient>
            {
                new NTF.Recipient(customerEmail, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>
            {
                new NTF.Parameter("P:LOGIN", login),
                new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", customerName),
                new NTF.Parameter("PASSWORD", password),
                new NTF.Parameter("USERNAME", username),
                new NTF.Parameter("ORDERID", orderId)
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.DCSERVICE,
                notificationType: NTF.NotificationTypes.CloudBackupActivatedPassword,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: commLanguage
            );
        }

        private void SendMailUpgradeBackup(string customerEmail, int orderId, string username)
        {
            var recipients = new List<NTF.Recipient>
            {
                new NTF.Recipient(customerEmail, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>
            {
                new NTF.Parameter("ORDERID", orderId)
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.DCSERVICE,
                notificationType: NTF.NotificationTypes.CloudBackupUpgrade,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: "it"
            );
        }

        private int? GetBackupPricingTypesForArticleId(List<Aruba.ServiceReferences.CloudWsBackup.BackupPricingType> backupPricingTypes, int cloudProductId)
        {
            var backupPricingType = backupPricingTypes.FirstOrDefault(b => b.ProductID == cloudProductId && b.Available == true);
            if (backupPricingType != null)
            {
                return backupPricingType.BackupPricingTypeID;
            }

            return null;
        }

        private string GetRandomPassword()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(RandomString(4, true));
            builder.Append(RandomNumber(1000, 9999));
            builder.Append(RandomString(2, false));
            builder.Append("*");
            return builder.ToString();
        }

        private string RandomString(int size, bool lowerCase)
        {
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            char ch;
            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }
            if (lowerCase)
                return builder.ToString().ToLower();
            return builder.ToString();
        }

        private int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }
    }
}
