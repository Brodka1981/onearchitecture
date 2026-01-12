using Aruba.Business.DTO;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.Enums;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFSuspendSslCertificateAsyncValidator : WorkflowOperationValidatorBase<SslCertificateSuspensionAsync>
    {
        public override void Validate(SslCertificateSuspensionAsync body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_SUSPEND_SSL_CERTIFICATE_DATA_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.DomainName))
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_SUSPEND_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED);
            }

            var arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();

            var service = arubaDeliveryReadDAL.Context
                .GetServiceByID(body.ServiceID)
                .SingleOrDefault();

            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_SUSPEND_SSL_CERTIFICATE_NOT_EXISTS);
            }

            var sslCertificateService = arubaDeliveryReadDAL.Context
               .GetSslCertificateServices(null, body.ServiceID)
               .SingleOrDefault();

            if (sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Suspending)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_SUSPEND_SSL_CERTIFICATE_WRONG_STATUS
                    .AddPar(SslCertificateServiceStatus.Suspending, (SslCertificateServiceStatus)sslCertificateService
                        .SslCertificateServiceStatusID));
            }
        }
    }
}
