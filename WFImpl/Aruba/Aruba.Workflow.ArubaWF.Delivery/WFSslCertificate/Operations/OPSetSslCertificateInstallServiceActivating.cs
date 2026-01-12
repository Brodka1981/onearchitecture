using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPSetSslCertificateInstallServiceActivating : OperationBase<SslCertificateInstallServiceActivating, SslCertificateInstallServiceActivatingResult, NullWorkflowOperationValidator<SslCertificateInstallServiceActivating>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSetSslCertificateInstallServiceActivating(SslCertificateInstallServiceActivating parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);

                this.Result = delivery_ModelInterface.SetSslCertificateInstallServiceActivating(this.Parameter);
            }
            catch(WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SET_SSL_CERTIFICATE_INSTALL_SERVICE_ACTIVATING_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
