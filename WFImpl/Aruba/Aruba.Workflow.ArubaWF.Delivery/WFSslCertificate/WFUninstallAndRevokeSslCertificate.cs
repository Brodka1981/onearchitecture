using Aruba.Business.DTO.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    // Bulk Load on SslCertificateToRevoke table and uninstall when necessary
    public class WFUninstallAndRevokeSslCertificate : WorkflowBase<SslCertificateUninstallationAndRevoke, bool, NullWorkflowOperationValidator<SslCertificateUninstallationAndRevoke>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFUninstallAndRevokeSslCertificate(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            /* Load EXPIRED  SslCertificate from Delivery  (SslCertificateToRevoke.status = 13) */
            steps.Add(new OPGetExpiredSslDomainsToRevoke(new GetExpiredSslDomainsToRevokeParameter()));

            /* Load EXPIRED Domains from Technorail  (SslCertificateToRevoke.status = 0) */
            steps.Add(new OPGetSslDomainsToRevoke(new SslDomainsToRevokeParameter()));

            //TODO: Add OPBulkLoadDomainsToRevoke with result of previous OP ?!?!?      
            
            steps.Add(new OPRevokeSslCertificateExpiredDomain(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPGetSslDomainsToRevoke)
            {
                //TODO: Add OPBulkLoadDomainsToRevoke with result of previous OP ?!?!?
                /*var stepOps = GetStepOperation<OPGetSslDomainsToRevoke>();
                var currentOp = operation as OPBulkLoadDomainsToRevoke;
                currentOp.Parameter.ServiceID_Renewed = stepOps.Result.ServiceID;*/
            }
            else if (operation is OPSetSslCertificateServiceActivating)
            {

            }
            else if (operation is OPGetExpiredSslDomainsToRevoke)
            {

            }
            else if (operation is OPRevokeSslCertificateExpiredDomain)
            {

            }
        }
    }
}
