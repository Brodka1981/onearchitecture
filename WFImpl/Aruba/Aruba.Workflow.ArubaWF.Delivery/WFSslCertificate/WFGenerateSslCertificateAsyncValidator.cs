using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.Enums;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFGenerateSslCertificateAsyncValidator : WorkflowOperationValidatorBase<SslCertificateGenerationAsync>
    {
        public override void Validate(SslCertificateGenerationAsync body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_GENERATE_SSL_CERTIFICATE_DATA_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.DomainName))
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_GENERATE_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED);
            }

            var arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();

            var sslCertificateService = arubaDeliveryReadDAL.Context
                .GetSslCertificateServices(null, body.ServiceID)
                .SingleOrDefault();

            if (sslCertificateService == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_GENERATE_SSL_CERTIFICATE_SERVICE_NOT_EXISTS, new SslWorkflowOperationException ()
                {
                    CanRetry = false
                });
            }

                if (sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Generating)
                {
                    throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_GENERATE_SSL_CERTIFICATE_WRONG_STATUS
                         .AddPar(ServiceStatuses.Activating, (ServiceStatuses)sslCertificateService.ServiceStatusID), new SslWorkflowOperationException()
                         {
                             CanRetry = false
                         });
                }
            }
    }
}
