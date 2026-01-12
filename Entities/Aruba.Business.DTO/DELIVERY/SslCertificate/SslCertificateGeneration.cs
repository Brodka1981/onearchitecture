using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateGeneration
    {
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }

        public string DomainName { get; set; }

        public Installation[] Installations { get; set; }

        public string Notes { get; set; }
        public string UserIns { get; set; }

        public int? IdDominio { get; set; }
        public int? IdDominioTerzoLivello { get; set; }
        public int? IdArticolo { get; set; }
        public string UserIpAddress { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }

        public class Installation
        {
            public string ProvisioningIpAddress { get; set; }
            public string DomainName { get; set; }
            public SslCertificateInstallServiceHostingType HostingType { get; set; }
            public bool SkipEmailNotification { get; set; }

            public bool SkipForceSsl { get; set; }
        }
    }

    public class SslCertificateGenerationAsync : SslCertificateGeneration
    {
        public int ServiceID { get; set; }
    }
}
