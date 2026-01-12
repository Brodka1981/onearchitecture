using Aruba.Business.DTO.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPInstallSslCertificateAsync : OperationBase<SslCertificateInstallationAsync, bool, NullWorkflowOperationValidator<SslCertificateInstallationAsync>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPInstallSslCertificateAsync(SslCertificateInstallationAsync parameter) : base(parameter)
        { }

        public override void Run()
        {
            try
            {
                var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                    "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificateAsync",
                    this.Parameter);
                if (wfResult == null)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                if (!wfResult.Success)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");

                this.Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_INSTALL_SSL_CERTIFICATE_ASYNC_FAILED)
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