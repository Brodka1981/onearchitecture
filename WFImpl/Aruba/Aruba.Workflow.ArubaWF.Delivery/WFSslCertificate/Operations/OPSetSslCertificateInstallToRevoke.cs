using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    //set SslCertificateToRevoke.status from 5 to 13 if uninstalled
    public class OPSetSslCertificateInstallToRevoke : OperationBase<SslSetServiceInstallToRevokeParameter, bool, NullWorkflowOperationValidator<SslSetServiceInstallToRevokeParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSetSslCertificateInstallToRevoke(SslSetServiceInstallToRevokeParameter parameter) : base(parameter) { }

        public override void Run()
        {
            var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            delivery_ModelInterface.SetSslCertificateInstallToRevoke();
            this.Result = true;

        }
        public override void Validate()
        { }

        public override void Reverse()
        { }
    }
}
