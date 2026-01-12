using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using Aruba.Business.DTO.DELIVERY.SslCertificate;
using Aruba.Business.DTO.Enums;
using System.Security.Cryptography.X509Certificates;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPRequestSslCertificateCA : OPSslCertificateBase<SslCertificateCARequest, SslCertificateCARequestResult, OPRequestSslCertificateCAValidator>
    {        
        public override bool CanReverse { get { return true; } }
        private bool _CanRetry = true;
        public override bool CanRetry { get { return _CanRetry; } }

        private readonly CA_ServiceWrapper ca_ServiceWrapper;

        public OPRequestSslCertificateCA(SslCertificateCARequest parameter) : base(parameter) 
        {
            this.ca_ServiceWrapper = new CA_ServiceWrapper();
        }

        public override void Run()
        {
            try
            {
#if DEBUG
                X509Certificate2 cert = new X509Certificate2("F:\\Aruba-Settings\\certificati\\Actails\\WSOPERATOR012345.p12", "9%&5Hg18u8w0lBA8p1");
                var request_Certificate_Task = this.ca_ServiceWrapper.Request_Async(
                    this.Parameter.Certificate_CN, this.Parameter.Certificate_CSR, cert);
#else
                var request_Certificate_Task = this.ca_ServiceWrapper.Request_Async(
                    this.Parameter.Certificate_CN, this.Parameter.Certificate_CSR);
#endif
                request_Certificate_Task.Wait();

                this.Result = new SslCertificateCARequestResult 
                {
                    CA_Certificate_Request_ID = request_Certificate_Task.Result.requestid
                };
            }
            catch (Exception e)
            {
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID, e);
                if (e.InnerException != null &&
                    e.InnerException is WorkflowOperationException &&
                    ((WorkflowOperationException) e.InnerException).SystemException != null &&
                    ((WorkflowOperationException) e.InnerException).SystemException.Message.Contains("Status:340"))
                {
                 
                    /*If Status Code == 340 .. no need to retry so force status,send mail and canRetry = false*/ 
                    new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID).SetErrorBlackListStatus();
                    // Send mail
                    var par = new SslCertificateSendingMail
                    {
                        CompanyCode = Parameter.CompanyCode,
                        CustomerCode = Parameter.CustomerCode,
                        DomainName = Parameter.DomainName,
                        ServiceID = Parameter.ServiceID,
                        NotificationTypeId = NotificationType.SslCertificate_Mail_GeneratingErrorBlackList
                    };
                    base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery", "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFSendMailSslCertificate", par);
                    this._CanRetry = false;
                }
                else
                {
                    new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID).SetErrorStatus();
                }

                if (e is WorkflowOperationException)
                {
                    throw;
                }

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_REQUEST_FAILED.AddPar(""))
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            // nothing, maybe check certificate exists on CA
        }
    }
}
