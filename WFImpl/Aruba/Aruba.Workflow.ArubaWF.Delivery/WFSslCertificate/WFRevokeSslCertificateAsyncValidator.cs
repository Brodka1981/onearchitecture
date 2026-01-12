using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.Enums;
using Aruba.Managment.DAL.FullDAL;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFRevokeSslCertificateAsyncValidator : WorkflowOperationValidatorBase<SslCertificateRevocationAsync>
    {
        public override void Validate(SslCertificateRevocationAsync body)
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
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REVOKE_SSL_CERTIFICATE_NOT_EXISTS, new SslWorkflowOperationException()
                {
                    CanRetry = false
                });
            }
            else if (sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Revoking
                && sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.RevokingError)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REVOKE_SSL_CERTIFICATE_WRONG_STATUS
                    .AddPar(SslCertificateServiceStatus.Revoking, (SslCertificateServiceStatus)sslCertificateService.SslCertificateServiceStatusID), new SslWorkflowOperationException()
                    {
                        CanRetry = false
                    });
            }
        }
    }
}
