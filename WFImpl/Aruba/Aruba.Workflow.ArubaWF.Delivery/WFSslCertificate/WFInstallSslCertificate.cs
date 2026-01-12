using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFInstallSslCertificate 
        : WorkflowBase<SslCertificateInstallation, SslCertificateInstallationResult, WFInstallSslCertificateValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public SslCertificateServicesResult SslCertificateServicesResult
        {
            get
            {
                if (_SslCertificateServicesResult == null)
                {
                    var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                    _SslCertificateServicesResult = delivery_ReadModelInterface
                      .GetSslCertificateService(this.Parameter.ServiceID);
                }
                return _SslCertificateServicesResult;
            }
        }
        private SslCertificateServicesResult _SslCertificateServicesResult;

        public WFInstallSslCertificate(MessageBrokerRequest message)
            : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {          
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPGetSslCertificateInstallServiceHostingType(new GetSslCertificateInstallServiceHostingType
            {
                DomainName = this.Parameter.DomainName,
                DomainName_Install = this.Parameter.DomainName_Installing,
                HostingType = this.Parameter.HostingType,
                ProvisioningDomainIP = this.Parameter.ProvisioningIpAddress,
                UnprovisioningIpAddress = this.Parameter.ProvisioningIpAddress
            }));
            
            steps.Add(new OPSetSslCertificateInstallServiceActivating(new SslCertificateInstallServiceActivating
            {
                ServiceID = this.Parameter.ServiceID,
                DomainName_Installing = this.Parameter.DomainName_Installing,
                CompanyID = this.SslCertificateServicesResult.CompanyID,
                CustomerID = this.SslCertificateServicesResult.CustomerID,
                IdDominioTerzoLivello = Parameter.IdDominioTerzoLivello,
                IdDominio = Parameter.IdDominio,
                IdArticolo = Parameter.IdArticolo,
                UserIpAddress = Parameter.UserIpAddress,              
                Name = Parameter.Name,
                Surname = Parameter.Surname,
                CodiceFiscale = Parameter.CodiceFiscale,
                PartitaIva = Parameter.PartitaIva,
                Email = Parameter.Email,
                UserIns = Parameter.UserIns,
                HostingType = Parameter.HostingType,
            }));

            if (this.SslCertificateServicesResult.CSR_ID == null)
            {
                throw new ArgumentException("CSR_ID is null");
            }

            steps.Add(new OPInstallSslCertificate(new SslCertificateInstallationAsync
            {
                CompanyCode = this.Parameter.CompanyCode,
                CustomerCode = this.Parameter.CustomerCode,
                DomainName = this.Parameter.DomainName,
                DomainName_Installing = this.Parameter.DomainName_Installing,
                ServiceID = this.SslCertificateServicesResult.ServiceID,
                CSR_ID = this.SslCertificateServicesResult.CSR_ID.Value,
                Certificate_SerialNumber = this.SslCertificateServicesResult.Certificate_SerialNumber,
                UserIns = this.Parameter.UserIns,
                IsRenew = this.Parameter.IsRenew,
                SkipEmailNotification = this.Parameter.SkipEmailNotification,              
                SkipForceSsl = this.Parameter.SkipForceSsl,
                Note = this.Parameter.DomainName_Installing + " - " + this.Parameter.Note,
                ProvisioningIpAddress = this.Parameter.ProvisioningIpAddress  
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            var opSetSslCertificateInstallServiceActivating = operation as OPSetSslCertificateInstallServiceActivating;
            if (opSetSslCertificateInstallServiceActivating != null)
            {
                var opGetSslCertificateInstallServiceHostingType = GetStepOperation<OPGetSslCertificateInstallServiceHostingType>();
                //
                opSetSslCertificateInstallServiceActivating.Parameter.HostingType = opGetSslCertificateInstallServiceHostingType == null ||
                    opGetSslCertificateInstallServiceHostingType?.Result == null?
                    this.Parameter.HostingType : (SslCertificateInstallServiceHostingType)opGetSslCertificateInstallServiceHostingType?.Result?.HostingType;
                return;
            }

            var opInstallSslCertificate = operation as OPInstallSslCertificate;
            if (opInstallSslCertificate != null)
            {
                var opGetSslCertificateInstallServiceHostingType = GetStepOperation<OPGetSslCertificateInstallServiceHostingType>();
                opSetSslCertificateInstallServiceActivating = GetStepOperation<OPSetSslCertificateInstallServiceActivating>();
                //
                opInstallSslCertificate.Parameter.HostingType = opGetSslCertificateInstallServiceHostingType == null ||
                    opGetSslCertificateInstallServiceHostingType?.Result == null ?
                    this.Parameter.HostingType : (SslCertificateInstallServiceHostingType)opGetSslCertificateInstallServiceHostingType?.Result?.HostingType;

                opInstallSslCertificate.Parameter.ServiceID_Installing =
                    opSetSslCertificateInstallServiceActivating.Result.ServiceID_Install;

                return;
            }
        }

        public override SslCertificateInstallationResult GetResult()
        {
            return new SslCertificateInstallationResult() { };
        }
    }
}