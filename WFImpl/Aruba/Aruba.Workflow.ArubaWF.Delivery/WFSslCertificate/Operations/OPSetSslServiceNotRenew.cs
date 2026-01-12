using Aruba.Business.DTO;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.Model;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPSetSslServiceNotRenew : OperationBase<SslCertificateServiceNotRenew, VoidOutput, NullWorkflowOperationValidator<SslCertificateServiceNotRenew>>
    {
        public OPSetSslServiceNotRenew(SslCertificateServiceNotRenew parameter) : base(parameter)
        { }

        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public override void Run()
        {
            var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            delivery_ModelInterface.SetSslCertificateServicesNotRenew(this.Parameter.ServiceID, this.Parameter.NotRenew);
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
