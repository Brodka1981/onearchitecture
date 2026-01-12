using Aruba.Business.DTO.Enums;
using System;


namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificatesRenovationSingle
    {
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }
        public string DomainName { get; set; }

        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }
        public int ServiceID { get; set; }
        public string CA_Certificate_ID { get; set; }
        public bool SkipEmailNotification { get; set; }
        public SslCertificateRenewal.Installation[] Installations { get; set; }

        public class Installation
        {
            public string DomainName { get; set; }
            public string DomainName_Installing { get; set; }
            public Nullable<int> IdDominio { get; set; }
            public Nullable<int> IdDominioTerzoLivello { get; set; }
            public Nullable<int> IdArticolo { get; set; }

            public SslCertificateInstallServiceHostingType HostingType { get; set; }
        }

        public string Notes { get; set; }
        public string UserIns { get; set; }
    }
}
