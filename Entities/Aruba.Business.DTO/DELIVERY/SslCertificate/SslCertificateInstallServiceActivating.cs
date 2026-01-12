using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateInstallServiceActivating
    {
        public int CompanyID { get; set; }

        public int CustomerID { get; set; }

        public int ServiceID { get; set; } 

        public string DomainName_Installing { get; set; }

        public SslCertificateInstallServiceHostingType HostingType { get; set; }

        public Nullable<int> IdDominio { get; set; }

        public Nullable<int> IdDominioTerzoLivello { get; set; }

        public Nullable<int> IdArticolo { get; set; }

        public string UserIpAddress { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }
        public string UserIns { get; set; } 
    }

}
