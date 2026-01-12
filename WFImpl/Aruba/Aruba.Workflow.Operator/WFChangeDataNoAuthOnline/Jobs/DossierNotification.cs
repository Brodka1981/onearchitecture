using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.CambioDatiPEC
{
    static class DossierNotifications
    {
        public static void Send_SuccessNewContact(string recipientEmail, string ACCOUNTNAME, string CONTACT, string ACCOUNTTYPE)
        {
            //Notifications
            if (!string.IsNullOrWhiteSpace(recipientEmail))
            {
                var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(recipientEmail, NTF.AddressTypes.Mail)
                    };

                var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ACCOUNTNAME", ACCOUNTNAME),
                            new NTF.Parameter("ACCOUNTTYPE", ACCOUNTTYPE),
                            new NTF.Parameter("CONTACT", CONTACT)
                        };

                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.ChangeDataOnlineREM,
                    notificationType: NTF.NotificationTypes.SuccessNewContact,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: "it"
                );
            }

        }

        public static void Send_SuccessOldContact(string recipientEmail, string ACCOUNTNAME_OldPEC)
        {
            //Notifications
            if (!string.IsNullOrWhiteSpace(recipientEmail))
            {
                var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(recipientEmail, NTF.AddressTypes.Mail)
                    };

                var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ACCOUNTNAME", ACCOUNTNAME_OldPEC)
                        };

                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.ChangeDataOnlineREM,
                    notificationType: NTF.NotificationTypes.SuccessOldContact,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: "it"
                );
            }

        }
        public static void Send_WaitingIdentification(string recipientEmail, string ACCOUNTNAME_OldPEC,string newMail,string mobilePhone, string newMobilePhone,string link_Conferma)
        {
            int ESCLUSOSOLOOTPSECTION = 0;
            if(newMobilePhone != null && newMobilePhone != "")
            {
                if (newMobilePhone != mobilePhone)
                    ESCLUSOSOLOOTPSECTION = 1;
            }
            if (newMail != null && newMail != "")
            {
                if (newMail != recipientEmail)
                    ESCLUSOSOLOOTPSECTION = 1;
            }

            //Notifications
            if (!string.IsNullOrWhiteSpace(recipientEmail))
            {
                var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(recipientEmail, NTF.AddressTypes.Mail)
                    };

                var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ACCOUNTNAME", ACCOUNTNAME_OldPEC),
                            new NTF.Parameter("ESCLUSOSOLOOTPSECTION",ESCLUSOSOLOOTPSECTION),
                            new NTF.Parameter("LINK_CONFERMA",link_Conferma)
                        };

                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.ChangeDataOnlineREM,
                    notificationType: NTF.NotificationTypes.WaitingIdentification,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: "it"
                );
            }

        }

        public static void Send_WaitingDocumentation(string recipientEmail, string ACCOUNTNAME_PEC, string newMail, string mobilePhone, string newMobilePhone,string link_Conferma)
        {
            int ESCLUSOSOLOOTPSECTION = 0;
            if (newMobilePhone != null && newMobilePhone != "")
            {
                if (newMobilePhone != mobilePhone)
                    ESCLUSOSOLOOTPSECTION = 1;
            }
            if (newMail != null && newMail != "")
            {
                if (newMail != recipientEmail)
                    ESCLUSOSOLOOTPSECTION = 1;
            }
            //Notifications
            if (!string.IsNullOrWhiteSpace(recipientEmail))
            {
                var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(recipientEmail, NTF.AddressTypes.Mail)
                    };

                var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ACCOUNTNAME", ACCOUNTNAME_PEC),
                            new NTF.Parameter("ESCLUSOSOLOOTPSECTION", ESCLUSOSOLOOTPSECTION),
                            new NTF.Parameter("LINK_CONFERMA",link_Conferma)
                        };

                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.ChangeDataOnlineREM,
                    notificationType: NTF.NotificationTypes.WaitingDocumentation,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: "it"
                );
            }

        }

        public static void Send_ProvideNewDocumentationn(string recipientEmail, string ACCOUNTNAME_PEC, string link_Conferma)
        {
            //Notifications
            if (!string.IsNullOrWhiteSpace(recipientEmail))
            {
                var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(recipientEmail, NTF.AddressTypes.Mail)
                    };

                var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ACCOUNTNAME", ACCOUNTNAME_PEC),
                            new NTF.Parameter("LINK_CONFERMA",link_Conferma)
                        };

                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.ChangeDataOnlineREM,
                    notificationType: NTF.NotificationTypes.ProvideNewDocumentation,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: "it"
                );
            }

        }

        public static void Send_IdentDvoWaiting(string recipientEmail, string DATASCADENZADVO)
        {
            //Notifications
            if (!string.IsNullOrWhiteSpace(recipientEmail))
            {
                var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(recipientEmail, NTF.AddressTypes.Mail)
                    };

                var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("DATASCADENZADVO", DATASCADENZADVO)
                        };

                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.ChangeDataOnlineREM,
                    notificationType: NTF.NotificationTypes.IdentDvoWaiting,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: "it"
                );
            }

        }

    }
}
