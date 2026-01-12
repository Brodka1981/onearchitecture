using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Data;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPDcServiceCloudBackupCheckAvailableSpace : OperationBase<DTO.DcServiceCloudBackupCheckAvailableSpaceParameter, ReadModel.DcServiceCloudBackupCheckAvailableSpaceResult, NullWorkflowOperationValidator<DTO.DcServiceCloudBackupCheckAvailableSpaceParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPDcServiceCloudBackupCheckAvailableSpace(DTO.DcServiceCloudBackupCheckAvailableSpaceParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {                
                var percetualThresholdUsedStorageToSendAlertMail = ConfigurationManager.AppSettings["CloudWsBackup_PercetualThresholdUsedStorageToSendAlertMail"].ToDouble();
                var percetualThresholdUsedStorageToSendAlertMail2 = ConfigurationManager.AppSettings["CloudWsBackup_PercetualThresholdUsedStorageToSendAlertMail2"].ToDouble();

                Result = new ReadModel.DcServiceCloudBackupCheckAvailableSpaceResult() { PercetualThreshold = percetualThresholdUsedStorageToSendAlertMail, Details = new List<ReadModel.DcServiceCloudBackupCheckAvailableSpaceDetail>() };

                var cloudBackupService = ServiceManager.GetWsBackupService();                

                var cloudBackupAccountsOverQuoteDangerThreshold = cloudBackupService.SearchBackupAccounts(new ServiceReferences.CloudWsBackup.SearchBackupAccountsRequest()
                {
                    PercentageUsageGt = percetualThresholdUsedStorageToSendAlertMail2
                });

                var resultDangerThresholdAny = cloudBackupAccountsOverQuoteDangerThreshold.Success && cloudBackupAccountsOverQuoteDangerThreshold.Value != null && cloudBackupAccountsOverQuoteDangerThreshold.Value.Items != null && cloudBackupAccountsOverQuoteDangerThreshold.Value.Items.Any();
                if (resultDangerThresholdAny)
                {
                    ProcessBackupsOverQuote(cloudBackupAccountsOverQuoteDangerThreshold); 
                }

                var cloudBackupAccountsOverQuoteAlertThreshold = cloudBackupService.SearchBackupAccounts(new ServiceReferences.CloudWsBackup.SearchBackupAccountsRequest()
                {
                    PercentageUsageGt = percetualThresholdUsedStorageToSendAlertMail
                });

                if (cloudBackupAccountsOverQuoteAlertThreshold.Success && cloudBackupAccountsOverQuoteAlertThreshold.Value != null && cloudBackupAccountsOverQuoteAlertThreshold.Value.Items != null && cloudBackupAccountsOverQuoteAlertThreshold.Value.Items.Any())
                {
                    if (resultDangerThresholdAny)
                    {
                        cloudBackupAccountsOverQuoteAlertThreshold.Value.Items = cloudBackupAccountsOverQuoteAlertThreshold.Value.Items.Where(x => cloudBackupAccountsOverQuoteDangerThreshold.Value.Items.All(y => y.BackupAccountID != x.BackupAccountID)).ToArray();
                    }

                    ProcessBackupsOverQuote(cloudBackupAccountsOverQuoteAlertThreshold);
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_CLOUDBACKUP_CHECKAVAILABLESPACE, e);
            }
        }

        private void ProcessBackupsOverQuote(ServiceReferences.CloudWsBackup.WsResultOfPagedListOfBackupAccount cloudBackupAccountsOverQuote)
                {
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                    Result.ServicesFound = cloudBackupAccountsOverQuote.Value.Items.Count();

                    foreach (var cloudBackupAccountOverQuote in cloudBackupAccountsOverQuote.Value.Items)
                    {
                        var resultCurrent = new ReadModel.DcServiceCloudBackupCheckAvailableSpaceDetail();

                        try
                        {
                            resultCurrent.BackupAccountId = cloudBackupAccountOverQuote.BackupAccountID;
                            resultCurrent.CurrentQuote = cloudBackupAccountOverQuote.UsagePercentage;
                            
                            var dcService = technoCloudReadModelInterface.GetDcServiceByCloudBackupsAccountId(cloudBackupAccountOverQuote.BackupAccountID);

                            if (dcService != null)
                            {
                                resultCurrent.ServiceId = dcService.DcServiceId;

                                if (cloudBackupAccountOverQuote.UsagePercentage >= 98)
                                {
                                    SendMailBackupOverQuoteFull(dcService.CustomerEmail, dcService.DcServiceName);
                                    resultCurrent.NotificationTypeSent = "CloudBackupAvailableSpaceOverQuoteFull";
                                }
                                else
                                {
                                    int usagePercentageInt = Convert.ToInt16(cloudBackupAccountOverQuote.UsagePercentage);
                            SendMailBackupOverQuote(dcService.CustomerEmail, usagePercentageInt, dcService.DcServiceName,
                                cloudBackupAccountOverQuote.UsedStorage / 1024, cloudBackupAccountOverQuote.TotalStorage / 1024);
                                    resultCurrent.NotificationTypeSent = "CloudBackupAvailableSpaceOverQuote";
                                }
                            }
                            else
                            {
                                throw new Exception(string.Format("DcService for backupAccountId {0} not found", cloudBackupAccountOverQuote.BackupAccountID));
                            }
                            
                }
                catch (Exception ex)
                        {
                            resultCurrent.Errors = ex.Message;
                        }
                        finally
                        {
                            Result.Details.Add(resultCurrent);
                        }                        
                    }
                }                

        private void SendMailBackupOverQuote(string customerEmail, int useQuota, string username, int usedSpaceGb, int purchasedSpaceGb)
        {
            var recipients = new List<NTF.Recipient>
            {
                new NTF.Recipient(customerEmail, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>
            {
                new NTF.Parameter("USEQUOTA", useQuota),
                new NTF.Parameter("USERNAME", username),
                new NTF.Parameter("USEDSPACE", usedSpaceGb),
                new NTF.Parameter("PURCHASEDSPACE", purchasedSpaceGb)
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.DCSERVICE,
                notificationType: NTF.NotificationTypes.CloudBackupAvailableSpaceOverQuote,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: "it"
            );
        }

        private void SendMailBackupOverQuoteFull(string customerEmail, string username)
        {
            var recipients = new List<NTF.Recipient>
            {
                new NTF.Recipient(customerEmail, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>
            {                
                new NTF.Parameter("USERNAME", username)
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.DCSERVICE,
                notificationType: NTF.NotificationTypes.CloudBackupAvailableSpaceOverQuoteFull,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: "it"
            );
        }

        public override void Reverse()
        {

        }

        
    }
}
