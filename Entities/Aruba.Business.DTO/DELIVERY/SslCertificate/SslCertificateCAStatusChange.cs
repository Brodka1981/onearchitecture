using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateCAStatusChange
    {
        public int ServiceID { get; set; }  

        public string CA_Certificate_ID { get; set; }  

        public SslCertificateCAChangeStatus ChangeStatus { get; set; }
        public DateTime? ExpiresOnUtc { get; set; } 
    }
}
