using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFUninstallSslCertificateOnCustomServer : WorkflowBase<SslCertificateCustomUninstallation, SslCertificateUninstallationResult, NullWorkflowOperationValidator<SslCertificateCustomUninstallation>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFUninstallSslCertificateOnCustomServer(MessageBrokerRequest message) : base(message)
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
            
            steps.Add(new OPGetSslInstallationInfo(new SslInstallationInfo
            {
                DomainName = this.Parameter.DomainName,
                TargetIpAddress = this.Parameter.TargetIpAddress,
                HostingType = hostingTypeDestination                
            }));

            steps.Add(new OPMakeSslCertificateUnprovision(new SslCertificateUnprovisioning
            {
                DomainName = this.Parameter.DomainName,
                UnprovisioningIpAddress = this.Parameter.TargetIpAddress,
                HostingType = this.Parameter.HostingType == Business.DTO.Enums.SslCertificateInstallServiceHostingType.Unknown ? Business.DTO.Enums.SslCertificateInstallServiceHostingType.Windows : this.Parameter.HostingType
            }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    ((OPMakeSslCertificateUnprovision)operation).Parameter.DomainName = ((OPGetSslInstallationInfo)previousOperation).Result.CertificateService.DomainName;
                    ((OPMakeSslCertificateUnprovision)operation).Parameter.ServiceID_Uninstalling = ((OPGetSslInstallationInfo)previousOperation).Result.CertificateInstallation.ServiceID;
                    ((OPMakeSslCertificateUnprovision)operation).Parameter.DomainName_Uninstalling = ((OPGetSslInstallationInfo)previousOperation).Result.CertificateInstallation.DomainName;
                    break;
            }
        }

        public override SslCertificateUninstallationResult GetResult()
        {
            return new SslCertificateUninstallationResult { };
        }
    }
}
