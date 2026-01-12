using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Linq;
using System.Threading.Tasks;


namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPVerifySslCertificateCAStatusChanged : OPSslCertificateBase<SslCertificateCAStatusChangeVerification, SslCertificateCAStatusChangeVerificationResult, OPVerifySslCertificateCAStatusChangedValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly CA_ServiceWrapper ca_ServiceWrapper;

        public OPVerifySslCertificateCAStatusChanged(SslCertificateCAStatusChangeVerification parameter) : base(parameter)
        {
            this.ca_ServiceWrapper = new CA_ServiceWrapper();
        }

        public override void Run()
        {
            try
            {
                var sslCertificateCAStatusChangeVerificationResult_Task = this.VerifySslCertificateCAStatusChanged_Async(this.Parameter);
                sslCertificateCAStatusChangeVerificationResult_Task.Wait();

                this.Result = new SslCertificateCAStatusChangeVerificationResult();
            }
            catch (Exception e)
            {
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID, e);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID).SetErrorStatus();

                if (e is WorkflowOperationException)
                {
                    throw;
                }

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_VERIFY_STATUS_CHANGED_FAILED.AddPar(""))
                {
                    SystemException = e
                };
            }
        }

        private async Task<SslCertificateCAStatusChangeVerificationResult> VerifySslCertificateCAStatusChanged_Async(SslCertificateCAStatusChangeVerification sslCertificateCAStatusChangeVerification)
        {
            var webra_CertInfo_Response = await this.ca_ServiceWrapper.CertInfo_Async(sslCertificateCAStatusChangeVerification.CA_Certificate_ID);

           if (!this.Parameter.Statuses.Contains((SslCertificateCAStatus)Enum.Parse(typeof(SslCertificateCAStatus),
                        webra_CertInfo_Response.certstatus)))
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_VERIFY_STATUS_CHANGED_FAILED
                            .AddPar(string.Format(" ({0} - {1}: {2})", webra_CertInfo_Response.status,
                                webra_CertInfo_Response.certstatus, webra_CertInfo_Response.msg))); 
            }

           return new SslCertificateCAStatusChangeVerificationResult
           {

           };
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
