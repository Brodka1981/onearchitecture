using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFRevokeSslCertificateValidator : WorkflowOperationValidatorBase<SslCertificateRevocation>
    {
        public override void Validate(SslCertificateRevocation body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REVOKE_SSL_CERTIFICATE_DATA_REQUIRED);
            }

            var arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();

            var sslCertificateService = arubaDeliveryReadDAL.Context
                .GetSslCertificateServices(null, body.ServiceID)
                .SingleOrDefault();

            if (sslCertificateService == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REVOKE_SSL_CERTIFICATE_NOT_EXISTS);
            }
            else if (sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Generated &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Reactivated &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.RevokingError &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Renewed
                    )
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REVOKE_SSL_CERTIFICATE_WRONG_STATUS
                    .AddPar(string.Format("{0}, {1}, {2}, {3}", 
                    SslCertificateServiceStatus.Generated, 
                    SslCertificateServiceStatus.Reactivated, 
                    SslCertificateServiceStatus.RevokingError, 
                    SslCertificateServiceStatus.Renewed),
                    (SslCertificateServiceStatus)sslCertificateService.SslCertificateServiceStatusID));
            }

            var pendingChildServices = arubaDeliveryReadDAL.Context
              .GetSslCertificateInstallServices(null, null, null, sslCertificateService.ServiceID)
              .Where(p => p.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Provisioned &&
                   p.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Unprovisioned &&
                   p.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.ProvisioningError &&
                   p.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.UnprovisioningError).ToList();

            if (pendingChildServices.Any())
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS
                    .AddPar(string.Format("{0}, {1}, {2}, {3}", SslCertificateInstallServiceStatus.Provisioned, SslCertificateInstallServiceStatus.Unprovisioned, SslCertificateInstallServiceStatus.ProvisioningError, SslCertificateInstallServiceStatus.UnprovisioningError),
                    pendingChildServices.First().InstallServiceStatus.ToString()));
            }
        }
    }
}
