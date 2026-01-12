using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Sms.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Serialization.Formatters;

namespace Aruba.Workflow.Sms
{
    public class OPSendExpirationAlert : OperationBase<SendExpirationAlertParameter, ProfileSchedulerResult, NullWorkflowOperationValidator<SendExpirationAlertParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSendExpirationAlert(SendExpirationAlertParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var result = new ProfileSchedulerResult();
                bool finalSuccess = true;
                string finalErrorMsg = null;

                SendExpirationAlertInterval[] localIntervals;

                if (Parameter.Intervals.Count() == 0)
                {
                    var periodMonth = int.Parse(ConfigurationManager.AppSettings["Sms.Trendoo.SendExpirationAlert.LastUsePeriodMonth"]);
                    var intervals = new List<SendExpirationAlertInterval>();
                    intervals.Add(new SendExpirationAlertInterval() { Days = null, Months = periodMonth });
                    localIntervals = intervals.ToArray();
                }
                else
                    localIntervals = Parameter.Intervals;


                foreach (var interval in localIntervals)
                {
                    var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                    var profiles = readModelInterface.GetTrendooProfilesForExpirationAlert(interval.Months, interval.Days);

                    foreach (var profile in profiles)
                    {
                        bool notificationSent = false;
                        bool notificationSmsSuccess = true;
                        string notificationSmsErrorMessage = "";

                        try
                        {
                            var uniqueContextCode = string.Format("SMS_SEND_EXP_ALERT_OID:{0}_M:{1}_D:{2}", profile.IDOrdine, interval.Months, interval.Days);
                            var notificationType = Business.DTO.Enums.NotificationType.SMS_Send_Expiration_Alert;
                            var lastUseddate = profile.LastUseDate ?? DateTime.Now;

                            if (!NotificationsHelper.IsNotificationJustSent(UserContext, (int)notificationType, uniqueContextCode) && (lastUseddate.AddMonths(11) <= DateTime.Now))
                            {
                                notificationSent = true;

                                NotificationsHelper.SMS_Send_Expiration_Alert(profile.ProfileName, (profile.LastUseDate ?? DateTime.Now).ToString("dd/MM/yyyy"), profile.Email);

                                var modelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                                modelInterface.UpdateSmsExpirationAlertAndLastUseDate(profile.IDSmsMobyt, true);
                            }
                        }
                        catch (Exception e)
                        {
                            notificationSmsErrorMessage = e.ToString();
                            notificationSmsSuccess = false;
                        }

                        if (!notificationSmsSuccess)
                        {
                            if (!string.IsNullOrEmpty(finalErrorMsg))
                                finalErrorMsg += ", " + Environment.NewLine;
                            finalErrorMsg += string.Format("Profile: {0} - {1}, Error: {2}", profile.IDSmsMobyt, profile.ProfileName, notificationSmsErrorMessage);
                        }

                        finalSuccess = finalSuccess && notificationSmsSuccess;

                        if (notificationSent || !notificationSmsSuccess)
                        {
                            result.ProcessedProfiles.Add(new ProfileSchedulerResult.ProfileInfo
                            {
                                ProfileName = profile.ProfileName,
                                SmsMobytId = profile.IDSmsMobyt,
                                Success = notificationSmsSuccess,
                                Error = notificationSmsErrorMessage
                            });
                        }
                    }
                }

                Result = result;

                if (!finalSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_EXPIRATIONALERT_SENDMAIL_FAILED, finalErrorMsg);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_EXPIRATIONALERT_SENDMAIL_FAILED, e);
            }
        }

        //public override void Run()
        //{
        //    try
        //    {
        //        var result = new ProfileSchedulerResult();
        //        bool finalSuccess = true;
        //        string finalErrorMsg = null;


        //        foreach (var interval in Parameter.Intervals)
        //        {
        //            var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
        //            var profiles = readModelInterface.GetTrendooProfilesForExpirationAlert(interval.Months, interval.Days);

        //            foreach (var profile in profiles)
        //            {
        //                bool notificationSent = false;
        //                bool notificationSmsSuccess = true;
        //                string notificationSmsErrorMessage = "";

        //                try
        //                {
        //                    var uniqueContextCode = string.Format("SMS_SEND_EXP_ALERT_OID:{0}_M:{1}_D:{2}", profile.IDOrdine, interval.Months, interval.Days);
        //                    var notificationType = Business.DTO.Enums.NotificationType.SMS_Send_Expiration_Alert;
        //                    var lastUseddate = profile.LastUseDate ?? DateTime.Now;

        //                    if (!NotificationsHelper.IsNotificationJustSent(UserContext, (int)notificationType, uniqueContextCode) && (lastUseddate.AddMonths(11) <= DateTime.Now))
        //                    {
        //                        notificationSent = true;

        //                        var postNotificationEvent = new PostNotificationEvent()
        //                        {
        //                            DeliveryData = new[]
        //                            {
        //                                new PostDeliveryData
        //                                {
        //                                    ChannelID = (int)Business.DTO.Enums.DeliveryChannel.Mail,
        //                                    Recipient = profile.Email,
        //                                    ID = Guid.NewGuid()
        //                                }
        //                            },
        //                            CompanyCode = "ARUBA",
        //                            BrandCode = "Aruba",
        //                            Username = profile.Email,
        //                            OrderID = profile.IDOrdine,
        //                            LanguageID = 1,
        //                            NotificationTypeID = (int)notificationType,
        //                            UniqueContextCode = uniqueContextCode,
        //                            NotificationEventParameters = new System.Collections.Generic.List<PostNotificationEventParameter>()
        //                            {
        //                                new PostNotificationEventParameter { Name = "USERNAMEMOBYT", Value = profile.ProfileName },
        //                                new PostNotificationEventParameter { Name = "DATAULTIMOUTILIZZO", Value = (profile.LastUseDate ?? DateTime.Now).ToString("dd/MM/yyyy")}
        //                            }
        //                        };

        //                        //execute workflow async to send email notification
        //                        ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", postNotificationEvent);

        //                        var modelInterface = new TECHNO_SERV_ModelInterface(UserContext);
        //                        modelInterface.UpdateSmsExpirationAlertAndLastUseDate(profile.IDSmsMobyt, true);
        //                    }

        //                }
        //                catch (Exception e)
        //                {
        //                    notificationSmsErrorMessage = e.ToString();
        //                    notificationSmsSuccess = false;
        //                }

        //                if (!notificationSmsSuccess)
        //                {
        //                    if (!string.IsNullOrEmpty(finalErrorMsg))
        //                        finalErrorMsg += ", " + Environment.NewLine;
        //                    finalErrorMsg += string.Format("Profile: {0} - {1}, Error: {2}", profile.IDSmsMobyt, profile.ProfileName, notificationSmsErrorMessage);
        //                }

        //                finalSuccess = finalSuccess && notificationSmsSuccess;

        //                if (notificationSent || !notificationSmsSuccess)
        //                {
        //                    result.ProcessedProfiles.Add(new ProfileSchedulerResult.ProfileInfo
        //                    {
        //                        ProfileName = profile.ProfileName,
        //                        SmsMobytId = profile.IDSmsMobyt,
        //                        Success = notificationSmsSuccess,
        //                        Error = notificationSmsErrorMessage
        //                    });
        //                }
        //            }
        //        }





        //        Result = result;

        //        if (!finalSuccess)
        //        {
        //            throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_EXPIRATIONALERT_SENDMAIL_FAILED, finalErrorMsg);
        //        }
        //    }
        //    catch (WorkflowOperationException)
        //    {
        //        throw;
        //    }
        //    catch (Exception e)
        //    {
        //        throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_EXPIRATIONALERT_SENDMAIL_FAILED, e);
        //    }

        //}

        public override void Reverse()
        {

        }
    }
}