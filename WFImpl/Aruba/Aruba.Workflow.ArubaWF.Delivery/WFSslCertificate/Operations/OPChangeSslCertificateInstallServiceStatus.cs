using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPChangeSslCertificateInstallServiceStatus : OperationBase<SslCertificateInstallServiceChangeStatus, SslCertificateInstallServiceChangeStatusResult, NullWorkflowOperationValidator<SslCertificateInstallServiceChangeStatus>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPChangeSslCertificateInstallServiceStatus(SslCertificateInstallServiceChangeStatus parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);

                delivery_ModelInterface.ChangeSslCertificateInstallServiceStatus(this.Parameter);
                this.Result = new SslCertificateInstallServiceChangeStatusResult();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {             
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CHANGE_SSL_CERTIFICATE_INSTALL_SERVICE_STATUS_FAILED)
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
