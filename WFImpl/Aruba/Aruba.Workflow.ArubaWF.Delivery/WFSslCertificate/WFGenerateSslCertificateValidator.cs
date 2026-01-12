using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFGenerateSslCertificateValidator : WorkflowOperationValidatorBase<SslCertificateGeneration>
    {
        public override void Validate(SslCertificateGeneration body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_GENERATE_SSL_CERTIFICATE_DATA_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.DomainName))
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_GENERATE_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED);
            }

            if (body.Installations != null &&
                body.Installations.Any(i => string.IsNullOrEmpty(i.DomainName)))
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_GENERATE_SSL_CERTIFICATE_INSTALLATION_DOMAIN_NAME_REQUIRED);
            }

            var arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();

            var sslCertificateServices = arubaDeliveryReadDAL.Context
                .GetSslCertificateServices(body.DomainName, null).ToList();

            foreach (var sslCertificateService in sslCertificateServices)
            {
                if (sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Generated &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Revoked &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Cancelled &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.GeneratingError  &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.GeneratingErrorBlackList &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Renewed &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.RenewingError &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.RenewingErrorBlackList
                    )
                {
                    throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_GENERATE_SSL_CERTIFICATE_WRONG_STATUS
                        .AddPar(string.Format("{0}, {1}, {2}, {3}, {4}, {5}, {6}", 
                        SslCertificateServiceStatus.Generated, 
                        SslCertificateServiceStatus.Revoked,
                        SslCertificateServiceStatus.GeneratingError,
                        SslCertificateServiceStatus.GeneratingErrorBlackList,
                        SslCertificateServiceStatus.Renewed,
                        SslCertificateServiceStatus.RenewingError,
                        SslCertificateServiceStatus.RenewingErrorBlackList
                        ),
                        ((SslCertificateServiceStatus)sslCertificateService.SslCertificateServiceStatusID).ToString()));
                }

                var pendingChildServices = arubaDeliveryReadDAL.Context
                  .GetSslCertificateInstallServices(null, null, null, sslCertificateService.ServiceID)
                  .Where(p => p.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Provisioned &&
                       p.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Unprovisioned &&
                       p.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Provisioning &&
                       p.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.ProvisioningError &&
                       p.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.UnprovisioningError).ToList();

                if (pendingChildServices.Any())
                {
                    throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_INSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS
                        .AddPar(string.Format("{0}, {1}, {2}, {3}", SslCertificateInstallServiceStatus.Provisioned, SslCertificateInstallServiceStatus.Unprovisioned, SslCertificateInstallServiceStatus.ProvisioningError, SslCertificateInstallServiceStatus.UnprovisioningError),
                        pendingChildServices.First().InstallServiceStatus.ToString()));
                }
            }
        }
    }
}