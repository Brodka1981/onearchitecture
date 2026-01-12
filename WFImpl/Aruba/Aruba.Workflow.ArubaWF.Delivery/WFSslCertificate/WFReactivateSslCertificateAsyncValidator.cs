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
    public class WFReactivateSslCertificateAsyncValidator : WorkflowOperationValidatorBase<SslCertificateReactivationAsync>
    {
        public override void Validate(SslCertificateReactivationAsync body)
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
                .GetSslCertificateServices(null, body.ServiceID)
                .SingleOrDefault();

            if (sslCertificateService == null)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REACTIVATE_SSL_CERTIFICATE_NOT_EXISTS);
            }
            else if (sslCertificateService.SslCertificateServiceStatusID != (int)SslCertificateServiceStatus.Reactivating)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.VLD_REACTIVATE_SSL_CERTIFICATE_WRONG_STATUS
                    .AddPar(SslCertificateServiceStatus.Reactivating, (SslCertificateServiceStatus)sslCertificateService
                        .SslCertificateServiceStatusID));
            }
        }
    }
}
