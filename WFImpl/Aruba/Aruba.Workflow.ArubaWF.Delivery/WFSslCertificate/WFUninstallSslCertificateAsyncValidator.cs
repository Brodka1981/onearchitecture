using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.Enums;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFUninstallSslCertificateAsyncValidator : WorkflowOperationValidatorBase<SslCertificateUninstallationAsync>
    {
        public override void Validate(SslCertificateUninstallationAsync body)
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

            var sslCertificateInstallService = arubaDeliveryReadDAL.Context
                .GetSslCertificateInstallServices(null, (int)body.HostingType, body.ServiceID_Uninstalling, null)
                .SingleOrDefault();

            if (sslCertificateInstallService == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_NOT_EXISTS, new SslWorkflowOperationException()
                {
                    CanRetry = false
                });
            }

            if (sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Unprovisioning)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS
                    .AddPar(SslCertificateInstallServiceStatus.Unprovisioning, (SslCertificateInstallServiceStatus)sslCertificateInstallService
                        .SslCertificateInstallServiceStatusID), new SslWorkflowOperationException()
                        {
                            CanRetry = false
                        });
            }
        }
    }
}
