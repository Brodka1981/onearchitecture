using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateUninstallation
    {
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }

        public int ServiceID { get; set; }
        public string DomainName { get; set; }
        public string DomainName_Uninstalling { get; set; }

        public SslCertificateInstallServiceHostingType HostingType { get; set; }

        public string UnprovisioningIpAddress { get; set; }

        public string Notes { get; set; }
        public string UserIns { get; set; }

        public string UserIpAddress { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }

        public bool SkipEmailNotification { get; set; }
    }

    public class SslCertificateUninstallationAsync : SslCertificateUninstallation
    {
        public int ServiceID_Uninstalling { get; set; }
    }

    public class SslCertificateUninstallationSendMailAsync
    {
        public SslCertificateUninstallationAsync SslCertificateUninstallationAsync { get; set; }

        public List<string> UnprovisionedItems { get; set; }
    }
}
