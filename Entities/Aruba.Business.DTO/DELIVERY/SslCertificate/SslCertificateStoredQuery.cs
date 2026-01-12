using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateStoredQuery
    {
        public int ServiceID_Install { get; set; } 

        public string DomainName { get; set; }

        public int CSR_ID { get; set; } 
    }
}
