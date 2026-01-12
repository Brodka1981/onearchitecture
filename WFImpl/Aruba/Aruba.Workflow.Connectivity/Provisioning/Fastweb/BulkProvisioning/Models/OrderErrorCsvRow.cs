using CsvHelper.Configuration.Attributes;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Models
{
    public class OrderErrorCsvRow : OrderCsvRowBase
    {
        [Name("CustomerCode")]
        public string CustomerCode { get; set; }

        [Name("ErrorCode")]
        public string ErrorCode { get; set; }

        [Name("ErrorMessage")]
        public string ErrorMessage { get; set; }

        [Name("Original File")]
        public string OriginalFile { get; set; }

        [Name("Row")]
        public int Row { get; set; }

        [Name("DTTM")]
        public string DTTM { get; set; }
    }
}
