using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFReactivateSslCertificateValidator : WorkflowOperationValidatorBase<SslCertificateReactivation>
    {
        public override void Validate(SslCertificateReactivation body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REACTIVATE_SSL_CERTIFICATE_DATA_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.DomainName))
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REACTIVATE_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED);
            }

            var arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();

            var sslCertificateService = arubaDeliveryReadDAL.Context
                .GetSslCertificateServices(body.DomainName, null)
                .SingleOrDefault();

            if (sslCertificateService == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REACTIVATE_SSL_CERTIFICATE_NOT_EXISTS);
            }
            else if (sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Suspended &&
                    sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Reactivating)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REACTIVATE_SSL_CERTIFICATE_WRONG_STATUS
                    .AddPar(string.Format("{0} / {1}", SslCertificateServiceStatus.Suspended, SslCertificateServiceStatus.Reactivating),
                            (SslCertificateServiceStatus)sslCertificateService.SslCertificateServiceStatusID));
            }
        }
    }
}
