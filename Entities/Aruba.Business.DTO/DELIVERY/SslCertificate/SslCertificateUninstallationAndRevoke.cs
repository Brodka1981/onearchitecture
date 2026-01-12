using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateUninstallationStatus
    {
        public Exception Exception { get; set; }
        public bool Success { get; set; }
    }
    public class SslCertificateUninstallationDomain
    {
        public string DomainName_Uninstalling { get; set; }
        public SslCertificateInstallServiceHostingType HostingType { get; set; }
    }

    public class SslCertificateUninstallationAndRevoke
    {
        //public int ServiceID { get; set; }
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }
        //public string CA_Certificate_ID { get; set; }
        //public string DomainName { get; set; }
        //public List<SslCertificateUninstallationDomain> DomainsToUninstall { get; set;}
        //public SslCertificateUninstallationAndRevoke()
        //{
        //    DomainsToUninstall = new List<SslCertificateUninstallationDomain>();
        //}

    }
}
