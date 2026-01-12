using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Sms.Helpers;
using RS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPSmsCheckAdminTrendoo : OperationBase<bool, ReadModel.CheckAdminSmsResult, NullWorkflowOperationValidator<bool>>
    {
        private readonly string _trendooHostRest = ConfigurationManager.AppSettings["Trendoo_Host"];
        private readonly string _trendooAdminUserName = ConfigurationManager.AppSettings["Trendoo_Username"];
        private readonly string _trendooAdminPassword = ConfigurationManager.AppSettings["Trendoo_Password"];
        private readonly string _scheduleName = ConfigurationManager.AppSettings["Sms.Trendoo.CheckAdminSms.SchedulerName"];
        private readonly string _notificationEmails = ConfigurationManager.AppSettings["Sms.Trendoo.CheckAdminSms.NotificationEmails"];
        private readonly string _errorEmails = ConfigurationManager.AppSettings["Sms.Trendoo.CheckAdminSms.ErrorEmails"];
        private readonly int _historyPeriodInDays = Convert.ToInt32(ConfigurationManager.AppSettings["Sms.Trendoo.CheckAdminSms.HistoryPeriodInDays"]);

        private enum ErrorCodes {
            Success = 0,
            ExistsSms = 1,
            CheckError = 2,
            EmailError = 3
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSmsCheckAdminTrendoo(bool parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            Result = new ReadModel.CheckAdminSmsResult();
            try
            {
                Result = CheckAdminSms();
                bool notificationSent = false;
                bool notificationSmsSuccess = true;
                string notificationSmsErrorMessage = "";
                if (Result.ErrorCode != (int)ErrorCodes.Success) // change to == (int)ErrorCodes.ExistsSms if emails required only for found sms
                {
                    try
                    {
                        var uniqueContextCode = $"{_scheduleName} {string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now)}";
                        var notificationType = Result.ErrorCode == (int)ErrorCodes.ExistsSms ? (int)NotificationType.SMS_Trendoo_Send_Admin_Sms_Alert : (int)NotificationType.SMS_Trendoo_Check_Admin_Sms_Error;
                        if (!NotificationsHelper.IsNotificationJustSent(UserContext, notificationType, uniqueContextCode))
                        {
                            notificationSent = true;
                            // split recipients
                            var recipients = (Result.ErrorCode == (int)ErrorCodes.ExistsSms ? _notificationEmails : _errorEmails).Split(';');
                            var deliveryData = new List<PostDeliveryData>();
                            foreach (var recipient in recipients)
                            {
                                if (recipient.Trim() != "")
                                {
                                    deliveryData.Add(new PostDeliveryData
                                    {
                                        ChannelID = (int)DeliveryChannel.Mail,
                                        Recipient = recipient.Trim(),
                                        Sender = "monitoraggioeventisms@staff.aruba.it",
                                        ID = Guid.NewGuid()
                                    });
                                }
                            }
                            // create notification event
                            var postNotificationEvent = new PostNotificationEvent()
                            {
                                DeliveryData = deliveryData.ToArray(),
                                CompanyCode = "ARUBA",
                                BrandCode = "Aruba",
                                Username = _trendooAdminUserName,
                                LanguageID = 1,
                                NotificationTypeID = notificationType,
                                UniqueContextCode = uniqueContextCode,
                                NotificationEventParameters = new List<PostNotificationEventParameter>()
                                {
                                    new PostNotificationEventParameter { Name = "ErrorMsg", Value = Result.ErrorMsg }
                                }
                            };
                            //execute workflow async to send email notification
                            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", postNotificationEvent);
                        }
                    }
                    catch (Exception e)
                    {
                        notificationSmsErrorMessage = e.ToString();
                        notificationSmsSuccess = false;
                    }

                    if (notificationSent && !notificationSmsSuccess)
                    {
                        Result.ErrorCode = (int)ErrorCodes.EmailError;
                        Result.ErrorMsg = notificationSmsErrorMessage;
                    }
                    if (!notificationSmsSuccess)
                    {
                        var finalErrorMsg = (!notificationSmsSuccess) ? $"Profile: {_scheduleName}, Error: {notificationSmsErrorMessage}" : "";
                        throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_EXPIRATIONALERT_SENDMAIL_FAILED, finalErrorMsg);
                    }
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_CHECK_ADMIN_SMS_PROCESS_FAILURE, e);
            }
            // generates process error after sending notification
            if (Result.ErrorCode == (int)ErrorCodes.CheckError)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_CHECK_ADMIN_SMS_PROCESS_FAILURE, Result.ErrorMsg);
            }
        }

        public override void Reverse()
        {
        }

        private ReadModel.CheckAdminSmsResult CheckAdminSms()
        {
            var result = new ReadModel.CheckAdminSmsResult { ErrorCode = 0 };
            try
            {
                var fromDate = DateTime.Now.AddDays(-_historyPeriodInDays);
                //var trendooService = ServiceManager.GetTrendooServiceUserClient(_trendooHost, _trendooUser, _trendooPwd);
                var trendooService = ServiceManager.GetTrendooRestClient(_trendooHostRest, _trendooAdminUserName, _trendooAdminPassword);

                List<SentSMS> historyEntries = trendooService.GetSMSHistory(fromDate, DateTime.Now);

                if (historyEntries.Count > 0)
                {
                    historyEntries.OrderByDescending(t => t.CreateTime);
                    result.ErrorCode = (int)ErrorCodes.ExistsSms;
                    result.ErrorMsg = string.Format("{0:dd-MM-yyyy HH:mm:ss}", historyEntries.FirstOrDefault().CreateTime);
                }
            }
            catch (Exception ex)
            {
                result.ErrorCode = (int)ErrorCodes.CheckError;
                result.ErrorMsg = ex.ToString();
            }
            return result;
        }
    }
}
