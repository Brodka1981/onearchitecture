using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    //Load EXPIRED  SslCertificate from Delivery
    public class OPGetExpiredSslDomainsToRevoke : OperationBase<GetExpiredSslDomainsToRevokeParameter, List<GetExpiredSslDomainsToRevokeResult>, NullWorkflowOperationValidator<GetExpiredSslDomainsToRevokeParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        
        public OPGetExpiredSslDomainsToRevoke(GetExpiredSslDomainsToRevokeParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = new List<GetExpiredSslDomainsToRevokeResult>();

                var delivery_ReadModelInterface = new Interfaces.ReadModel.DELIVERY_ReadModelInterface(UserContext);

                var domains = delivery_ReadModelInterface.GetExpiredSslDomainsToRevoke();
                domains.ForEach(domain => Result.Add(new GetExpiredSslDomainsToRevokeResult()
                {
                    CertificateServiceID = domain.CertificateServiceID,
                    CertificateDomainName = domain.CertificateDomainName
                }));

                // Load domains into delivery database
                BulkLoadDomains();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(
                    MessageCodesSslCertificate.ERR_LOAD_DOMAIN_SSL_CERTIFICATE_REVOCATION_FAILED, ex);
            }
        }

        private void BulkLoadDomains()
        {
            var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);

            this.Result.ForEach(item =>
            {
                delivery_ModelInterface.AddExpiredSslDomainsToRevoke(
                    item.CertificateServiceID, item.CertificateDomainName, 13, true);
            });
        }

        public override void Validate()
        { }

        public override void Reverse()
        { }
    }
}