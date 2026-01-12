using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPUninstallSslCertificate : OperationBase<SslCertificateUninstallationAsync, bool, NullWorkflowOperationValidator<SslCertificateUninstallationAsync>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUninstallSslCertificate(SslCertificateUninstallationAsync parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {

#if DEBUG
                var msgRequest = GetMessageBrokerRequest(this.Parameter);
                var wfResult = new WFUninstallSslCertificateAsync(msgRequest);
                wfResult.Run();

                if (wfResult.Result == null)
                    throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

#else
                var wfResult  = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                    "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFUninstallSslCertificateAsync",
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
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_UNINSTALL_SSL_CERTIFICATE_FAILED)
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