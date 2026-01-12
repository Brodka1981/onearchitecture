using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
   public  class OPChangeSslCertificateToRevokeStatus : OperationBase<SslCertificateServiceChangeStatus, SslCertificateServiceChangeStatusResult, NullWorkflowOperationValidator<SslCertificateServiceChangeStatus>>
   {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPChangeSslCertificateToRevokeStatus(SslCertificateServiceChangeStatus parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                delivery_ModelInterface.SetSslCertificateToRevokeStatus(this.Parameter.ServiceID, 0 , (int)this.Parameter.Status);
            }
            catch (Exception e)
            {
                if (e is WorkflowOperationException)
                {
                    throw;
                }

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CHANGE_SSL_CERTIFICATE_TOREVOKE_STATUS_FAILED)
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
