using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPGetActivationOffice365Data : OperationBase<SendActivationOffice365EmailInfo, PostNotificationEventResult, NullWorkflowOperationValidator<SendActivationOffice365EmailInfo>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPGetActivationOffice365Data(SendActivationOffice365EmailInfo parameter) : base(parameter) { }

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
                notificationEvent.NotificationTypeID = (int)NotificationType.Office365_Activation;

                var offerDescription = Office365MailDataUtility.GetOfferDescription(serviceData.ClassOfServiceId);

                //Built Notification DTO
                notificationEvent.NotificationEventParameters = new List<PostNotificationEventParameter>()
                {
                    new PostNotificationEventParameter() {Name = "OFFICE365USERNAME", Value = this.Parameter.Username },
                    new PostNotificationEventParameter() {Name = "OFFICE365PASSWORD", Value = this.Parameter.Password.SecureData, IsCrypted = true },
                    new PostNotificationEventParameter() {Name = "OFFICE365DURATION", Value = serviceData.Duration.ToString() },
                    new PostNotificationEventParameter() {Name = "OFFICE365QUANTITY", Value = serviceData.NumberOfSeats.ToString() },
                    new PostNotificationEventParameter() {Name = "OFFICE365OFFER", Value = offerDescription},
                    new PostNotificationEventParameter() {Name = "FIRSTNAME", Value = order.CustomerFirstName },
                    new PostNotificationEventParameter() {Name = "LASTNAME", Value = order.CustomerLastNameOrBusinessName},
                    new PostNotificationEventParameter() {Name = "ADDRESS", Value =  order.CustomerAddress},
                    new PostNotificationEventParameter() {Name = "CITY", Value =  order.CustomerMunicipality},
                    new PostNotificationEventParameter() {Name = "PROVINCE", Value =  order.CustomerProvince},
                    new PostNotificationEventParameter() {Name = "ZIPCODE", Value =  order.CustomerZipCode},
                    new PostNotificationEventParameter() {Name = "PHONE", Value =  order.CustomerPhone},
                    new PostNotificationEventParameter() {Name = "EMAIL", Value =  order.CustomerEmail},
                    new PostNotificationEventParameter() {Name = "MAILSUBJECT", Value = string.Empty},
                    new PostNotificationEventParameter() {Name = "IDORDINE", Value = serviceData.OrderID.ToString()}
                };
                
                //execute workflow async to send email notification
                var wf = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
                if(wf != null)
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
            throw new NotImplementedException();
        }
    }
}
