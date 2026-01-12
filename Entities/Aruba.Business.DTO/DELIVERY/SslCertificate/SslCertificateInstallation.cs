using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateInstallation
    {
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }

        public int ServiceID { get; set; }
        public string DomainName { get; set; }
        public string DomainName_Installing { get; set; }

        public string Note { get; set; }
        public string UserIns { get; set; }

        public SslCertificateInstallServiceHostingType HostingType { get; set; }
        public string ProvisioningIpAddress { get; set; }

        public int? IdDominio { get; set; }
        public int? IdDominioTerzoLivello { get; set; }
        public int? IdArticolo { get; set; }
        public string UserIpAddress { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }
        public bool IsRenew { get; set; }
        public bool SkipEmailNotification { get; set; }
        public bool SkipForceSsl { get; set; }
    }

    public class SslCertificateInstallationAsync : SslCertificateInstallation
    {
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }

        public int ServiceID_Installing { get; set; }
        public int CSR_ID { get; set; }

        public string Certificate_SerialNumber { get; set; }
    }

    public class SslCertificateInstallationSendMailAsync
    {
        public SslCertificateInstallationAsync SslCertificateInstallationAsync { get; set; }

        public DateTime? ExpiresOnUtc { get; set; }

        public List<string> ProvisionedItems { get; set; }
    }
}
