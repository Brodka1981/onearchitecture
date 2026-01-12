using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateServiceChangeStatus
    {
        public int ServiceID { get; set; }

        public SslCertificateServiceStatus Status { get; set; }

        public int CSR_ID { get; set; }

        public string CA_Certificate_ID { get; set; }

        public string Certificate_SerialNumber { get; set; }

        public string Certificate_Policy { get; set; }

        public DateTime? Certificate_ExpiresOnUtc { get; set; }

        public string ServiceDeliveryMessage { get; set; }

        public string UserIpAddress { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }

        public string @Operator { get; set; }
        public string Notes { get; set; }
    }
}
