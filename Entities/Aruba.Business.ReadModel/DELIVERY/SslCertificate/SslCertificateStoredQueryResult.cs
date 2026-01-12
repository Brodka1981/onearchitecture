using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificateStoredQueryResult
    {
        public string Certificate_PEM {get;set;}
        
        public string Certificate_PFX { get; set; }
        public string Certificate_PFX_EXPORT_PASSWORD { get; set; }
    }
}
