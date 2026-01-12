using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateStatisticsParameter
    {
        public string CompanyCode { get; set; }
        public DateTime? UtcMin { get; set; }
        public DateTime? UtcMax { get; set; }
    }
}
