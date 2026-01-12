using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Notifications = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPRenewSslCertificateBulk : OperationBase<SslCertificateRenewBulk, SslCertificatesRenovationResult, NullWorkflowOperationValidator<SslCertificateRenewBulk>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPRenewSslCertificateBulk(SslCertificateRenewBulk parameter)
            : base(parameter)
        {          
            this.Result = new SslCertificatesRenovationResult();
        }

        public override void Run()
        {
            var getSslCertificateRenewBulkResult = default(GetSslCertificateRenewBulkResult);

            try
            {                
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                 getSslCertificateRenewBulkResult = delivery_ReadModelInterface.GetSslCertificateRenewBulk(
                        new GetSslCertificateRenewBulkQuery
                        {
                            FromGeneratedOnUtc = this.Parameter.FromGeneratedOnUtc,
                            ToGeneratedOnUtc = this.Parameter.ToGeneratedOnUtc,
                            FromExpiresOnUtc = this.Parameter.FromExpiresOnUtc,
                            ToExpiresOnUtc = this.Parameter.ToExpiresOnUtc,
                            SslCertificateServiceStatus = this.Parameter.SslCertificateServiceStatus,
                            CertificatesPolicies = this.Parameter.CertificatesPolicies,
                            MaxCount = this.Parameter.MaxCount
                        });

                this.Result.ServiceCount = getSslCertificateRenewBulkResult.SslCertificateServices.Count();
              
                foreach (var itemCert in getSslCertificateRenewBulkResult.SslCertificateServices)
                {
                    var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                            "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFEnqueueSslCertificatesRenovation",
                            new EnqueueSslCertificatesRenovation()
                            {
                                ProcessId = this.Result.ProcessId,
                                CompanyCode = itemCert.CompanyCode,
                                DomainName = itemCert.DomainName,
                                ServiceID = itemCert.ServiceID,
                                SkipCustomerEmailNotification = this.Parameter.SkipCustomerEmailNotification,
                                SkipUpdateExpireDate = this.Parameter.SkipUpdateExpireDate,
                                UserIns = this.Parameter.UserIns,
                                TipoRinnovo = "BULK"
                            }); 

                    if (wfResult == null)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                    if (!wfResult.Success)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");
                }
            }
            catch (Exception e)
            {
                this.Result.ErrorMessage = e.ToString();

                SendReportNotificationIfNeeded(getSslCertificateRenewBulkResult?.SslCertificateServices, e.Message);

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_RENEW_BULK_FAILED)
                {
                    SystemException = e
                };
            }

            SendReportNotificationIfNeeded(getSslCertificateRenewBulkResult?.SslCertificateServices);
        }

        public void SendReportNotificationIfNeeded(
            GetSslCertificateRenewBulkResult.SslCertificateService[] sslCertificateServices, string error = null)
        {
            if (!string.IsNullOrEmpty(this.Parameter.ReportEmailAddress))
            {
                var emails = this.Parameter.ReportEmailAddress.SplitEx(';');
                var notificationServiceType = Notifications.ServiceTypes.SSL;
                var notificationType = Notifications.NotificationTypes.SSLReportRenewBulk;
                var recipients = new System.Collections.Generic.List<Notifications.Recipient>();
                foreach (var email in emails)
                {
                    recipients.Add(new Notifications.Recipient(email, Notifications.AddressTypes.Mail));
                }

                var languageCode = "IT";
                var notificationsParameters = new List<Notifications.Parameter>()
                    {
                        new Notifications.Parameter("FROM_EXPIRES_ON_UTC",this.Parameter.FromExpiresOnUtc?.ToString("dd/MM/yyyy HH:mm:ss")),
                        new Notifications.Parameter("TO_EXPIRES_ON_UTC", this.Parameter.ToExpiresOnUtc?.ToString("dd/MM/yyyy HH:mm:ss")),
                        new Notifications.Parameter("SSL_CERTIFCATE_SERVICE_STATUS", this.Parameter.SslCertificateServiceStatus.ToString()),
                    };

                if (!string.IsNullOrEmpty(error))
                {
                    notificationsParameters.Add(new Notifications.Parameter("ERROR", error));
                }

                var notificationAdditionalInfo = new Notifications.AdditionalInfo()
                {
                    CompanyID = UserContext.CompanyID,
                    UniqueContextCode = string.Format(
                        "SSL_RENEW_BULK_REPORT_NOTIFICATION_{0:dd/MM/yyyy}", DateTime.Now)
                };

                var attachmentStringBuilder = new StringBuilder();
                if (sslCertificateServices != null)
                {
                    foreach (var sslCertificateService in sslCertificateServices)
                    {
                        attachmentStringBuilder.AppendFormat("{0}{1}",
                            sslCertificateService.DomainName, Environment.NewLine);
                    }
                }

                var attachments = new List<Guid>();

                attachments.Add(
                    Notifications.NotificationsCaller.UploadTempAttachment(
                        Encoding.UTF8.GetBytes(attachmentStringBuilder.ToString()),
                        notificationAdditionalInfo.UniqueContextCode + ".csv"));

                Notifications.NotificationsCaller.SendNotification(
                    notificationServiceType, notificationType, recipients, notificationsParameters,
                    languageCode, notificationAdditionalInfo, null, attachments);

                this.Result.EmailSent = true;
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        private bool CanRenew(string nomeDominio, DateTime dataScadenza)
        {
            var result = true;
            var split = nomeDominio.Split('.');
            var tld = split[split.Length - 1].ToLowerInvariant();
            var dateNow = DateTime.Now.Date;

            if (tld == "eu")
            {
                if (dateNow.AddDays(-39).Subtract(dataScadenza.Date).TotalDays >= 0)
                    result = false;
            }
            else if (tld == "es")
            {
                if (dateNow.AddDays(-9).Subtract(dataScadenza.Date).TotalDays >= 0)
                    result = false;
            }
            else
            {
                if (dateNow.AddDays(-29).Subtract(dataScadenza.Date).TotalDays >= 0)
                    result = false;
            }

            return result;
        }
    }
}
