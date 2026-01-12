using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.PEC_FWServiceReference;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPSendAuthorizationOffice365Email : OperationBase<SendAuthorizationOffice365EmailInfo, bool, NullWorkflowOperationValidator<SendAuthorizationOffice365EmailInfo>>
    {
        private static readonly Regex formatLikeRegex = new Regex(@"((?<=(?<!\{))(\{))([^{}]*)(\})", RegexOptions.Compiled);
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public OPSendAuthorizationOffice365Email(SendAuthorizationOffice365EmailInfo parameter) : base(parameter) { }
        public override void Run()
        {
            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            var technoCommReadOnly = new TECHNO_COMM_ReadModelInterface(UserContext);

            var authorizationLinkResult = delivery_ReadModelInterface.GetLastOffice365AuthorizationLinksByServiceId(this.Parameter.ServiceID);
            if (authorizationLinkResult == null)
            {
                delivery_ModelInterface.InsertServiceNote(this.Parameter.ServiceID, $"Cannot find AuthrorizationLink Valid not Used with ServiceID {this.Parameter.ServiceID}", "");
                throw new Exception($"Cannot find AuthrorizationLink Valid not Used with ServiceID {this.Parameter.ServiceID}");
            }
            var serviceData = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(this.Parameter.ServiceID);

            string oneAreaBase = ConfigurationManager.AppSettings["365OneAreaBase"];

            string authorizationlink = $"{oneAreaBase}?guid={authorizationLinkResult.AuthorizationLinksGuid}";

            var order = technoCommReadOnly.GetDeliveryServiceOrder(serviceData.OrderID.Value);

            var notificationEvent = Office365MailDataUtility.MapNotificationEvent(serviceData, order);

            var offerDescription = Office365MailDataUtility.GetOfferDescription(serviceData.ClassOfServiceId);

            var recipients = new System.Collections.Generic.List<WebApi.Client.Notifications.Recipient>();
            recipients.Add(new WebApi.Client.Notifications.Recipient(order.CustomerEmail, WebApi.Client.Notifications.AddressTypes.Mail));
            var notificationServiceType = WebApi.Client.Notifications.ServiceTypes.MS365;
            var notificationType = WebApi.Client.Notifications.NotificationTypes.AuthorizationRequestMS365;

            var notificationsParameters = new List<WebApi.Client.Notifications.Parameter>()
                    {
                    new WebApi.Client.Notifications.Parameter("USERNAME",
                        this.Parameter.Username),

                    new WebApi.Client.Notifications.Parameter("PASSWORD",
                        this.Parameter.Password.GetClearTextValue()),

                    new WebApi.Client.Notifications.Parameter("IDORDINE",
                       serviceData.OrderID.ToString()),
                    
                    new WebApi.Client.Notifications.Parameter("OFFER",
                       offerDescription),

                    new WebApi.Client.Notifications.Parameter("AUTHORIZATIONLINK",
                       authorizationlink)

                };

            WebApi.Client.Notifications.NotificationsCaller.SendNotification(
                notificationServiceType, notificationType, recipients, notificationsParameters,
                "IT", null, null, null);
            this.Result = true;

        }
        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
