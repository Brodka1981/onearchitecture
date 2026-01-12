using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPInstallSslCertificateGeneration : OperationBase<SslCertificateGenerationAsync, SslCertificateInstallationsResult, NullWorkflowOperationValidator<SslCertificateGenerationAsync>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPInstallSslCertificateGeneration(SslCertificateGenerationAsync parameter) : base(parameter)
        { }

        public override void Run()
        {
            this.Result = new SslCertificateInstallationsResult();

            try
            {
                foreach (var installation in this.Parameter.Installations)
                {
                    this.Result.AddTiming(installation.DomainName);

                    try
                    {
                        var sslCertificateInstallation = new SslCertificateInstallation
                        {
                            CompanyCode = this.Parameter.CompanyCode,
                            CustomerCode = this.Parameter.CustomerCode,
                            ServiceID = this.Parameter.ServiceID,
                            DomainName = this.Parameter.DomainName,
                            DomainName_Installing = installation.DomainName,
                            HostingType = installation.HostingType,
                            Note = this.Parameter.Notes,
                            UserIns = this.Parameter.Notes,
                            IdDominio = Parameter.IdDominio,
                            IdDominioTerzoLivello = Parameter.IdDominioTerzoLivello,
                            IdArticolo = Parameter.IdArticolo,
                            UserIpAddress = Parameter.UserIpAddress,
                            Name = Parameter.Name,
                            Surname = Parameter.Surname,
                            CodiceFiscale = Parameter.CodiceFiscale,
                            PartitaIva = Parameter.PartitaIva,
                            Email = Parameter.Email,
                            SkipEmailNotification = installation.SkipEmailNotification,
                            SkipForceSsl = installation.SkipForceSsl,
                            ProvisioningIpAddress = installation.ProvisioningIpAddress
                        };

#if DEBUG

                        var msgRequest = GetMessageBrokerRequest(sslCertificateInstallation);
                        var wfResult = new WFInstallSslCertificate(msgRequest);
                        wfResult.Run();

                        if (wfResult.Result == null)
                            throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");
#else

                        var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                           "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificate",
                           sslCertificateInstallation);

                        if (wfResult == null)
                            throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                        if (!wfResult.Success)
                            throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");

#endif
                    }
                    catch (Exception ex)
                    {
                        this.Result.InstallServiceErrorsMessages.Add(
                            installation.DomainName, ex.ToString());
                    }
                    finally
                    {
                        this.Result.AddTiming(installation.DomainName);
                    }

                    
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_GENERATION_INSTALL_ASYNC_FAILED)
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