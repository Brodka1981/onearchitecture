using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateInstallServiceChangeStatus
    {
        public int ServiceID_Install { get; set; }         

        public SslCertificateInstallServiceStatus Status { get; set; }

        public string ServiceDeliveryMessage { get; set; }

        public int? IdDominio { get; set; }
        public int? IdDominioTerzoLivello { get; set; }
        public int? IdArticolo { get; set; }

        public string UserIpAddress { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }

        public string Operator { get; set; }
        public string Notes { get; set; }
    }
}
