using System;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    public class NormalizedData
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string ResourceId { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
