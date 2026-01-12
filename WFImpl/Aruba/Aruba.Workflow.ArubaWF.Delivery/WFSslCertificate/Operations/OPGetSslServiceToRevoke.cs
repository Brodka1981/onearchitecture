using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPGetSslServiceToRevoke : OperationBase<SslGetServiceToRevokeParameter, List<SslServiceToRevokeResult>, NullWorkflowOperationValidator<SslGetServiceToRevokeParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPGetSslServiceToRevoke(SslGetServiceToRevokeParameter parameter) : base(parameter) { }

        public override void Run()
        {
            
        }
        public override void Validate()
        {

        }

        public override void Reverse()
        {
        }        
    }
}
