using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO.SslCertificate
{
    public class GetExpiringSslCertificateServicesQuery
    {
        public int ExpireBeforeHours { get; set; }
    }

}
