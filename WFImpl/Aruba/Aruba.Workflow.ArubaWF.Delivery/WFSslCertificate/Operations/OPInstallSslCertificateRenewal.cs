using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Collections.ObjectModel;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPInstallSslCertificateRenewal : OPSslCertificateBase<SslCertificateRenewalInstall, SslCertificateInstallationsResult, NullWorkflowOperationValidator<SslCertificateRenewalInstall>>
    {
        private bool _canretry = true;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return _canretry; } }

        public OPInstallSslCertificateRenewal(SslCertificateRenewalInstall parameter) : base(parameter)
        { 
        }

        public override void Run()
        {
            this.Result = new SslCertificateInstallationsResult();

            try
            { 
                /* Set renewed certificate to NotRenew */
                var delivery_ModelInterface = new Aruba.Interfaces.Model.DELIVERY_ModelInterface(UserContext);

                delivery_ModelInterface.SetSslCertificateServicesNotRenew(this.Parameter.SslCertificateRenewalAsync.ServiceID, true);

                if (this.Parameter.SslCertificateRenewalAsync.Installations != null)
                {
                    foreach (var installation in this.Parameter.SslCertificateRenewalAsync.Installations)
                    {
                        this.Result.AddTiming(installation.DomainName);

                        try
                        {
                            var sslCertificateInstallation = new SslCertificateInstallation
                            {
                                CompanyCode = this.Parameter.SslCertificateRenewalAsync.CompanyCode,
                                CustomerCode = this.Parameter.SslCertificateRenewalAsync.CustomerCode,
                                ServiceID = this.Parameter.ServiceID_Renewed,
                                DomainName = this.Parameter.SslCertificateRenewalAsync.DomainName,
                                DomainName_Installing = installation.DomainName_Installing,
                                HostingType = installation.HostingType,
                                Note = this.Parameter.SslCertificateRenewalAsync.Notes,
                                UserIns = this.Parameter.SslCertificateRenewalAsync.UserIns,
                                CodiceFiscale = this.Parameter.SslCertificateRenewalAsync.CodiceFiscale,
                                Email = this.Parameter.SslCertificateRenewalAsync.Email,
                                IdArticolo = installation.IdArticolo,
                                IdDominio = installation.IdDominio,
                                IdDominioTerzoLivello = installation.IdDominioTerzoLivello,
                                Name = this.Parameter.SslCertificateRenewalAsync.Name,
                                Surname = this.Parameter.SslCertificateRenewalAsync.Surname,
                                PartitaIva = this.Parameter.SslCertificateRenewalAsync.PartitaIva,
                                IsRenew = true,
                                SkipEmailNotification = Parameter.SslCertificateRenewalAsync.SkipEmailNotification
                            };

#if DEBUG
                            var msgRequest = GetMessageBrokerRequest(sslCertificateInstallation);
                            var wfResult = new WFInstallSslCertificate(msgRequest);
                            wfResult.Run();

                            if (wfResult.Result == null)
                                throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");
#else


                            var wfResult =  ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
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
            }
            catch (Exception e)
            {
                if (e is WorkflowOperationException)
                {
                    throw;
                }

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_RENEW_INSTALL_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new System.NotImplementedException();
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
