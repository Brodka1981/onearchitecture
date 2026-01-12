using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateStoring
    {
        public int ServiceID { get; set; }

        public string DomainName { get; set; }

        public string Certificate_PEM { get; set; }       
        
        public int CSR_ID { get; set; }

    }
}
