using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPInstallSslCertificate : OperationBase<SslCertificateInstallationAsync, bool, NullWorkflowOperationValidator<SslCertificateInstallationAsync>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPInstallSslCertificate(SslCertificateInstallationAsync parameter) : base(parameter)
        { }

        public override void Run()
        {
            try
            {
                this.ParentWorkflow.Message.ReferenceValue = this.Parameter.DomainName_Installing;
#if DEBUG

                var msgRequest = GetMessageBrokerRequest(this.Parameter);
                var wf = new WFInstallSslCertificateAsync(msgRequest);
                wf.Run();

                if (wf.Result == null)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

#else
                this.ParentWorkflow.Message.ReferenceValue = this.Parameter.DomainName_Installing;

                var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                    "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificateAsync",
                    this.Parameter);

                if (wfResult == null)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                if (!wfResult.Success)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");
#endif
                this.Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_INSTALL_SSL_CERTIFICATE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public MessageBrokerRequest GetMessageBrokerRequest<T>(T par, string companyCode = null, string userName = null)
        {
            if (string.IsNullOrEmpty(companyCode))
                companyCode = ConfigurationManager.AppSettings.Get("DefaultCompanyCode"); ;
            if (string.IsNullOrEmpty(userName))
                userName = ConfigurationManager.AppSettings.Get("DefaultLogin");
            var messageBrokerRequest = new MessageBrokerRequest();
            messageBrokerRequest.UserContext = GetUserContext(companyCode, userName);
            messageBrokerRequest.AddWorkflowParameter(par);

            messageBrokerRequest.ClientIP = "127.0.0.1";
            messageBrokerRequest.AppName = "Unit Test";
            messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
            messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
            messageBrokerRequest.Version = "0.1.23";

            return messageBrokerRequest;
        }

        public UserContext GetUserContext(string companyCode, string userName)
        {
            return ModelInterfaceBase.GetUserContext(companyCode, userName);
        }
    }
}