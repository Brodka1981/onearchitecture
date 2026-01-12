using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using System;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPStoreSslCertificate : OPSslCertificateBase<SslCertificateStoring, SslCertificateStoringResult, NullWorkflowOperationValidator<SslCertificateStoring>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPStoreSslCertificate(SslCertificateStoring parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                new Operations.SSLRobot().StorePEM_Async(this.Parameter.DomainName, this.Parameter.CSR_ID, 
                    this.Parameter.Certificate_PEM).Wait();
                this.Result = new SslCertificateStoringResult {};                
            }
            catch (Exception e)
            {
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID, e);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID).SetErrorStatus();

                if (e is WorkflowOperationException)
                    throw;

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_STORE_SSL_CERTIFICATE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            // nothing
        }
    }
}
