using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Provisioning.Gateway.DNSLookup;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPSendDnsConfigurationReminderOffice365Email : OperationBase<SendDnsConfigurationOffice365EmailReminder, SendReminderDnsConfigurationResult, NullWorkflowOperationValidator<SendDnsConfigurationOffice365EmailReminder>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSendDnsConfigurationReminderOffice365Email(SendDnsConfigurationOffice365EmailReminder parameter)
            : base(parameter)
        {
            this.Result = new SendReminderDnsConfigurationResult();
        }

        public override void Run()
        {
            try
            {
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var technoCommReadOnly = new TECHNO_COMM_ReadModelInterface(UserContext);

                var dnsConfigurationsReminder = delivery_ReadModelInterface.GetOffice365DnsConfigurationsReminder(this.Parameter.DaysFromLastModified);
                foreach (var service in dnsConfigurationsReminder.Services)
                {
                    var sendResult = new SendResult();
                    try
                    {
                        if(service.DomainConfigurationTypeID.HasValue && 
                           service.DomainConfigurationTypeID.Value != (int)Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns)
                            throw new ApplicationException(string.Format("Wrong domain configuration type ID for DNS configuration ({0})", service.DomainConfigurationTypeID));

                        sendResult.OrderID = service.OrderID.Value;
                        sendResult.ServiceID = service.ServiceID;

                        var txtRecords = LookupService.GetTXTRecords(service.PrimaryDomainName);
                        var existsTxtRecord = txtRecords.ContainsInsensitive(service.RecordTXT);
                        if (existsTxtRecord)
                            throw new ApplicationException(string.Format("Record TXT exists ({0})", service.RecordTXT));

                        var order = technoCommReadOnly.GetDeliveryServiceOrder(service.OrderID.Value);
                        var notificationEvent = Office365MailDataUtility.MapNotificationEvent(service.ToService(), order);

                        notificationEvent.Username = UserContext.UserName;
                        notificationEvent.NotificationTypeID = (int)NotificationType.Office365_DnsConfiguration_Reminder;

                        var offerDescription = Office365MailDataUtility.GetOfferDescription(service.ClassOfServiceId);

                        //Built Notification DTO
                        notificationEvent.NotificationEventParameters = new List<PostNotificationEventParameter>()
                        {
                            new PostNotificationEventParameter() {Name = "NOMESERVIZIO", Value = offerDescription },
                            new PostNotificationEventParameter() {Name = "VALORERECORD", Value = service.RecordTXT },
                            new PostNotificationEventParameter() {Name = "DOMINIOSCELTO", Value = service.PrimaryDomainName}
                        };

                        ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
                        sendResult.Address = notificationEvent.DeliveryData.ToList().ElementAt(0).Recipient;
                    }
                    catch (Exception ex)
                    {
                        sendResult.Message = ex.Message;
                    }

                    Result.SendResult.Add(sendResult);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_SEND_MAIL, e);
            }
        }

        public override void Reverse()
        {
        }
    }
}
