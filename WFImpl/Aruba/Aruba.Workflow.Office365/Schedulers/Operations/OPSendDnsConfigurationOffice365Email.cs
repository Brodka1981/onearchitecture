using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPGetDnsConfigurationOffice365EmailData : OperationBase<SendDnsConfigurationOffice365Email, PostNotificationEventResult, NullWorkflowOperationValidator<SendDnsConfigurationOffice365Email>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPGetDnsConfigurationOffice365EmailData(SendDnsConfigurationOffice365Email parameter)
            : base(parameter)
        { }

        public override void Run()
        {
            try
            {
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var technoCommReadOnly = new TECHNO_COMM_ReadModelInterface(UserContext);
                var serviceData = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(this.Parameter.ServiceID);
                var order = technoCommReadOnly.GetDeliveryServiceOrder(serviceData.OrderID.Value);

                var notificationEvent = Office365MailDataUtility.MapNotificationEvent(serviceData, order);

                notificationEvent.Username = UserContext.UserName;
                notificationEvent.NotificationTypeID = (int)NotificationType.Office365_DnsConfiguration;

                var offerDescription = Office365MailDataUtility.GetOfferDescription(serviceData.ClassOfServiceId);

                //Built Notification DTO
                notificationEvent.NotificationEventParameters = new List<PostNotificationEventParameter>()
                {
                    new PostNotificationEventParameter() {Name = "NOMESERVIZIO", Value = offerDescription },
                    new PostNotificationEventParameter() {Name = "VALORERECORD", Value = serviceData.RecordTXT },
                    new PostNotificationEventParameter() {Name = "DOMINIOSCELTO", Value = serviceData.PrimaryDomainName}
                };
                
                var wf = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
                if (wf != null)
                    Result = wf.GetResultValue<PostNotificationEventResult>();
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
