using Aruba.Business.DTO;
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
    public class OPSendMailSslCertificateUninstallation : OperationBase<SslCertificateUninstallationSendMailAsync, bool, NullWorkflowOperationValidator<SslCertificateUninstallationSendMailAsync>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly TECHNO_SERV_ReadModelInterface techno_ReadModelInterface;
        public OPSendMailSslCertificateUninstallation(SslCertificateUninstallationSendMailAsync parameter) : base(parameter)
        {
            this.techno_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            try
            {
                var wfResult = default(MessageBrokerResponse);

                List<string> domains = new List<string>();
                SslCertificateSendingMail par = null;
                var readModel = new TECHNO_SERV_ReadModelInterface(this.UserContext);
                switch (Parameter.SslCertificateUninstallationAsync.HostingType)
                {
                    case SslCertificateInstallServiceHostingType.BaseKit:
                    case SslCertificateInstallServiceHostingType.Epages:
                        
                        if (Parameter.SslCertificateUninstallationAsync.HostingType == SslCertificateInstallServiceHostingType.BaseKit)
                        {
                            var basekitDomains = readModel.SSLGetBasekitDomains(this.Parameter.SslCertificateUninstallationAsync.DomainName, true);
                            domains.AddRange(basekitDomains.Select(a => a.dominio));
                            if (!domains.Any())
                            {
                                this.Result = true;
                                return;
                            }
                        }
                        else if (Parameter.SslCertificateUninstallationAsync.HostingType == SslCertificateInstallServiceHostingType.Epages)
                        {
                            domains.AddRange(Parameter.UnprovisionedItems);
                        }
                        domains.ForEach((item) =>
                        {
                            par = new SslCertificateSendingMail
                            {
                                CompanyCode = Parameter.SslCertificateUninstallationAsync.CompanyCode,
                                CustomerCode = Parameter.SslCertificateUninstallationAsync.CustomerCode,
                                DomainName = item,
                                ServiceID = Parameter.SslCertificateUninstallationAsync.ServiceID_Uninstalling,
                                NotificationTypeId = NotificationType.SslCertificate_Mail_Uninstalled,
                                HostingType = Parameter.SslCertificateUninstallationAsync.HostingType
                            };
                            wfResult = base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery", "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFSendMailSslCertificate", par);
                        });
                        break;
                    default:
                        string domainName = DomainHelper.GetDomainFromDomainName(Parameter.SslCertificateUninstallationAsync.DomainName_Uninstalling);
                        var dominio = readModel.GetDomainByDomainName(domainName);
                        if (dominio != null && dominio.Status != 3)
                        {
                            this.Result = true;
                            return;
                        }

                        par = new SslCertificateSendingMail
                        {
                            CompanyCode = Parameter.SslCertificateUninstallationAsync.CompanyCode,
                            CustomerCode = Parameter.SslCertificateUninstallationAsync.CustomerCode,
                            DomainName = Parameter.SslCertificateUninstallationAsync.DomainName_Uninstalling,
                            ServiceID = Parameter.SslCertificateUninstallationAsync.ServiceID_Uninstalling,
                            NotificationTypeId = NotificationType.SslCertificate_Mail_Uninstalled,
                            HostingType = Parameter.SslCertificateUninstallationAsync.HostingType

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
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SEND_MAIL_SSL_CERTIFICATE_UNINSTALLATION_FAILED)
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
