using Aruba.Business.DTO.DELIVERY.SslCertificate;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPRenewSslCertificateCA : OPSslCertificateBase<SslCertificateCARequestRenew, SslCertificateCARequestResult, NullWorkflowOperationValidator<SslCertificateCARequestRenew>>
    {
        public override bool CanReverse { get { return false; } }
        private bool _CanRetry = true;
        public override bool CanRetry { get { return _CanRetry; } }

        private readonly CA_ServiceWrapper ca_ServiceWrapper;

        public OPRenewSslCertificateCA(SslCertificateCARequestRenew parameter)
            : base(parameter) 
        {
            this.ca_ServiceWrapper = new CA_ServiceWrapper();
        }
        
        public override void Run()
        {
            var timer = WorkflowTimerManager.CreateTimer("Renewal_Async", UserContext.UserContextUniqId, true);
            WorkflowTimerManager.SetDomainName(UserContext.UserContextUniqId, this?.Parameter?.DomainName);
            try
            {
                var request_Certificate_Task = this.ca_ServiceWrapper.Renewal_Async(
                    this.Parameter.CA_Certificate_ID, this.Parameter.Certificate_CSR, this.Parameter.Rekeying);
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
                    ((WorkflowOperationException)e.InnerException).SystemException != null &&
                    ((WorkflowOperationException)e.InnerException).SystemException.Message.Contains("Status:340"))
                {
                    new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID).SetErrorRenewingBlackListStatus();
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

                if (this.ca_ServiceWrapper.LastRetrieveException is WorkflowOperationException)
                {
                    throw this.ca_ServiceWrapper.LastRetrieveException;
                }
                else if (e is WorkflowOperationException)
                {
                    throw;
                }

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_REQUEST_FAILED.AddPar(""))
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
        { }
    }
}
