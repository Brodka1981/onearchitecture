using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateRenewBulkPreviewPagedResult
    {
        public int Count { get; set; }
        public SslCertificateService[] SslCertificateServices { get; set; }

        public class SslCertificateService
        {
            public string DomainName { get; set; }

            public SslCertificateServiceStatus SslCertificateServiceStatus { get; set; }

            public DateTime? GeneratedOnUtc { get; set; }

            public DateTime? ExpiresOnUtc { get; set; }
        }
    }
}
