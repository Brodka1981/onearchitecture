using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Redirect.DAL;
using Aruba.ServiceReferences;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Diagnostics;
using HostingWindows_DomainSNI = Aruba.ServiceReferences.HostingWindows_DomainSNI_ServiceReference;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPMakeSslCertificateUnprovision : OPSslCertificateBase<SslCertificateUnprovisioning, SslCertificateUnprovisioningResult, NullWorkflowOperationValidator<SslCertificateUnprovisioning>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly HostingWindows_Provisioning_ServiceWrapper     hostingWindows_DomainSNI_ServiceWrapper;
        private readonly HostingLinux_Provisioning_ServiceWrapper       hostingLinux_Provisioning_ServiceWrapper;
        private readonly HostingLinuxNew_Provisioning_ServiceWrapper    hostingLinuxNew_Provisioning_ServiceWrapper;
        private readonly Basekit_Provisioning_ServiceWrapper            basekit_Provisioning_ServiceWrapper;
        private readonly Swite_Provisioning_ServiceWrapper              swite_Provisioning_ServiceWrapper;
        private readonly Epages_Provisioning_ServiceWrapper             epages_Provisioning_ServiceWrapper;
        private readonly ArubaDrive_Provisioning_ServiceWrapper         arubaDrive_Provisioning_ServiceWrapper;
        private readonly Redirect_ServiceWrapper                        redirect_ServiceWrapper;
        private readonly Flazio_Provisioning_ServiceWrapper             flazio_Provisioning_ServiceWrapper;
        private readonly HostingCDN_ServiceWrapper                      hostingCDN_ServiceWrapper;

        public Epages_Provisioning_ServiceWrapper EpagesWrapper
        {
            get { return epages_Provisioning_ServiceWrapper; }
        }


        public OPMakeSslCertificateUnprovision(SslCertificateUnprovisioning parameter)
            : base(parameter) 
        {
            var serviceManager = new ServiceManager();
            var customIpAddress = !string.IsNullOrEmpty(this.Parameter.UnprovisioningIpAddress) ? this.Parameter.UnprovisioningIpAddress : null;

            this.hostingWindows_DomainSNI_ServiceWrapper = new HostingWindows_Provisioning_ServiceWrapper(
               serviceManager.Get_ClientProxy_Factory<HostingWindows_DomainSNI.UtilitiesSoapChannel>(), customIpAddress);


            this.hostingLinux_Provisioning_ServiceWrapper = new HostingLinux_Provisioning_ServiceWrapper(customIpAddress);
            this.hostingLinuxNew_Provisioning_ServiceWrapper = new HostingLinuxNew_Provisioning_ServiceWrapper(customIpAddress);
            this.basekit_Provisioning_ServiceWrapper = new Basekit_Provisioning_ServiceWrapper();
            this.swite_Provisioning_ServiceWrapper = new Swite_Provisioning_ServiceWrapper();
            this.epages_Provisioning_ServiceWrapper = new ServiceWrapper.Epages_Provisioning_ServiceWrapper();
            this.arubaDrive_Provisioning_ServiceWrapper = new ArubaDrive_Provisioning_ServiceWrapper(customIpAddress);
            this.redirect_ServiceWrapper = new Redirect_ServiceWrapper();
            this.flazio_Provisioning_ServiceWrapper = new Flazio_Provisioning_ServiceWrapper();
            this.hostingCDN_ServiceWrapper = new HostingCDN_ServiceWrapper();
        }

        public override void Run()
        {
            
            try
            {
                // <SWHD-1691> verify SSL certificate
                var verified = true;
                if (!string.IsNullOrEmpty(Parameter.Certificate_SerialNumber))
                {
                    var sslCertificateProvisionVerification = new SslCertificateProvisionVerification()
                    {
                        ServiceID_Install = Parameter.ServiceID_Uninstalling,
                        DomainName_Install = Parameter.DomainName_Uninstalling,
                        DomainName = Parameter.DomainName,
                        HostingType = this.Parameter.HostingType,
                        Certificate_SerialNumber = Parameter.Certificate_SerialNumber
                    };

                    var opVerifySslCertificateProvision = 
                        new OPVerifySslCertificateProvision(sslCertificateProvisionVerification, 1);

                    try
                    {
                        opVerifySslCertificateProvision.Run();
                    }
                    catch (Exception) // ex
                    {
                        verified = false;
                        // ignore exception to continue other steps
                        //throw new NotImplementedException(ex.ToString());
                    }
                }
                // </SWHD-1691>

                if (verified) // <SWHD-1691> uninstall certificate only if it is verified
                {
                   
                    switch (this.Parameter.HostingType)
                    {
                        case SslCertificateInstallServiceHostingType.Windows:
                            this.hostingWindows_DomainSNI_ServiceWrapper.RemoveDomainSNI(this.Parameter.DomainName_Uninstalling);
                            break;
                        case SslCertificateInstallServiceHostingType.Linux:
                            var hostingLinux_MakeUnprovision_Task =
                                this.hostingLinux_Provisioning_ServiceWrapper.DeleteDomain_Async(this.Parameter.DomainName_Uninstalling);
                            hostingLinux_MakeUnprovision_Task.Wait();
                            break;
                        case SslCertificateInstallServiceHostingType.LinuxNew:
                            var hostingLinuxNew_MakeUnprovision_Task =
                                this.hostingLinuxNew_Provisioning_ServiceWrapper.DeleteDomain_Async(this.Parameter.DomainName_Uninstalling);
                            hostingLinuxNew_MakeUnprovision_Task.Wait();
                            break;
                        case SslCertificateInstallServiceHostingType.BaseKit:
                            var basekit_MakeUnprovision_Task = this.basekit_Provisioning_ServiceWrapper.DeleteDomain_Async(this.Parameter.DomainName_Uninstalling);
                            basekit_MakeUnprovision_Task.Wait();
                            break;
                        case SslCertificateInstallServiceHostingType.Swite:
                            var swite_MakeUnprovision_Task = this.swite_Provisioning_ServiceWrapper.DeleteDomain_Async(this.Parameter.DomainName_Uninstalling);
                            swite_MakeUnprovision_Task.Wait();
                            break;
                        case SslCertificateInstallServiceHostingType.Epages:
                            var epages_MakeUnprovision_Task = this.epages_Provisioning_ServiceWrapper.DeleteDomain_Async(this.Parameter.DomainName_Uninstalling);
                            epages_MakeUnprovision_Task.Wait();
                            break;
                        case SslCertificateInstallServiceHostingType.Flazio:
                            var flazio_MakeUnprovision_Task = this.flazio_Provisioning_ServiceWrapper.DeleteDomain_Async(this.Parameter.DomainName_Uninstalling);
                            flazio_MakeUnprovision_Task.Wait();
                            break;
                        case SslCertificateInstallServiceHostingType.ArubaDrive:
                            var arubaDrive_MakeUnprovisioning_Task = this.arubaDrive_Provisioning_ServiceWrapper.DeleteDomain_Async(this.Parameter.DomainName_Uninstalling);
                            arubaDrive_MakeUnprovisioning_Task.Wait();
                            break;
                        case SslCertificateInstallServiceHostingType.Redirect:
                            var redirectResponce = "";
                            var result = this.redirect_ServiceWrapper.Unprovisioning(this.Parameter.DomainName_Uninstalling);
                            // Update status
                            if (result && !this.redirect_ServiceWrapper.SslStatus(this.Parameter.DomainName_Uninstalling, out redirectResponce))
                                new ArubaRedirectDAL().UpdateSslStatusId(this.Parameter.DomainName_Uninstalling, Business.ReadModel.Enums.SslCertificateInstallServiceStatus.Unprovisioned);
                            else
                                new ArubaRedirectDAL().UpdateSslStatusId(this.Parameter.DomainName_Uninstalling, Business.ReadModel.Enums.SslCertificateInstallServiceStatus.UnprovisioningError);
                            break;
                        case SslCertificateInstallServiceHostingType.HostingCDN:
                            var cdnHosting = hostingCDN_ServiceWrapper.GetCDN(this.Parameter.DomainName_Uninstalling);
                            if (cdnHosting.ssl_enabled) // only in case of active SSL
                                hostingCDN_ServiceWrapper.DeleteSSL(this.Parameter.DomainName_Uninstalling);
                            break;
                        default:
                            throw new NotImplementedException("HostingType is not implemented: " + this.Parameter.HostingType.ToString());
                    }
                }

                this.Result = new SslCertificateUnprovisioningResult 
                {
                };
            }
            catch(WorkflowOperationException woe)
            {
                /* we have a custom unprovisioning server so do nothing on status on delivery db */
                if (string.IsNullOrEmpty(this.Parameter.UnprovisioningIpAddress))
                {
                    this.SetServiceDeliveryStatus(this.Parameter.ServiceID_Uninstalling, woe);
                    new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID_Uninstalling).SetErrorStatus();
                }
                throw;
            }
            catch (Exception e)
            {
                if (string.IsNullOrEmpty(this.Parameter.UnprovisioningIpAddress))
                {
                    this.SetServiceDeliveryStatus(this.Parameter.ServiceID_Uninstalling, e);
                    new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID_Uninstalling).SetErrorStatus();
                }
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_MAKE_SSL_CERTIFICATE_UNPROVISION_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}
