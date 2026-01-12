using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFInstallSslCertificateValidator : WorkflowOperationValidatorBase<SslCertificateInstallation>
    {
        public override void Validate(SslCertificateInstallation body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_INSTALL_SSL_CERTIFICATE_DATA_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.DomainName_Installing))
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_INSTALL_SSL_CERTIFICATE_DOMAIN_NAME_INSTALLING_REQUIRED);
            }

            var arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();

            var sslCertificateService = arubaDeliveryReadDAL.Context
                .GetSslCertificateServices(null, body.ServiceID)
                .SingleOrDefault();

            if (sslCertificateService == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_INSTALL_SSL_CERTIFICATE_SERVICE_NOT_EXISTS);
            }

            if (sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Generated &&
                sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Reactivated &&
                sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Renewed)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_INSTALL_SSL_CERTIFICATE_SERVICE_WORKING_STATUS
                    .AddPar(string.Format("{0}, {1}", SslCertificateServiceStatus.Generated, SslCertificateServiceStatus.Reactivated, SslCertificateServiceStatus.Renewed)));
            }

            var sslCertificateInstallService = arubaDeliveryReadDAL.Context
                .GetSslCertificateInstallServices(body.DomainName_Installing, (int)body.HostingType, null, body.ServiceID)
                .SingleOrDefault();


            if (sslCertificateInstallService != null &&
                sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Provisioning &&
                sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Provisioned &&
                sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Unprovisioned &&
                sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.ProvisioningError &&
                sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.UnprovisioningError)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_INSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS
                    .AddPar(string.Format("{0}, {1}, {2}, {3}, {4}", SslCertificateInstallServiceStatus.Provisioning, SslCertificateInstallServiceStatus.Provisioned, SslCertificateInstallServiceStatus.Unprovisioned, SslCertificateInstallServiceStatus.ProvisioningError, SslCertificateInstallServiceStatus.UnprovisioningError),
                    ((SslCertificateInstallServiceStatus)sslCertificateInstallService.SslCertificateInstallServiceStatusID).ToString()));
            }
        }
    }
}
