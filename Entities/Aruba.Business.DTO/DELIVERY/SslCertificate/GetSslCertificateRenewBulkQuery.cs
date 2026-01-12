using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO.SslCertificate
{
    public class GetSslCertificateRenewBulkQuery
    {     
        public DateTime? FromGeneratedOnUtc { get; set; }
        public DateTime? ToGeneratedOnUtc { get; set; }
        public DateTime? FromExpiresOnUtc { get; set; }
        public DateTime? ToExpiresOnUtc { get; set; }
        public SslCertificateServiceStatus? SslCertificateServiceStatus { get; set; }
        public IEnumerable<string> CertificatesPolicies { get; set; }  
        public int? MaxCount { get; set; }
    }
}