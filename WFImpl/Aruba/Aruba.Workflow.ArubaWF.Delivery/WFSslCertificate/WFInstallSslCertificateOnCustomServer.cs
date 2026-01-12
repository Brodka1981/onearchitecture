using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFInstallSslCertificateOnCustomServer : WorkflowBase<SslCertificateCustomInstallation, SslCertificateInstallationResult, NullWorkflowOperationValidator<SslCertificateCustomInstallation>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public WFInstallSslCertificateOnCustomServer(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var hostingTypeDestination = Business.ReadModel.Enums.SslCertificateInstallServiceHostingType.Windows;

            switch (this.Parameter.HostingType)
            {
                case Business.DTO.Enums.SslCertificateInstallServiceHostingType.Linux:
                    hostingTypeDestination = Business.ReadModel.Enums.SslCertificateInstallServiceHostingType.Linux;
                    break;
                case Business.DTO.Enums.SslCertificateInstallServiceHostingType.LinuxNew:
                    hostingTypeDestination = Business.ReadModel.Enums.SslCertificateInstallServiceHostingType.LinuxNew;
                    break;
                case Business.DTO.Enums.SslCertificateInstallServiceHostingType.ArubaDrive:
                    hostingTypeDestination = Business.ReadModel.Enums.SslCertificateInstallServiceHostingType.ArubaDrive;
                    break;
                case Business.DTO.Enums.SslCertificateInstallServiceHostingType.Redirect:
                    hostingTypeDestination = Business.ReadModel.Enums.SslCertificateInstallServiceHostingType.Redirect; 
                    break;
                case Business.DTO.Enums.SslCertificateInstallServiceHostingType.HostingCDN:
                    hostingTypeDestination = Business.ReadModel.Enums.SslCertificateInstallServiceHostingType.HostingCDN;
                    break;
            }

            steps.Add(new OPGetSslInstallationInfo(new SslInstallationInfo {
                DomainName = this.Parameter.DomainName,
                TargetIpAddress = this.Parameter.TargetIpAddress,
                HostingType = hostingTypeDestination
            }));

            steps.Add(new OPGetSslCertificateStored(new SslCertificateStoredQuery
            {}));

            steps.Add(new OPMakeSslCertificateProvision(new SslCertificateProvisioning
            {
                HostingType = this.Parameter.HostingType == Business.DTO.Enums.SslCertificateInstallServiceHostingType.Unknown ? Business.DTO.Enums.SslCertificateInstallServiceHostingType.Windows : this.Parameter.HostingType,
                ProvisioningIpAddress = this.Parameter.TargetIpAddress
            }));

            return steps;
        }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    ((OPGetSslCertificateStored)operation).Parameter.CSR_ID = ((OPGetSslInstallationInfo)previousOperation).Result.CertificateService.CSR_ID.ToInt();
                    ((OPGetSslCertificateStored)operation).Parameter.DomainName = ((OPGetSslInstallationInfo)previousOperation).Result.CertificateService.DomainName;
                    ((OPGetSslCertificateStored)operation).Parameter.ServiceID_Install = ((OPGetSslInstallationInfo)previousOperation).Result.CertificateInstallation.ServiceID;
                    break;
                case 3:
                    var opMakeSslCertificateProvision = operation as OPMakeSslCertificateProvision;
                    var opGetSslCertificateStored = previousOperation as OPGetSslCertificateStored;

                    opMakeSslCertificateProvision.Parameter.Certificate_PEM = opGetSslCertificateStored.Result.Certificate_PEM;
                    opMakeSslCertificateProvision.Parameter.Certificate_PFX = opGetSslCertificateStored.Result.Certificate_PFX;
                    opMakeSslCertificateProvision.Parameter.Certificate_PFX_EXPORT_PASSWORD = opGetSslCertificateStored.Result.Certificate_PFX_EXPORT_PASSWORD;

                    opMakeSslCertificateProvision.Parameter.DomainName_Installing = GetStepOperation<OPGetSslInstallationInfo>().Result.CertificateInstallation.DomainName;
                    opMakeSslCertificateProvision.Parameter.CSR_ID = opGetSslCertificateStored.Parameter.CSR_ID;
                    opMakeSslCertificateProvision.Parameter.ServiceID_Install = opGetSslCertificateStored.Parameter.ServiceID_Install;
                    opMakeSslCertificateProvision.Parameter.DomainName = this.Parameter.DomainName;

                    break;
            }
        }

        public override SslCertificateInstallationResult GetResult()
        {
            return new SslCertificateInstallationResult { };
        }

        public override void Validate()
        { }
    }
}
