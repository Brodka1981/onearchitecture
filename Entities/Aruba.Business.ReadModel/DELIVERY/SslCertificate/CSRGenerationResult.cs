using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class CSRGenerationResult
    {
        public int CSR_ID { get; set; }
        public string Certificate_CN { get; set; }
        public string Certificate_CSR { get; set; }
    }
}
