using System;
using System.Text.RegularExpressions;

using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;

using HostingWindows_DomainSNI = Aruba.ServiceReferences.HostingWindows_DomainSNI_ServiceReference;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPSetHttpsRedirect : OPSslCertificateBase<SetHttpsRedirect, bool, NullWorkflowOperationValidator<SetHttpsRedirect>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly HostingTypeRecognizer hostingTypeRecognizer;
        private readonly HostingWindows_Provisioning_ServiceWrapper hostingWindows_Provisioning_ServiceWrapper;
        private readonly HostingLinuxNew_Provisioning_ServiceWrapper hostingLinuxNew_Provisioning_ServiceWrapper;
        private readonly Basekit_Provisioning_ServiceWrapper basekit_Provisioning_ServiceWrapper;
        private readonly ArubaDrive_Provisioning_ServiceWrapper arubadrive_Provisioning_ServiceWrapper;

        public OPSetHttpsRedirect(SetHttpsRedirect parameter) : base(parameter)
        {
            var customIpAddress = 
                !string.IsNullOrEmpty(this.Parameter.ProvisioningIpAddress) ? 
                this.Parameter.ProvisioningIpAddress : null;

            var serviceManager = new ServiceManager();
            this.hostingTypeRecognizer = new HostingTypeRecognizer();
            this.hostingWindows_Provisioning_ServiceWrapper = new HostingWindows_Provisioning_ServiceWrapper(
                serviceManager.Get_ClientProxy_Factory<HostingWindows_DomainSNI.UtilitiesSoapChannel>(), 
                customIpAddress);

            this.hostingLinuxNew_Provisioning_ServiceWrapper = new HostingLinuxNew_Provisioning_ServiceWrapper();
            this.basekit_Provisioning_ServiceWrapper = new Basekit_Provisioning_ServiceWrapper();
            this.arubadrive_Provisioning_ServiceWrapper = new ArubaDrive_Provisioning_ServiceWrapper();
        }

        public override void Run()
        {
            try
            {
                switch (this.Parameter.HostingType)
                {
                    case SslCertificateInstallServiceHostingType.Epages: //Not sold anymore
                    case SslCertificateInstallServiceHostingType.Swite: //Handled directly by Swite
                    case SslCertificateInstallServiceHostingType.Redirect: // Handled by Redirect
                    case SslCertificateInstallServiceHostingType.Flazio: // Handled by Flazio
                    case SslCertificateInstallServiceHostingType.HostingCDN: // Handled by CDN
                        break;
                    case SslCertificateInstallServiceHostingType.BaseKit:
                        this.basekit_Provisioning_ServiceWrapper.EditSitesByDomain_Async(
                             this.Parameter.DomainName, (this.Parameter.Enabled ? "https" : "http")).Wait();
                        break;
                    case SslCertificateInstallServiceHostingType.LinuxNew:        
                        var domain = this.hostingLinuxNew_Provisioning_ServiceWrapper.GetDomain(this.Parameter.DomainName_Install).Result;
                        if (domain != null && ((bool)domain.ssl_redirect_status) != this.Parameter.Enabled) // false != false
                        {
                            domain.ssl_redirect_status.Value = this.Parameter.Enabled;
                            this.hostingLinuxNew_Provisioning_ServiceWrapper.EditDomain_Async(domain).Wait();
                        }
                        break;
                    case SslCertificateInstallServiceHostingType.Windows:
                        if (this.Parameter.Enabled)
                            this.hostingWindows_Provisioning_ServiceWrapper.SetRedirHttp2Https(this.Parameter.DomainName_Install);                       
                        else                    
                            this.hostingWindows_Provisioning_ServiceWrapper.RemoveRedirHttp2Https(this.Parameter.DomainName_Install);
                        break;
                    case SslCertificateInstallServiceHostingType.ArubaDrive:
                        var domainArubaDrive = this.arubadrive_Provisioning_ServiceWrapper.GetDomain(this.Parameter.DomainName_Install).Result;
                        if (domainArubaDrive != null && domainArubaDrive.ssl_redirect_status != this.Parameter.Enabled)
                        {
                            domainArubaDrive.ssl_redirect_status.Value = this.Parameter.Enabled;
                            this.arubadrive_Provisioning_ServiceWrapper.EditDomain_Async(domainArubaDrive).Wait();
                        }
                        break;
                    default:
                        throw new NotImplementedException("HostingType not implemeted: " + this.Parameter.HostingType);
                }
                this.Result = true;
            }
            catch (Exception e)
            {
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID_Install, e);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID_Install).SetErrorStatus();
                if (e is WorkflowOperationException)
                    throw;
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SET_HTTPS_REDIRECT_FAILED) {SystemException = e};
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}