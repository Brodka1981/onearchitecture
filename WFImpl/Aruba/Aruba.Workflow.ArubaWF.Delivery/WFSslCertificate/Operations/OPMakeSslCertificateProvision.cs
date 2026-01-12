using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Redirect.DAL;
using Aruba.ServiceReferences;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HostingWindows_DomainSNI = Aruba.ServiceReferences.HostingWindows_DomainSNI_ServiceReference;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPMakeSslCertificateProvision : OPSslCertificateBase<SslCertificateProvisioning, SslCertificateProvisioningResult, NullWorkflowOperationValidator<SslCertificateProvisioning>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly HostingWindows_Provisioning_ServiceWrapper     hostingWindows_DomainSNI_ServiceWrapper;
        private readonly HostingLinux_Provisioning_ServiceWrapper       hostingLinux_Provisioning_ServiceWrapper;
        private readonly HostingLinuxNew_Provisioning_ServiceWrapper    hostingLinuxNew_Provisioning_ServiceWrapper;
        private readonly Basekit_Provisioning_ServiceWrapper            basekit_Provisioning_ServiceWrapper;
        private readonly Swite_Provisioning_ServiceWrapper              swite_Provisioning_ServiceWrapper;
        private readonly Epages_Provisioning_ServiceWrapper             epages_Provisioning_ServiceWrapper;
        private readonly ArubaDrive_Provisioning_ServiceWrapper         arubadrive_Provisioning_ServiceWrapper;
        private readonly Flazio_Provisioning_ServiceWrapper             flazio_Provisioning_ServiceWrapper;
        private readonly Redirect_ServiceWrapper                        redirect_ServiceWrapper;
        private readonly HostingCDN_ServiceWrapper                      hostingCDN_ServiceWrapper;

        public Epages_Provisioning_ServiceWrapper EpagesWrapper
        {
            get { return epages_Provisioning_ServiceWrapper; }
        }

        public OPMakeSslCertificateProvision(SslCertificateProvisioning parameter)
            : base(parameter)
        {
            var serviceManager = new ServiceManager();
            var customIpAddress = !string.IsNullOrEmpty(this.Parameter.ProvisioningIpAddress) ? this.Parameter.ProvisioningIpAddress : null;

            this.hostingWindows_DomainSNI_ServiceWrapper = new HostingWindows_Provisioning_ServiceWrapper(
                serviceManager.Get_ClientProxy_Factory<HostingWindows_DomainSNI.UtilitiesSoapChannel>(), customIpAddress);

            this.hostingLinux_Provisioning_ServiceWrapper = new HostingLinux_Provisioning_ServiceWrapper(customIpAddress);
            this.hostingLinuxNew_Provisioning_ServiceWrapper = new HostingLinuxNew_Provisioning_ServiceWrapper(customIpAddress);
            this.basekit_Provisioning_ServiceWrapper = new Basekit_Provisioning_ServiceWrapper();
            this.swite_Provisioning_ServiceWrapper = new Swite_Provisioning_ServiceWrapper();
            this.epages_Provisioning_ServiceWrapper = new Epages_Provisioning_ServiceWrapper();
            this.arubadrive_Provisioning_ServiceWrapper = new ArubaDrive_Provisioning_ServiceWrapper(customIpAddress);
            this.flazio_Provisioning_ServiceWrapper = new Flazio_Provisioning_ServiceWrapper();
            this.redirect_ServiceWrapper = new Redirect_ServiceWrapper();
            this.hostingCDN_ServiceWrapper = new HostingCDN_ServiceWrapper();

        }

        public override void Run()
        {
            this.Result = new SslCertificateProvisioningResult();
            Stopwatch timer = WorkflowTimerManager.CreateTimer($"Provisioning - {this?.Parameter?.HostingType}", UserContext.UserContextUniqId, true);
            try
            {
                switch (this.Parameter.HostingType)
                {
                    case SslCertificateInstallServiceHostingType.Windows:
                        this.HostingWindows_MakeProvision();
                        break;
                    case SslCertificateInstallServiceHostingType.Linux:
                    case SslCertificateInstallServiceHostingType.LinuxNew:
                        this.HostingLinuxNew_MakeProvision_Async().Wait();
                        break;
                    case SslCertificateInstallServiceHostingType.BaseKit:
                        this.Basekit_MakeProvision_Async().Wait();
                        break;
                    case SslCertificateInstallServiceHostingType.Swite:
                        this.Swite_MakeProvision_Async().Wait();
                        break;
                    case SslCertificateInstallServiceHostingType.Epages:              
                        this.Epages_MakeProvision_Async().Wait();
                        break;
                    case SslCertificateInstallServiceHostingType.ArubaDrive:
                        this.ArubaDrive_MakeProvision_Async().Wait();
                        break;
                    case SslCertificateInstallServiceHostingType.Flazio:
                        this.Flazio_MakeProvision_Async().Wait();
                        break;
                    case SslCertificateInstallServiceHostingType.Redirect:
                        // Do SSL installation on REDIRECT
                        var sslCert = new SSLRobot.DAL.DAL().GetDomainAsync(this.Parameter.DomainName, this.Parameter.CSR_ID).Result;
                        var redirectResponce = "";
                        if (!this.redirect_ServiceWrapper.SslStatus(this.Parameter.DomainName_Installing, out redirectResponce)) // Check redirect SSL status if true SSL installed
                            this.redirect_ServiceWrapper.Provisioning(this.Parameter.DomainName_Installing, sslCert.CSR.private_encrypted_key,
                                sslCert.CSR.crt.pem, sslCert.CSR.password);
                        else
                            this.redirect_ServiceWrapper.Renew(this.Parameter.DomainName_Installing, sslCert.CSR.private_encrypted_key,
                                sslCert.CSR.crt.pem, sslCert.CSR.password);
                        // Update status
                        if (this.redirect_ServiceWrapper.SslStatus(this.Parameter.DomainName_Installing, out redirectResponce))
                            new ArubaRedirectDAL().UpdateSslStatusId(this.Parameter.DomainName_Installing, Business.ReadModel.Enums.SslCertificateInstallServiceStatus.Provisioned);
                        else
                            new ArubaRedirectDAL().UpdateSslStatusId(this.Parameter.DomainName_Installing, Business.ReadModel.Enums.SslCertificateInstallServiceStatus.ProvisioningError);
                        break;
                    case SslCertificateInstallServiceHostingType.HostingCDN:
                        var sslCertCDN = new SSLRobot.DAL.DAL().GetDomainAsync(this.Parameter.DomainName, this.Parameter.CSR_ID).Result;
                        var cdnHosting = hostingCDN_ServiceWrapper.GetCDN(this.Parameter.DomainName_Installing);
                        if (!cdnHosting.ssl_enabled && hostingCDN_ServiceWrapper.InstallSSL(this.Parameter.DomainName_Installing, sslCertCDN.CSR.private_encrypted_key,
                        sslCertCDN.CSR.crt.pem, sslCertCDN.CSR.password))
                            break;
                        hostingCDN_ServiceWrapper.UpdateSSL(this.Parameter.DomainName_Installing, sslCertCDN.CSR.private_encrypted_key,
                            sslCertCDN.CSR.crt.pem, sslCertCDN.CSR.password);
                        break;
                    default:
                        throw new NotImplementedException($"HostingType not implemented: {this.Parameter.HostingType.ToString()}");
                }
            }
            catch (Exception e)
            {
                if (string.IsNullOrEmpty(this.Parameter.ProvisioningIpAddress))
                {
                    this.SetServiceDeliveryStatus(this.Parameter.ServiceID_Install, e);         
                    new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID_Install).SetErrorStatus();
                }
                if (e is WorkflowOperationException)
                    throw;
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED, e);
            }
            finally
            {
                timer.Stop();
                // Insert renew log in case of renewing
                if(WorkflowTimerManager.GetStatistics(UserContext.UserContextUniqId).Any(a => a.Contains("Renewal_Async")))
                {
                    try
                    {
                        var statistic = WorkflowTimerManager.GetStatistics(UserContext.UserContextUniqId);
                        var domainName = WorkflowTimerManager.GetDomainName(UserContext.UserContextUniqId);
                        WorkflowTimerManager.MarkAsInserted(UserContext.UserContextUniqId);
                        var _xml = $"<root>{Environment.NewLine}" + string.Join("", statistic.Select(i => $"<item>{i}</item>{Environment.NewLine}")) + $"{Environment.NewLine}</root>";
                        new DELIVERY_ModelInterface(UserContext).SslInsertRenewLog(UserContext.UserContextUniqId, null, 
                            DateTime.Now, null, domainName, null, null, true, null, _xml, false, "", "<RenewTimerCheckForWF/>");
                    }
                    catch { }
                }
            }
        }

        private void HostingWindows_MakeProvision()
        {
            this.Result.Messages.Add(new SslCertificateProvisioningMessage() { Type = SslCertificateProvisioningMessageType.INFO, Message = "HostingWindows_MakeProvision start " });

            var cleanPfx = Convert.FromBase64String(this.Parameter.Certificate_PFX);
            this.hostingWindows_DomainSNI_ServiceWrapper.SetDomainSNI
            (
                this.Parameter.DomainName_Installing, cleanPfx, this.Parameter.Certificate_PFX_EXPORT_PASSWORD
            );
        }

        private Task HostingLinuxNew_MakeProvision_Async()
        {
            this.Result.Messages.Add(new SslCertificateProvisioningMessage() { Type = SslCertificateProvisioningMessageType.INFO, 
                Message = string.Format("HostingLinuxNew_MakeProvision_Async start (isRenew:{0})", this.Parameter.IsRenew) });
            var csr = new Operations.SSLRobot().GetCSR_Async(this.Parameter.DomainName, this.Parameter.CSR_ID).Result;

            var domain = this.hostingLinuxNew_Provisioning_ServiceWrapper.GetDomain(this.Parameter.DomainName_Installing).Result;
            // Check if ssl is already installed do update for already installed
            if ((domain != null && (bool)domain.ssl_status))
                return this.hostingLinuxNew_Provisioning_ServiceWrapper.UpdateDomain_Async(this.Parameter, csr);
            else
                return this.hostingLinuxNew_Provisioning_ServiceWrapper.DeployDomain_Async(this.Parameter, csr);
            
        }

        private Task Basekit_MakeProvision_Async()
        {
            this.Result.Messages.Add(new SslCertificateProvisioningMessage()
            {
                Type = SslCertificateProvisioningMessageType.INFO, 
                Message = "Basekit_MakeProvision_Async start "
            });
            var csr = new Operations.SSLRobot().GetCSR_Async(Parameter.DomainName, Parameter.CSR_ID).Result;
            return basekit_Provisioning_ServiceWrapper.DeployDomain_Async(
                 Parameter.DomainName_Installing, csr.private_encrypted_key, 
                 Parameter.Certificate_PEM,csr.password);
        }

        private Task ArubaDrive_MakeProvision_Async()
        {
            this.Result.Messages.Add(new SslCertificateProvisioningMessage() 
            {
                Type = SslCertificateProvisioningMessageType.INFO, 
                Message = "ArubaDrive_MakeProvision_Async start "
            });
            var csr = new Operations.SSLRobot().GetCSR_Async(this.Parameter.DomainName, this.Parameter.CSR_ID).Result;
            var domain = this.arubadrive_Provisioning_ServiceWrapper.GetDomain(this.Parameter.DomainName_Installing).Result;
            return (domain != null && (bool)domain.ssl_status) ?
                 this.arubadrive_Provisioning_ServiceWrapper.UpdateDomain_Async(this.Parameter, csr):
                 this.arubadrive_Provisioning_ServiceWrapper.DeployDomain_Async(this.Parameter, csr);
        }

        private Task Flazio_MakeProvision_Async()
        {
            this.Result.Messages.Add(new SslCertificateProvisioningMessage()
            {
                Type = SslCertificateProvisioningMessageType.INFO,
                Message = "Flazio_MakeProvision_Async start "
            });

            var csr = new Operations.SSLRobot().GetCSR_Async(this.Parameter.DomainName, this.Parameter.CSR_ID).Result;
            
            return this.flazio_Provisioning_ServiceWrapper.DeployDomain_Async(this.Parameter.DomainName_Installing,
                this.Parameter.Certificate_PEM,  csr.password, csr.private_encrypted_key);
        }

        private Task Swite_MakeProvision_Async()
        {
            this.Result.Messages.Add(new SslCertificateProvisioningMessage() 
            {
                Type = SslCertificateProvisioningMessageType.INFO,
                Message = "Swite_MakeProvision_Async start "
            });
            var csr = new Operations.SSLRobot().GetCSR_Async(this.Parameter.DomainName, this.Parameter.CSR_ID).Result;
            return this.swite_Provisioning_ServiceWrapper.DeployDomain_Async(this.Parameter.DomainName_Installing, 
                csr.private_encrypted_key, this.Parameter.Certificate_PEM, csr.password);
        }

        private Task Epages_MakeProvision_Async()
        {
            this.Result.Messages.Add(new SslCertificateProvisioningMessage() 
            {
                Type = SslCertificateProvisioningMessageType.INFO, 
                Message = "Epages_MakeProvision_Async start " 
            });
            var csr = new Operations.SSLRobot().GetCSR_Async(this.Parameter.DomainName, this.Parameter.CSR_ID).Result;
            return this.epages_Provisioning_ServiceWrapper.DeployDomain_Async(
                 this.Parameter.DomainName_Installing, this.Parameter.Certificate_PEM ,csr.password, csr.private_encrypted_key);
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}