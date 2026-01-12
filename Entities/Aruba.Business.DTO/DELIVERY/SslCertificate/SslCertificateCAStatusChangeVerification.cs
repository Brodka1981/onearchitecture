
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateCAStatusChangeVerification
    {
        public int ServiceID { get; set; }

        public string CA_Certificate_ID { get; set; }  

        public SslCertificateCAStatus[] Statuses { get; set; }
        public DateTime? ExpiresOnUtc { get; set; } 
    }
}
