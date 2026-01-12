using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    //Load EXPIRED Domains from Technorail 
    public class OPGetSslDomainsToRevoke : OperationBase<SslDomainsToRevokeParameter, List<SslDomainsToRevokeResult>, NullWorkflowOperationValidator<SslDomainsToRevokeParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        
        public OPGetSslDomainsToRevoke(SslDomainsToRevokeParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                this.Result = new List<SslDomainsToRevokeResult>();
                var techno_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var domains = techno_ReadModelInterface.SSLGetDomainToRevoke();

                foreach (USP_SSLGetDomainToRevokeResult item in domains)
                {                   
                    var dataScadenza = DateTime.Parse(item.DataScadenza.ToString("yyyy-MM-dd"));
                        this.Result.Add(new SslDomainsToRevokeResult()
                        {
                            IdDominio = item.IdDominio,
                            NomeDominio = item.NomeDominio,
                            Status = item.Status,
                            DataScadenza = dataScadenza
                        });
                }

                // Load Domains into delivery Database
                BulkLoadDomain();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_LOAD_DOMAIN_SSL_CERTIFICATE_REVOCATION_FAILED, ex);
            }
        }

        private void BulkLoadDomain()
        {
            var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);

            foreach (SslDomainsToRevokeResult item in this.Result)
            {
                delivery_ModelInterface.AddSslDomainsToRevoke(item.NomeDominio, 0, true, true, null, null);
            }
        }

        public override void Validate()
        { }

        public override void Reverse()
        { }
    }
}