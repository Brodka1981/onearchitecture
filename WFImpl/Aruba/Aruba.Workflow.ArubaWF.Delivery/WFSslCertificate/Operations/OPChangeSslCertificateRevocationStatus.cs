using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPChangeSslCertificateRevocationStatus : OperationBase<SslCertificateRevocationChangeStatus, SslCertificateRevocationChangeStatusResult, NullWorkflowOperationValidator<SslCertificateRevocationChangeStatus>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        public Business.DTO.Enums.SslCertificateServiceStatus Status { get; set; }
        public OPChangeSslCertificateRevocationStatus(SslCertificateRevocationChangeStatus parameter) : base(parameter) { }
        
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
