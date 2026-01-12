using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Sms.Helpers
{
    public class NotificationsHelper
    {
        public static bool IsNotificationJustSent(UserContext userContext, int notificationTypeId, string uniqueContextCode)
        {
            if (String.IsNullOrWhiteSpace(uniqueContextCode))
                return false;

            var readModel = new NOTF_ReadModelInterface(userContext);

            var notifications = readModel.GetNotificationEvents(notificationTypeId, null, null, null, false, false, null, null, null, null, null, uniqueContextCode);

            if (notifications.TotRec != 0)
                return true;

            return false;
        }

        internal static void SMS_Send_Expiration_Alert(string profileName, string dataUltimoUtilizzo, string email)
        {
            var recipients = new List<NTF.Recipient>
            {
                new NTF.Recipient(email, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>
            {
                new NTF.Parameter("USERNAMEMOBYT", profileName),
                new NTF.Parameter("DATAULTIMOUTILIZZO", dataUltimoUtilizzo),
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.SMS,
                notificationType: NTF.NotificationTypes.AvvisoDisattivazione,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: "it"
            );            
        }

        internal static void SMS_Set_Clear_Expired_Credit(string profileName, string customerEmail)
        {
            var recipients = new List<NTF.Recipient>
            {
                new NTF.Recipient(customerEmail, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>
            {
                new NTF.Parameter("USERNAMEMOBYT", profileName),
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.SMS,
                notificationType: NTF.NotificationTypes.PerditaCredito,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: "it"
            );
        }
    }
}
