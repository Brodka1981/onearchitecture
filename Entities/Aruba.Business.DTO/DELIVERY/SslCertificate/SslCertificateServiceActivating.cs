using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateServiceActivating
    {
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }

        public string DomainName { get; set; }

        public string UserIpAddress { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }
        public int? ServicesStatus { get; set; }

        public string UserIns { get; set; }
    }
}
