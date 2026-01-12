namespace Aruba.Business.DTO
{
    public class PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
    {
        public int CostSummaryReportId { get; set; }
        public byte[] File { get; set; }
        public string FileName { get; set; }
        public int FiberServiceCostSummaryReportInvoiceFileTypeId { get; set; }
        public bool Force { get; set; }
        public string OperatorName { get; set; }
    }
}
