using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using System;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPGetSslCertificateStored : OPSslCertificateBase<SslCertificateStoredQuery, SslCertificateStoredQueryResult, NullWorkflowOperationValidator<SslCertificateStoredQuery>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPGetSslCertificateStored(SslCertificateStoredQuery parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {              
                var sslRobot = new Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations.SSLRobot();

                var get_StoredCertificate_Task = sslRobot.GetPEMStored_Async(
                    this.Parameter.DomainName, this.Parameter.CSR_ID);
                get_StoredCertificate_Task.Wait();

                this.Result = new SslCertificateStoredQueryResult 
                {
                     Certificate_PEM = get_StoredCertificate_Task.Result.pem,
                     Certificate_PFX = get_StoredCertificate_Task.Result.pfx,
                     Certificate_PFX_EXPORT_PASSWORD = get_StoredCertificate_Task.Result.pfx_export_password,
                }; 
            }
            catch (Exception e)
            {
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID_Install, e);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID_Install).SetErrorStatus();

                if (e is WorkflowOperationException)
                {
                    throw;
                }

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_STORED_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        { }
    }
}