using Aruba.Business.DTO.DELIVERY.SslCertificate;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class OPSendMailSslCertificateInstallationAsync : OperationBase<SslCertificateInstallationSendMailAsync, bool, NullWorkflowOperationValidator<SslCertificateInstallationSendMailAsync>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly TECHNO_SERV_ReadModelInterface techno_ReadModelInterface;
        public OPSendMailSslCertificateInstallationAsync(SslCertificateInstallationSendMailAsync parameter) : base(parameter)
        {
            this.techno_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            try
            {
                this.ParentWorkflow.Message.ReferenceValue =
                    this.Parameter.SslCertificateInstallationAsync.DomainName_Installing;

                var wfResult = default(MessageBrokerResponse);

                SslCertificateSendingMail par;
                var domains = new List<string>();
                var CurrentCertificateExpiryDate = Parameter.ExpiresOnUtc != null ? DateTime.Parse(Parameter.ExpiresOnUtc.ToDateTime().ToShortDateString()) : DateTime.MinValue;
                var OldCertificateExpiryDate = CurrentCertificateExpiryDate != DateTime.MinValue ? CurrentCertificateExpiryDate.AddYears(-1) : DateTime.MinValue;
                switch (Parameter.SslCertificateInstallationAsync.HostingType)
                {
                    case SslCertificateInstallServiceHostingType.BaseKit:
                    case SslCertificateInstallServiceHostingType.Epages:
                        if (Parameter.SslCertificateInstallationAsync.HostingType == SslCertificateInstallServiceHostingType.BaseKit)
                        {
                            var domainsBasekit = techno_ReadModelInterface.SSLGetBasekitDomains(this.Parameter.SslCertificateInstallationAsync.DomainName);
                            domains.AddRange(domainsBasekit.Select(a => a.dominio));
                        }
                        else if (Parameter.SslCertificateInstallationAsync.HostingType == SslCertificateInstallServiceHostingType.Epages)
                        {
                            domains.AddRange(Parameter.ProvisionedItems);
                        }

                        domains.ForEach((item) =>
                        {
                            par = new SslCertificateSendingMail
                            {
                                CompanyCode = Parameter.SslCertificateInstallationAsync.CompanyCode,
                                CustomerCode = Parameter.SslCertificateInstallationAsync.CustomerCode,
                                DomainName = item,
                                ServiceID = Parameter.SslCertificateInstallationAsync.ServiceID_Installing,
                                CurrentCertificateExpiryDate = CurrentCertificateExpiryDate.ToString("dd/MM/yyyy"),
                                OldCertificateExpiryDate = OldCertificateExpiryDate.ToString("dd/MM/yyyy"),
                                NotificationTypeId =
                                    this.Parameter.SslCertificateInstallationAsync.IsRenew ?
                                    NotificationType.SslCertificate_Mail_Renewed_Installed :
                                    NotificationType.SslCertificate_Mail_Installed,

                                HostingType = Parameter.SslCertificateInstallationAsync.HostingType

                            };
                            wfResult = base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery", "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFSendMailSslCertificate", par);
                        });
                        break;

                    default:
                        par = new SslCertificateSendingMail
                        {
                            CompanyCode = Parameter.SslCertificateInstallationAsync.CompanyCode,
                            CustomerCode = Parameter.SslCertificateInstallationAsync.CustomerCode,
                            DomainName = Parameter.SslCertificateInstallationAsync.DomainName_Installing,
                            ServiceID = Parameter.SslCertificateInstallationAsync.ServiceID_Installing,
                            CurrentCertificateExpiryDate = CurrentCertificateExpiryDate.ToString("dd/MM/yyyy"),
                            OldCertificateExpiryDate = OldCertificateExpiryDate.ToString("dd/MM/yyyy"),
                            NotificationTypeId =
                               this.Parameter.SslCertificateInstallationAsync.IsRenew ?
                                        NotificationType.SslCertificate_Mail_Renewed_Installed :
                                        NotificationType.SslCertificate_Mail_Installed,
                            HostingType = Parameter.SslCertificateInstallationAsync.HostingType
                        };
                        wfResult = base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery", "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFSendMailSslCertificate", par);
                        break;
                }


                if (wfResult == null)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                if (!wfResult.Success)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");


                this.Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SEND_MAIL_SSL_CERTIFICATE_INSTALLATION_ASYNC_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
