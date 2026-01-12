using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Linq;
using System.Net;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPGetSslCertificateInstallServiceHostingType 
        : OperationBase<GetSslCertificateInstallServiceHostingType, GetSslCertificateInstallServiceHostingTypeResult,
            NullWorkflowOperationValidator<GetSslCertificateInstallServiceHostingType>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPGetSslCertificateInstallServiceHostingType(GetSslCertificateInstallServiceHostingType parameter) 
            : base(parameter) { }

        public override void Run()
        {
            string provisioningIpAddress = default(string);
            string provisioningIpAddress_2 = null;
            SslCertificateInstallServiceHostingType hostingType = SslCertificateInstallServiceHostingType.Unknown;
            var recognizer = new HostingTypeRecognizer();
            var timer = WorkflowTimerManager.CreateTimer($"OPGetSslCertificateInstallServiceHostingType", UserContext.UserContextUniqId, true);
            WorkflowTimerManager.SetDomainName(UserContext.UserContextUniqId, this?.Parameter?.DomainName_Install ?? this?.Parameter?.DomainName);
            try
            {
                switch(this?.Parameter?.HostingType)
                {
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.ArubaDrive: 
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.Redirect:
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.HostingCDN:
                        // Cast by name
                        hostingType = (SslCertificateInstallServiceHostingType)Enum.Parse(typeof(SslCertificateInstallServiceHostingType), this?.Parameter?.HostingType.ToString());
                        provisioningIpAddress = this.Parameter.ProvisioningDomainIP;
                    break;
                    default:
                        hostingType = (SslCertificateInstallServiceHostingType)recognizer.GetSslCertificateInstallServiceHostingType(
                                this.Parameter.DomainName, this.Parameter.DomainName_Install,
                                this.Parameter.HostingType);
                        break;
                }
                
                switch (this.Parameter.HostingType)
                {
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.Windows:
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.Linux:
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.LinuxNew:
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.ArubaDrive:
                        try
                        {
                            // check for ArubaDrive Third Level as only 3L gets ProvisioningDomainIP as input for ArubaDRIVE
                            if (this.Parameter.HostingType == Business.DTO.Enums.SslCertificateInstallServiceHostingType.ArubaDrive
                                && (!string.IsNullOrEmpty(this?.Parameter?.ProvisioningDomainIP) || !string.IsNullOrEmpty(this?.Parameter?.UnprovisioningIpAddress)))
                                provisioningIpAddress_2 = !string.IsNullOrEmpty(this?.Parameter?.ProvisioningDomainIP)
                                    ? this?.Parameter?.ProvisioningDomainIP : this?.Parameter?.UnprovisioningIpAddress;
                            else
                                provisioningIpAddress_2 = recognizer.GetHostedDomainIpAddress(this.Parameter.DomainName_Install);
                        }
                        catch (Exception testEx)
                        {
                            provisioningIpAddress_2 = testEx.ToString();
                        }
                        break;
                }
            
                this.Result = new GetSslCertificateInstallServiceHostingTypeResult
                {
                    DomainName_Install = this.Parameter.DomainName_Install,
                    HostingType = hostingType,
                };
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_INSTALL_SERVICE_GET_HOSTING_TYPE_FAILED,
                    e.Message + $"\r\nPARAMETERS: HostingType: [{hostingType}]  " +
                    $"provisioningIpAddress: [{provisioningIpAddress}] " +
                    $"provisioningIpAddress_2: [{provisioningIpAddress_2}] " +
                    $"this.Parameter.ProvisioningDomainIP [{this?.Parameter?.ProvisioningDomainIP ?? ""}]" +
                    $"HostingTypeRecognizer error: [{(recognizer?.LastError?.Message ?? "")}]")
                { SystemException = e  };
            }
            finally
            {
                if(timer != null)
                    timer.Stop();
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}