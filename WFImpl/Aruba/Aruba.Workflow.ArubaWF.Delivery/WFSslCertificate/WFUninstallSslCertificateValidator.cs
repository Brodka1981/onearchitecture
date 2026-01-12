using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFUninstallSslCertificateValidator : WorkflowOperationValidatorBase<SslCertificateUninstallation>
    {      
        public override void Validate(SslCertificateUninstallation body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_UNINSTALL_SSL_CERTIFICATE_DATA_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.DomainName))
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_DOMAIN_NAME_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.DomainName_Uninstalling))
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_DOMAIN_NAME_UNINSTALLING_REQUIRED);
            }

            var arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();

            var sslCertificateService = arubaDeliveryReadDAL.Context
                .GetSslCertificateServices(body.DomainName, body.ServiceID)
                .SingleOrDefault();

            if (sslCertificateService == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_NOT_EXISTS);
            }

            if (sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Generated &&
                sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Reactivated &&
                sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Revoking &&
                sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Revoked &&
                sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Renewed
                )
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS
                    .AddPar(string.Format("{0}, {1}", SslCertificateServiceStatus.Generated, SslCertificateServiceStatus.Reactivated, SslCertificateServiceStatus.Renewed), (SslCertificateServiceStatus)sslCertificateService.SslCertificateServiceStatusID));
            }

            var sslCertificateInstallService = arubaDeliveryReadDAL.Context
                .GetSslCertificateInstallServices(body.DomainName_Uninstalling, (int)body.HostingType, null, body.ServiceID)
                .SingleOrDefault();
            
            if (sslCertificateInstallService != null &&
               sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Unprovisioning &&
               sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Provisioned &&
               sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Unprovisioned &&
               sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.ProvisioningError &&
               sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.UnprovisioningError)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS
                    .AddPar(string.Format("{0}, {1}, {2}, {3}", SslCertificateInstallServiceStatus.Provisioned, SslCertificateInstallServiceStatus.Unprovisioned, SslCertificateInstallServiceStatus.ProvisioningError, SslCertificateInstallServiceStatus.UnprovisioningError),
                    (SslCertificateInstallServiceStatus)sslCertificateInstallService.SslCertificateInstallServiceStatusID));
            }
        }
    }
}
