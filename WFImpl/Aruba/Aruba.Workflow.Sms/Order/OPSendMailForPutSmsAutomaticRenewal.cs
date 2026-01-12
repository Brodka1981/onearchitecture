using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPSendMailForPutSmsAutomaticRenewal : OperationBase<DTO.SendMailForPutSmsAutomaticRenewalRequest, ReadModel.SendMailForPutSmsAutomaticRenewalResponse, NullWorkflowOperationValidator<DTO.SendMailForPutSmsAutomaticRenewalRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForPutSmsAutomaticRenewal(DTO.SendMailForPutSmsAutomaticRenewalRequest parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new ReadModel.SendMailForPutSmsAutomaticRenewalResponse();

            //string trendooHostUrl = ConfigurationManager.AppSettings["Trendoo_Host"];

            var trendooHost = ConfigurationManager.AppSettings["Trendoo_Host"];
            var trendooAdminUserName = ConfigurationManager.AppSettings["Trendoo_Username"];
            var trendooAdminPassword = ConfigurationManager.AppSettings["Trendoo_Password"];

            int notificationDelaySec = ConfigurationManager.AppSettings["SmsAutomaticRenewalUpdateNotificationDelaySec"].ToInt(5);

            var custReadModel = new CUST_ReadModelInterface(UserContext);
            var technoReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {
                //ReadModel.CustomerSmsProfileDetails smsProfile = technoReadModel.GetCustomerSmsProfileDetails(hostTrendooRest, Parameter.UserLogin, Parameter.ServiceId, Parameter.AddressIp);

                ReadModel.CustomerSmsProfileDetails smsProfile = technoReadModel.GetCustomerSmsProfileDetails(trendooHost, trendooAdminUserName, trendooAdminPassword, Parameter.UserLogin, Parameter.ServiceId, Parameter.AddressIp);

                ReadModel.CustomerInfo customer = custReadModel.GetCustomer(Parameter.UserLogin, null);
                string recipient = customer.ContactData.Email;

                if (Parameter.SendActivationNotification && Parameter.SendDeactivationNotification)
                {
                    SendDectivationNotification(recipient, smsProfile);
                    Thread.Sleep(notificationDelaySec * 1000); // greater chance that mails will be delivered in order (but in the end everything depends on the mail server...)
                    SendActivationNotification(recipient, smsProfile);
                }
                else if (Parameter.SendActivationNotification)
                {
                    SendActivationNotification(recipient, smsProfile);
                }
                else if (Parameter.SendDeactivationNotification)
                {
                    SendDectivationNotification(recipient, smsProfile);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_PUT_SMS_AUTOMATIC_RENEWAL_SENDMAIL_FAILED)
                {
                    SystemException = ex
                };
            }
        }

        private void SendActivationNotification(string recipient, ReadModel.CustomerSmsProfileDetails smsProfile)
        {
            DTO.PostNotificationEventParameter[] eventParameters = new[]
            {
                new DTO.PostNotificationEventParameter { Name = "USERNAMESMS",      Value = smsProfile.SmsProfileName },
                new DTO.PostNotificationEventParameter { Name = "METODOPAGAMENTO",  Value = smsProfile.PaymentDevice?.DeviceType.ToString() },
                new DTO.PostNotificationEventParameter { Name = "CREDITCARDNUMBER", Value = smsProfile.PaymentDevice?.Name },
                new DTO.PostNotificationEventParameter { Name = "PAYPALACCOUNT",    Value = smsProfile.PaymentDevice?.Name }
            };

            SendNotificationEvent(DTO.Enums.NotificationType.SMS_Activated_Autorecharge, recipient, eventParameters);
        }

        private void SendDectivationNotification(string recipient, ReadModel.CustomerSmsProfileDetails smsProfile)
        {
            DTO.PostNotificationEventParameter[] eventParameters = new[]
            {
                new DTO.PostNotificationEventParameter { Name = "USERNAMESMS", Value = smsProfile.SmsProfileName }
            };

            SendNotificationEvent(DTO.Enums.NotificationType.SMS_Deactivated_Autorecharge, recipient, eventParameters);
        }

        private void SendNotificationEvent(DTO.Enums.NotificationType type, string recipient, IEnumerable<DTO.PostNotificationEventParameter> parameters)
        {
            var notificationEvent = new DTO.PostNotificationEvent
            {
                DeliveryData = new[]
                {
                    new DTO.PostDeliveryData
                    {
                        ChannelID = (int)DTO.Enums.DeliveryChannel.Mail,
                        ID = Guid.NewGuid(),
                        Recipient = recipient
                    }
                },
                CompanyCode = "ARUBA",
                BrandCode = "Aruba",
                Username = ParentWorkflow.UserContext.UserName,
                LanguageID = 1,
                NotificationTypeID = (int)type,
                NotificationEventParameters = parameters
            };

            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
        }

        public override void Reverse()
        {
        }
    }
}