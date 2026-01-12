using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPSetSslCertificateServiceActivating : OperationBase<SslCertificateServiceActivating, SslCertificateServiceActivatingResult, NullWorkflowOperationValidator<SslCertificateServiceActivating>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSetSslCertificateServiceActivating(SslCertificateServiceActivating parameter) : base(parameter) { }

        public override void Run()
        {
            var timer = WorkflowTimerManager.CreateTimer("SetSslCertificateServiceActivating", UserContext.UserContextUniqId, true);
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                this.Result = delivery_ModelInterface.SetSslCertificateServiceActivating(this.Parameter);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SET_SSL_CERTIFICATE_SERVICE_ACTIVATING_FAILED)
                {
                    SystemException = e
                };
            }
            finally
            {
                if(timer != null)
                    timer.Stop();
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
