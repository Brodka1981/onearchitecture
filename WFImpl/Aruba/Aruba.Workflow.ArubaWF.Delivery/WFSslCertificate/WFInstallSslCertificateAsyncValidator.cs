using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.Enums;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFInstallSslCertificateAsyncValidator : WorkflowOperationValidatorBase<SslCertificateInstallationAsync>
    {
        public override void Validate(SslCertificateInstallationAsync body)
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

            var sslCertificateInstallService = arubaDeliveryReadDAL.Context
                .GetSslCertificateInstallServices(null, null, body.ServiceID_Installing, null)
                .SingleOrDefault();

            if (sslCertificateInstallService == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_INSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_NOT_EXISTS, new SslWorkflowOperationException ()
                {
                    CanRetry = false
                });
            }

            if (sslCertificateInstallService.SslCertificateInstallServiceStatusID != (int)SslCertificateInstallServiceStatus.Provisioning)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_INSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS
                    .AddPar(SslCertificateInstallServiceStatus.Provisioning, (SslCertificateInstallServiceStatus)sslCertificateInstallService
                        .SslCertificateInstallServiceStatusID), new SslWorkflowOperationException()
                        {
                            CanRetry = false
                        });
            }
        }
    }
}
