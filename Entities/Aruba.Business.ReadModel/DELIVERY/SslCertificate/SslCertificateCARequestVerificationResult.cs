using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificateCARequestVerificationResult
    {
        public string Certificate_PEM { get; set; }

        public string Certificate_ID { get; set; }

        public string Certificate_SerialNumber { get; set; }

        public string Certificate_Policy { get; set; }

        public DateTime Certificate_ExpiresOnUtc { get; set; }

    }
}
