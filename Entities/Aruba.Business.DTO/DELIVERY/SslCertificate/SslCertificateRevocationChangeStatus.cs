using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.SslCertificate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateRevocationChangeStatus
    {
        public int NumberOfElements { get; set; }
        public List<SslCertificateRevocationScheduleResult> ServicesToRevoke;
    }
}
