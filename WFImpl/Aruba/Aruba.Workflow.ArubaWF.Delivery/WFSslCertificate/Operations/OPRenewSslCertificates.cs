using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class OPRenewSslCertificates : OperationBase<SslCertificatesRenovation, SslCertificatesRenovationResult, NullWorkflowOperationValidator<SslCertificatesRenovation>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly DELIVERY_ModelInterface _delivery_ModelInterface;
        private readonly ServiceWrapper.HostingTypeRecognizer _hostingTypeRecognizer;

        public OPRenewSslCertificates(SslCertificatesRenovation parameter)
            : base(parameter)
        {
            this.Result = new SslCertificatesRenovationResult();
            _delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            _hostingTypeRecognizer = new ServiceWrapper.HostingTypeRecognizer();
        }

        public override void Run()
        {
            try
            { 
                var technorailDAL = new ArubaTechnorailDAL();
                var deliveryModel = new DELIVERY_ReadModelInterface(UserContext);

                /* Get all Expiring certificate in next 7 days (lesser than 8 days or 192 HH) */
                var expiringCerts = deliveryModel.GetExpiringSslCertificateServices(new GetExpiringSslCertificateServicesQuery
                {
                    ExpireBeforeHours = Convert.ToInt32(ConfigurationManager.AppSettings["SslCertificate_Renew_ExpireBeforeHours"]),
                });

                this.Result.ServiceCount = expiringCerts.SslCertificateServices.Count();

#if DEBUG
                // Manual Renewal for testing purposes
                expiringCerts.SslCertificateServices = new GetExpiringSslCertificateServicesResult.ExpiringSslCertificateServices[1];
                expiringCerts.SslCertificateServices[0] = new GetExpiringSslCertificateServicesResult.ExpiringSslCertificateServices()
                {
                    CompanyCode = "ARUBA",
                    ServiceID = 2229547,// Last service id 
                    CustomerCode = "10844486",// Anagrafica
                    DomainName = "foxlinux07252025.com",
                    Installations = new GetExpiringSslCertificateServicesResult.ExpiringSslCertificateServices.Installation[0]
                };

#endif

                /// Get redirect for every domain inside and subdomains as well
                foreach (var itemCert in expiringCerts.SslCertificateServices)
                {
#if DEBUG

                    var request = new EnqueueSslCertificatesRenovation()
                    {
                        ProcessId = this.Result.ProcessId,
                        CompanyCode = itemCert.CompanyCode,
                        DomainName = itemCert.DomainName,
                        ServiceID = itemCert.ServiceID,
                        SkipCustomerEmailNotification = this.Parameter.SkipCustomerEmailNotification,
                        SkipUpdateExpireDate = this.Parameter.SkipUpdateExpireDate,
                        UserIns = this.Parameter.UserIns,
                        TipoRinnovo = "AUTOMATICO"
                    };

                    var msgRequest = GetMessageBrokerRequest(request);
                    var wfResult = new WFEnqueueSslCertificatesRenovation(msgRequest);
                    wfResult.Run();

                    if (wfResult.Result == null)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

#else

                    var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                        "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFEnqueueSslCertificatesRenovation",
                        new EnqueueSslCertificatesRenovation()
                        {
                            ProcessId = this.Result.ProcessId,
                            CompanyCode = itemCert.CompanyCode,
                            DomainName = itemCert.DomainName,
                            ServiceID = itemCert.ServiceID,
                            SkipCustomerEmailNotification = this.Parameter.SkipCustomerEmailNotification,
                            SkipUpdateExpireDate = this.Parameter.SkipUpdateExpireDate,
                            UserIns = this.Parameter.UserIns,
                            TipoRinnovo = "AUTOMATICO"
                        });

                    if (wfResult == null)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                    if (!wfResult.Success)
                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");
#endif
                }
            }
            catch (Exception e)
            {
                this.Result.ErrorMessage = e.ToString();

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATES_RENEW_FAILED)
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
