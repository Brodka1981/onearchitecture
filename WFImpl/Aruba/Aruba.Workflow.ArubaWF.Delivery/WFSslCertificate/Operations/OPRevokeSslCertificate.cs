using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Xml.Linq;
using System.Linq;
using Aruba.Interfaces.Common;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPRevokeSslCertificate : OperationBase<SslCertificateRevocation, bool, NullWorkflowOperationValidator<SslCertificateRevocation>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }


        public SslCertificateServicesResult SslCertificateServicesResult;
        private DELIVERY_ReadModelInterface delivery_ReadModelInterface;

        public OPRevokeSslCertificate(SslCertificateRevocation parameter) : base(parameter)
        {
            this.delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            this.SslCertificateServicesResult = this.delivery_ReadModelInterface
                .GetSslCertificateService(this.Parameter.ServiceID);
        }

        public override void Run()
        {
            try
            {
                var sslCertificateInstallServicesResult_Enumerable = this.delivery_ReadModelInterface
                  .GetSslCertificateInstallServices(null, null, null, this.SslCertificateServicesResult.ServiceID)
                  .Where(s => s.SslCertificateInstallServiceStatusID == (int)SslCertificateInstallServiceStatus.Provisioned);

                if (sslCertificateInstallServicesResult_Enumerable?.Count() == 0)
                {
#if DEBUG
                    var SslCertificateRevocation = new SslCertificateRevocationAsync
                    {
                        CompanyCode = this.Parameter.CompanyCode,
                        CustomerCode = this.Parameter.CustomerCode,
                        ServiceID = this.SslCertificateServicesResult.ServiceID,
                        DomainName = this.SslCertificateServicesResult.DomainName,
                        CA_Certificate_ID = this.SslCertificateServicesResult.CA_Certificate_ID,
                        Notes = this.Parameter.Notes,
                        UserIns = this.Parameter.UserIns,
                        ExpiresOnUtc = this.SslCertificateServicesResult.ExpiresOnUtc,
                        SkipEmailNotification = Parameter.SkipEmailNotification,
                    };
                    var msgRequest = GetMessageBrokerRequest(SslCertificateRevocation);
                    var wfResult = new WFRevokeSslCertificateAsync(msgRequest);
                    wfResult.Run();

#else

                    var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                       "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRevokeSslCertificateAsync",
                        new SslCertificateRevocationAsync
                        {
                            CompanyCode = this.Parameter.CompanyCode,
                            CustomerCode = this.Parameter.CustomerCode,
                            ServiceID = this.SslCertificateServicesResult.ServiceID,
                            DomainName = this.SslCertificateServicesResult.DomainName,
                            CA_Certificate_ID = this.SslCertificateServicesResult.CA_Certificate_ID,
                            Notes = this.Parameter.Notes,
                            UserIns = this.Parameter.UserIns,
                            ExpiresOnUtc = this.SslCertificateServicesResult.ExpiresOnUtc,
                            SkipEmailNotification = Parameter.SkipEmailNotification,
                        });

                    if (wfResult == null)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                    if (!wfResult.Success)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");

                    this.Result = true;

#endif
                }
                else
                {
                    foreach (var sslCertificateInstallServices in sslCertificateInstallServicesResult_Enumerable)
                    {
                        var sslCertificateUninstallation = new SslCertificateUninstallation
                        {
                            CompanyCode = this.Parameter.CompanyCode,
                            CustomerCode = this.Parameter.CustomerCode,
                            DomainName = this.SslCertificateServicesResult.DomainName,
                            DomainName_Uninstalling = sslCertificateInstallServices.DomainName,
                            HostingType = (SslCertificateInstallServiceHostingType)
                               sslCertificateInstallServices.SslCertificateInstallServiceHostingTypeID,
                            ServiceID = SslCertificateServicesResult.ServiceID,
                            Notes = this.Parameter.Notes,
                            UserIns = this.Parameter.UserIns,
                            UserIpAddress = Parameter.UserIpAddress,
                            Name = Parameter.Name,
                            Surname = Parameter.Surname,
                            CodiceFiscale = Parameter.CodiceFiscale,
                            PartitaIva = Parameter.PartitaIva,
                            Email = Parameter.Email,
                            SkipEmailNotification = this.Parameter.SkipEmailNotification
                        };

#if DEBUG
                        var msgRequest = GetMessageBrokerRequest(sslCertificateUninstallation);
                        var wfResult = new WFUninstallSslCertificate(msgRequest);
                        wfResult.Run();

#else
                        ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                            "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFUninstallSslCertificate",
                             sslCertificateUninstallation);
#endif
                    }
                    var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                    delivery_ModelInterface.AddSslDomainsToRevoke(this.Parameter.DomainName,
                         (int)SslCertificateServiceStatus.Revoking, false, this.Parameter.SkipEmailNotification, 
                         this.Parameter.Notes ?? string.Empty, this.Parameter.UserIns ?? string.Empty);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_REVOKE_SSL_CERTIFICATE_FAILED)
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