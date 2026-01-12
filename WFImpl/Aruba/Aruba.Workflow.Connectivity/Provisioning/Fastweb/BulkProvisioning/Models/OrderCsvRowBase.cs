using CsvHelper.Configuration.Attributes;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Models
{
    public abstract class OrderCsvRowBase
    {
        [Name("OloRequestId")]
        public string OloRequestId { get; set; }
    }
}
