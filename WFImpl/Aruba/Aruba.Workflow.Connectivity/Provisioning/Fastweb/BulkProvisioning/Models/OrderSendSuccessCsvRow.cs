using CsvHelper.Configuration.Attributes;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Models
{
    public class OrderSendSuccessCsvRow : OrderCsvRowBase
    {
        [Name("ORDERID")]
        public string OrderId { get; set; }

        [Name("PAYLOAD_IN")]
        public string PayloadIn { get; set; }

        [Name("PAYLOAD_OUT")]
        public string PayloadOut { get; set; }

        [Name("ORIGIN_FILE")]
        public string OriginFile { get; set; }

        [Name("FILE_ROW")]
        public int? FileRow { get; set; }
    }
}
