using Aruba.Business.DTO;
using Aruba.Business.DTO.DELIVERY.SslCertificate;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class OPSendMailSslCertificate : OperationBase<SslCertificateSendingMail, PostNotificationEvent, NullWorkflowOperationValidator<SslCertificateSendingMail>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private readonly CUST_ReadModelInterface _custReadModelInterface;

        public OPSendMailSslCertificate(SslCertificateSendingMail parameter) : base(parameter)
        {            
            _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _custReadModelInterface = new CUST_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            var customerId = Convert.ToInt32(Parameter.CustomerCode);
            var customerData = _custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(customerId);

            if (customerData == null || customerData.Anagrafica == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_SENDMAIL_GETCUSTOMERDATA_FAILED.AddPar(customerId));
            }

            var domainName = Parameter.DomainName;
            if (domainName.StartsWith("www.") || domainName.StartsWith("lnx.") || domainName.StartsWith("win."))
                domainName = domainName.Remove(0, 4);
            /* Per supersite e epages bisogna mandare sempre il secondo livello alla GetIdLanguageByDomainName */
            if (Parameter.HostingType == SslCertificateInstallServiceHostingType.BaseKit 
                || Parameter.HostingType == SslCertificateInstallServiceHostingType.Epages)
            {
                var items = domainName.Split('.');
                domainName = string.Format("{0}.{1}", items[items.Length - 2], items[items.Length - 1]);
            }

            var languageId = _technoCommReadModelInterface.GetIdLanguageByDomainName(domainName);
            if (!languageId.HasValue)
            {
                var isThirdLevel = _technoServReadModelInterface.IsThirdLevelDomain(domainName);
                if (!isThirdLevel)
                {
                    var trimmedDomainName = domainName.Replace("staging.", string.Empty);
                    languageId = _technoCommReadModelInterface.GetIdLanguageByDomainName(trimmedDomainName);
                }
            }

            string customerLanguage;
            switch (languageId)
            {
                case (int)Lingue.Italiano:
                    customerLanguage = "it";
                    break;
                case (int)Lingue.Spagnolo:
                    customerLanguage = "es";
                    break;
                case (int)Lingue.Inglese:
                    customerLanguage = "en";
                    break;
                default:
                    customerLanguage = "default";
                    break;
            }
          
            var eventParameters = new List<PostNotificationEventParameter>
            {
                new PostNotificationEventParameter
                {
                    Name = "NOMEDOMINIO",
                    Value = Parameter.DomainName
                }
            };

            if (Parameter.NotificationTypeId == NotificationType.SslCertificate_Mail_Renewed_Installed)
            {
                eventParameters.Add(new PostNotificationEventParameter
                {
                    Name = "DATASCADENZACERTIFICATO",
                    Value = Parameter.OldCertificateExpiryDate
                });
                eventParameters.Add(new PostNotificationEventParameter
                {
                    Name = "DATANUOVASCADENZACERTIFICATO",
                    Value = Parameter.CurrentCertificateExpiryDate
                });
                eventParameters.Add(new PostNotificationEventParameter
                {
                    Name = "ANNOCOPYRIGHT",
                    Value = DateTime.Now.Year.ToString()
                });
            }                    

            int notificationTypeId;
            switch (Parameter.NotificationTypeId)
            {
                case NotificationType.SslCertificate_Mail_Installed:
                case NotificationType.SslCertificate_Mail_GeneratingErrorBlackList:
                case NotificationType.SslCertificate_Mail_Uninstalled:
                case NotificationType.SslCertificate_Mail_Revoked:
                case NotificationType.SslCertificate_Mail_Renewed_Installed:
                    notificationTypeId = (int) Parameter.NotificationTypeId;
                    break;
                default:
                    throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_SENDMAIL_WRONG_NOTIFICATIONTYPE
                        .AddPar(string.Format("{0}, {1}, {2}, {3}, {4}",
                        NotificationType.SslCertificate_Mail_Installed,
                        NotificationType.SslCertificate_Mail_GeneratingErrorBlackList,
                        NotificationType.SslCertificate_Mail_Uninstalled,
                        NotificationType.SslCertificate_Mail_Revoked, 
                        NotificationType.SslCertificate_Mail_Renewed_Installed),
                        Parameter.NotificationTypeId));
            }

            var notificationLanguageId = _custReadModelInterface.GetLanguageIdByNotificationTypeId(customerLanguage, notificationTypeId);
            
            var notificationEvent = new PostNotificationEvent
            {
                CompanyCode = Parameter.CompanyCode,
                BrandCode = "ARUBA",
                LanguageID = notificationLanguageId,
                UserID = UserContext?.UserID ?? 0,
                Username = UserContext?.UserName,
                ServiceID = Parameter.ServiceID,
                NotificationEventParameters = eventParameters,
                NotificationTypeID = notificationTypeId,
                DeliveryData = new List<PostDeliveryData>
                {
                    new PostDeliveryData
                    {
                        ChannelID = 1,
                        Recipient = customerData.Anagrafica.Email,
                        ID = Guid.NewGuid()
                    }
                }
            };
            
            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);

            Result = notificationEvent;
        }

        public override void Reverse() { }
    }
}
