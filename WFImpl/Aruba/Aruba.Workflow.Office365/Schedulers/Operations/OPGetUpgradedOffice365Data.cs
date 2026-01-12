using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPGetUpgradedOffice365Data : OperationBase<SendUpgradedOffice365EmailInfo, PostNotificationEvent, NullWorkflowOperationValidator<SendUpgradedOffice365EmailInfo>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPGetUpgradedOffice365Data(SendUpgradedOffice365EmailInfo parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var technoCommReadOnly = new TECHNO_COMM_ReadModelInterface(UserContext);
                var serviceData = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(this.Parameter.ServiceID);
                var order = technoCommReadOnly.GetDeliveryServiceOrder(this.Parameter.OrderID);

                var notificationEvent = Office365MailDataUtility.MapNotificationEvent(serviceData, order);

                notificationEvent.Username = UserContext.UserName;
                notificationEvent.NotificationTypeID = (int)NotificationType.Office365_Upgraded;

                var offerDescription = Office365MailDataUtility.GetOfferDescription(serviceData.ClassOfServiceId);
                var quantity = order.Lines.Where(p => !p.IsRenewal).Select(p => p.Quantity).FirstOrDefault();

                //Built Notification DTO
                notificationEvent.NotificationEventParameters = new List<PostNotificationEventParameter>()
                {
                    new PostNotificationEventParameter() {Name = "DATASCADENZA", Value = serviceData.ExpiresOnUtc.Value.ToLocalTime().ToString("dd/MM/yyyy")},
                    new PostNotificationEventParameter() {Name = "DOMINIOSCELTO", Value = serviceData.PrimaryDomainName},
                    new PostNotificationEventParameter() {Name = "NOMESERVIZIO", Value = offerDescription},
                    new PostNotificationEventParameter() {Name = "NUMERO", Value = quantity.ToString()},
                    new PostNotificationEventParameter() {Name = "IDORDINE", Value = order.Id.ToString()}
                };

                ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
                Result = notificationEvent;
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
            throw new NotImplementedException();
        }
    }
}