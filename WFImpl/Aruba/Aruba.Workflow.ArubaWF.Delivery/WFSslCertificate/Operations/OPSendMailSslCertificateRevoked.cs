using Aruba.Business.DTO.DELIVERY.SslCertificate;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class OPSendMailSslCertificateRevoked : OperationBase<SslCertificateRevocationAsync, bool, NullWorkflowOperationValidator<SslCertificateRevocationAsync>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailSslCertificateRevoked(SslCertificateRevocationAsync parameter) : base(parameter)
        { }

        public override void Run()
        {
            try
            {                
                var par = new SslCertificateSendingMail
                {
                    CompanyCode = Parameter.CompanyCode,
                    CustomerCode = Parameter.CustomerCode,
                    DomainName = Parameter.DomainName,
                    ServiceID = Parameter.ServiceID,
                    NotificationTypeId = NotificationType.SslCertificate_Mail_Revoked
                };

                var wfResult = base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                    "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFSendMailSslCertificate", par);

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
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SEND_MAIL_SSL_CERTIFICATE_REVOKED_FAILED)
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
