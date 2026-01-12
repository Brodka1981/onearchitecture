namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslReportStatusGroupByProduct
    {
        public string StatusDescription { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int TotalStatusCount { get; set; }
        public int StatusId { get; set; }
    }
}
