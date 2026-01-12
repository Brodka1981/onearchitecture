using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Provisioning;
using System;
using System.Collections.Generic;

namespace Aruba.Workflow.Office365.Management
{
    public class OPChangeOffice365Password : OperationBase<ChangeOffice365Password, ChangeOffice365PasswordResult, NullWorkflowOperationValidator<ChangeOffice365Password>>
    {
        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public OPChangeOffice365Password(ChangeOffice365Password parameter) : base(parameter)
        { }
        
        public override void Run()
        {
            //Init services
            using (var office365ProvisioningHelper = new Office365ProvisioningHelper(this.UserContext, this.ClientIP, false))
            {
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(this.UserContext);
                var delivery_ModelInterface = new DELIVERY_ModelInterface(this.UserContext);
                var technoCommReadOnly = new TECHNO_COMM_ReadModelInterface(this.UserContext);

                //Get service data
                var service = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(Parameter.ServiceID);
                var order = technoCommReadOnly.GetDeliveryServiceOrder(service.OrderID.Value);
                var provisioningData = office365ProvisioningHelper.Map(service);

                //Generate password and SetCustomerAdminPassword
                office365ProvisioningHelper.SetCustomerAdminPassword(provisioningData);

                //Get new password
                var pwd = provisioningData.CustomerAdminUserPassword;
                if (string.IsNullOrWhiteSpace(pwd))
                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_GET_OFFICE365_ADMIN_PASSWORD.AddPar(Parameter.ServiceID));

                var notificationEvent = Office365MailDataUtility.MapNotificationEvent(service, order);
                notificationEvent.Username = UserContext.UserName;
                notificationEvent.NotificationTypeID = (int)NotificationType.Office365_ChangePassword;

                var offerDescription = Office365MailDataUtility.GetOfferDescription(service.ClassOfServiceId);

                //Built Notification DTO
                notificationEvent.NotificationEventParameters = new List<PostNotificationEventParameter>()
                {
                    new PostNotificationEventParameter() {Name = "OFFICE365USERNAME", Value = service.CustomerAdminUserName },
                    new PostNotificationEventParameter() {Name = "OFFICE365PASSWORD", Value = pwd.Encrypt(), IsCrypted = true },
                    new PostNotificationEventParameter() {Name = "OFFICE365OFFER", Value = offerDescription},
                    new PostNotificationEventParameter() {Name = "SERVICENAME", Value = service.PrimaryDomainName},
                };

                //Execute workflow async to send new password to user
                ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);

                //Insert service note
                delivery_ModelInterface.InsertServiceNote(this.Parameter.ServiceID, "Richiesto reset password per l'utente admin", this.Parameter.Operator);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}