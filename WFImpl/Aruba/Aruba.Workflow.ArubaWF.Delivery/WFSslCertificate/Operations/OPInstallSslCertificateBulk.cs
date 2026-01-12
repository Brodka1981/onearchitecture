using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Notifications = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPInstallSslCertificateBulk : OperationBase<SslCertificateInstallationBulk, SslCertificateInstallationBulkResult, NullWorkflowOperationValidator<SslCertificateInstallationBulk>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly DELIVERY_ReadModelInterface delivery_ReadModelInterface;

        public OPInstallSslCertificateBulk(SslCertificateInstallationBulk parameter)
            : base(parameter)
        {
            delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            this.Result = new SslCertificateInstallationBulkResult();

            var sslCertificateInstallingInfos = new List<Tuple<
                GetSslCertificateInstallationBulkResult.SslCertificateInstallService, 
                bool>>();

            try
            {               
                var arubaTechnorailDAL = new ArubaTechnorailDAL();                

                var getExpiringSslCertificateServicesResult = 
                    delivery_ReadModelInterface.GetSslCertificateInstallationBulk(
                        new GetSslCertificateInstallationBulkQuery
                        {
                            FromProvisioningOnUtc = 
                                this.Parameter.FromProvisioningOnUtc,
                            ToProvisioningOnUtc = 
                                this.Parameter.ToProvisioningOnUtc,
                            SslCertificateInstallServiceStatus = 
                                this.Parameter.SslCertificateInstallServiceStatus,
                            SslCertificateInstallServiceHostingType = 
                                this.Parameter.SslCertificateInstallServiceHostingType,
                        });

                this.Result.InstallServiceCount = 
                    getExpiringSslCertificateServicesResult.SslCertificateInstallServices.Count();

                foreach (var sslCertificateInstallService in 
                    getExpiringSslCertificateServicesResult.SslCertificateInstallServices)
                {
                    this.Result.AddTiming(sslCertificateInstallService.DomainName_Install);

                    var isRenew = false;
                    switch (sslCertificateInstallService.SslCertificateServiceStatus)
                    {
                        case Business.ReadModel.Enums.SslCertificateServiceStatus.Renewed:
                        case Business.ReadModel.Enums.SslCertificateServiceStatus.Renewing:
                        case Business.ReadModel.Enums.SslCertificateServiceStatus.RenewingError:
                        case Business.ReadModel.Enums.SslCertificateServiceStatus.RenewingErrorBlackList:
                            isRenew = true;
                            break;
                    }

                    try
                    {                      
                        var sslCertificateInstallation = new SslCertificateInstallation()
                        {                           
                            ServiceID = sslCertificateInstallService.ServiceID,
                            CompanyCode = sslCertificateInstallService.CompanyCode,
                            CustomerCode = sslCertificateInstallService.CustomerCode,
                            DomainName = sslCertificateInstallService.DomainName,                            
                            DomainName_Installing = sslCertificateInstallService.DomainName_Install,
                            HostingType = ((SslCertificateInstallServiceHostingType)
                                sslCertificateInstallService.SslCertificateInstallServiceHostingType),  
                            Note = "Installazione BULK",
                            SkipEmailNotification = this.Parameter.SkipCustomerEmailNotification,
                            //SkipForceSsl = true or this.Parameter.SkipForceSsl ???
                            IsRenew = isRenew,
                            UserIns = this.Parameter.UserIns,   
                        };

                        var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                            "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificate",
                            sslCertificateInstallation);

                        if (wfResult == null)
                            throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                        if (!wfResult.Success)
                            throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");

                        sslCertificateInstallingInfos.Add(
                            new Tuple<GetSslCertificateInstallationBulkResult.SslCertificateInstallService, bool>(
                            sslCertificateInstallService, true));

                        this.Result.AddTiming(sslCertificateInstallService.DomainName_Install);
                    }
                    catch (Exception ex)
                    {
                        this.Result.InstallServiceErrorsMessages.Add(
                            sslCertificateInstallService.DomainName_Install,
                            ex.ToString());

                        sslCertificateInstallingInfos.Add(
                            new Tuple<GetSslCertificateInstallationBulkResult.SslCertificateInstallService, bool>(
                            sslCertificateInstallService, false));
                    }
                    finally
                    {
                        this.Result.AddTiming(sslCertificateInstallService.DomainName_Install);
                    }
                }              
            }
            catch (Exception e)
            {
                this.Result.ErrorMessage = e.ToString();

                SendReportNotificationIfNeeded(sslCertificateInstallingInfos, e.Message);

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_INSTALLATION_BULK_FAILED)
                {
                    SystemException = e
                };
            }

            SendReportNotificationIfNeeded(sslCertificateInstallingInfos);
        }

        private void SendReportNotificationIfNeeded(
            List<Tuple<GetSslCertificateInstallationBulkResult.SslCertificateInstallService, bool>>
                sslCertificateInstallationingInfos, string error = null)
        {
            if (!string.IsNullOrEmpty(this.Parameter.ReportEmailAddress))
            {
                var emails = this.Parameter.ReportEmailAddress.SplitEx(';');
                var notificationServiceType = Notifications.ServiceTypes.SSL;
                var notificationType = Notifications.NotificationTypes.SSLReportInstallationBulk;
                var recipients = new System.Collections.Generic.List<Notifications.Recipient>();
                foreach (var email in emails)
                {
                    recipients.Add(new Notifications.Recipient(email, Notifications.AddressTypes.Mail));
                }

                var languageCode = "IT";
                var notificationsParameters = new List<Notifications.Parameter>()
                    {
                        new Notifications.Parameter("FROM_PROVISIONING_ON_UTC",
                            this.Parameter.FromProvisioningOnUtc?.ToString("dd/MM/yyyy HH:mm")),

                        new Notifications.Parameter("TO_PROVISIONING_ON_UTC", 
                            this.Parameter.ToProvisioningOnUtc?.ToString("dd/MM/yyyy HH:mm")),

                        new Notifications.Parameter("SSL_CERTIFCATE_INSTALL_SERVICE_STATUS",
                            this.Parameter.SslCertificateInstallServiceStatus.ToString()),

                        new Notifications.Parameter("SSL_CERTIFCATE_INSTALL_SERVICE_HOSTING_TYPE", 
                            this.Parameter.SslCertificateInstallServiceHostingType.ToString()),
                    };

                if (!string.IsNullOrEmpty(error))
                {
                    notificationsParameters.Add(new Notifications.Parameter("ERROR", error));
                }

                var notificationAdditionalInfo = new Notifications.AdditionalInfo()
                {
                    CompanyID = UserContext.CompanyID,
                    UniqueContextCode = string.Format(
                        "SSL_INSTALLATION_BULK_REPORT_NOTIFICATION_{0:dd/MM/yyyy}", DateTime.Now),
                };

                var attachmentStringBuilder = new StringBuilder();
                foreach (var sslCertificateInstallationingInfo in sslCertificateInstallationingInfos)
                {
                    attachmentStringBuilder.AppendFormat("{0},{1}{2}",
                        sslCertificateInstallationingInfo.Item1.DomainName_Install,
                        (sslCertificateInstallationingInfo.Item2 ? "Installing" : "Error"),
                        Environment.NewLine);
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
    }
}
