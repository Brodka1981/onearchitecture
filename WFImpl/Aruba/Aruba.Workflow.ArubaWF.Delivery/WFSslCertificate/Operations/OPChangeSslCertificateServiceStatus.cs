using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Diagnostics;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPChangeSslCertificateServiceStatus : OperationBase<SslCertificateServiceChangeStatus, SslCertificateServiceChangeStatusResult, NullWorkflowOperationValidator<SslCertificateServiceChangeStatus>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPChangeSslCertificateServiceStatus(SslCertificateServiceChangeStatus parameter) : base(parameter) { }

        public override void Run()
        {
            Stopwatch timer = null;
            try
            {
                timer = WorkflowTimerManager.CreateTimer("ChangeSslCertificateServiceStatus", UserContext.UserContextUniqId, true);
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                delivery_ModelInterface.ChangeSslCertificateServiceStatus(this.Parameter);
                this.Result = new SslCertificateServiceChangeStatusResult();  
            }
            catch (Exception e)
            {
                if (e is WorkflowOperationException)
                {
                    throw;
                }

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CHANGE_SSL_CERTIFICATE_SERVICE_STATUS_FAILED)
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
            // nothing
        }
    }
}
