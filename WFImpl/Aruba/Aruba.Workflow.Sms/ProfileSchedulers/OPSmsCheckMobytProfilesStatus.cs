using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPSmsCheckMobytProfilesStatus : OperationBase<DTO.SmsCheckMobytProfilesStatus, ReadModel.ProfileSchedulerResult, NullWorkflowOperationValidator<DTO.SmsCheckMobytProfilesStatus>>
    {
        public OPSmsCheckMobytProfilesStatus(DTO.SmsCheckMobytProfilesStatus parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public override void Reverse()
        {
        }

        public override void Run()
        {
            Result = new ReadModel.ProfileSchedulerResult();


            try
            {
                var technoServReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                var msDelay = int.Parse(ConfigurationManager.AppSettings["Sms.Mobyt.CheckMobytProfilesStatus.ApiCallDelay"]);
                var maxProfilesToProcess = int.Parse(ConfigurationManager.AppSettings["Sms.Mobyt.CheckMobytProfilesStatus.MaxProfilesToProcess"]);
                var profileBatchSize = int.Parse(ConfigurationManager.AppSettings["Sms.Mobyt.CheckMobytProfilesStatus.ProfileProcessingBatchSize"]);
                profileBatchSize = maxProfilesToProcess == 0 ? profileBatchSize : Math.Min(maxProfilesToProcess, profileBatchSize);

                var mobytProfiles = technoServReadModel.GetMobytProfilesForStatusCheck();
                int processedProfileCount = 0;

                while (maxProfilesToProcess == 0 || processedProfileCount < maxProfilesToProcess)
                {
                    var profileBatch = mobytProfiles.Skip(processedProfileCount).Take(profileBatchSize).ToArray();
                    if (profileBatch.Length == 0)
                        break;

                    var checkProfileStatusList = profileBatch.Select(profile => CheckProfileStatus(profile.ProfileName, profile.IDSmsMobyt, profile.IdentificativoMobyt, msDelay)).ToList();
                    Result.ProcessedProfiles.AddRange(checkProfileStatusList);
                    processedProfileCount = processedProfileCount + profileBatch.Length;

                }

                var deactivatedProfiles = Result.ProcessedProfiles
                    .Where(p => (p as ReadModel.ProfileSchedulerResult.ProfileStatusInfo).DeactivationPerformed)
                    .ToList();

                SendNotifications(deactivatedProfiles);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_CHECK_MOBYT_PROFILES_STATUS_FAILURE)
                {
                    SystemException = e
                };
            }
        }

        ReadModel.ProfileSchedulerResult.ProfileStatusInfo CheckProfileStatus(string profileName, int idSmsMobyt, string identificativoMobyt, int delay)
        {
            var result = new ReadModel.ProfileSchedulerResult.ProfileStatusInfo
            {
                ProfileName = profileName,
                SmsMobytId = idSmsMobyt,
                Success = true,
                Error = null,
                Enabled = false,
                DeactivationPerformed = false
            };

            try
            {
                var servReadModel = new SERV_ReadModelInterface(UserContext);
                var technoServModel = new TECHNO_SERV_ModelInterface(UserContext);

                System.Threading.Thread.Sleep(delay);

                var status = servReadModel.CheckMobytUserStatus(identificativoMobyt);
                if (status.Success)
                {
                    result.Enabled = status.Enabled;
                    if (!result.Enabled)
                    {
                        try
                        {
                            var deactivazionPerformed = technoServModel.SetDataDisattivazione(idSmsMobyt, DateTime.UtcNow);
                            result.DeactivationPerformed = deactivazionPerformed;
                        } catch (Exception e)
                        {
                            result.DeactivationPerformed = false;
                            result.Error = string.Format("Error encountered while deactivating profile {0}: {1}", profileName, e.ToString());
                        }
                    }
                    else
                    {
                        technoServModel.UpdateSmsCreditoResiduo(idSmsMobyt, status.Credit);
                    }
                }
                else
                {
                    result.Enabled = status.Enabled;
                    result.Success = false;
                    result.Error = status.ErrorMessage;
                }
                
            }
            catch (Exception e)
            {
                result.Success = false;
                result.Error = e.ToString();
            }

            return result;
        }

        void SendNotifications(List<ReadModel.ProfileSchedulerResult.ProfileInfo> deactivatedProfiles)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Parameter.EmailsToNotify) || !deactivatedProfiles.Any())
                    return;

                var postNotificationEvent = new DTO.PostNotificationEvent
                {
                    CompanyCode = "ARUBA",
                    BrandCode = "Aruba",
                    Username = UserContext.UserName,
                    NotificationTypeID = (int)NotificationType.SMS_CheckMobytProfilesStatus,
                    LanguageID = 1,
                    NotificationEventParameters = new List<DTO.PostNotificationEventParameter>
                    {
                        new DTO.PostNotificationEventParameter {
                            Name = "PROFILELIST",
                            Value = string.Join("<br/>", deactivatedProfiles.Select(p => p.ProfileName))
                        }
                    },
                    DeliveryData = Parameter.EmailsToNotify.Split(';').Select(email => new DTO.PostDeliveryData
                    {
                        ID = Guid.NewGuid(),
                        Recipient = email,
                        ChannelID = (int)DTO.Enums.DeliveryChannel.Mail
                    }).ToArray()
                };

                ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", postNotificationEvent);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_CHECK_MOBYT_PROFILES_STATUS_FAILURE, e);
            }
        }
    }
}