using System.Collections.Generic;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateInstallServicesReportResult
    {
        public int Count { get; set; }
        public List<GetSslCertificateInstallServicesReport> Items { get; set; }
    }

    public class GetSslCertificateServicesReportResult
    {
        public int Count { get; set; }
        public List<GetSslCertificateServicesReport> Items { get; set; }
    }

    public class GetSslCertificateServicesWithItemSearchResult
    {
        public int Count { get; set; }
        public List<GetSslCertificateServicesWithItemSearchItem> Items { get; set; }
    }

    public class GetSslCertificateServiceHistoryResult
    {
        public int Count { get; set; }
        public List<SslCertificateServicesResult> Items { get; set; }
    }

    public class GetSslCertificateInstallServicesHistoryResult
    {
        public int Count { get; set; }
        public List<SslCertificateInstallServicesResult> Items { get; set; }
    }
}
