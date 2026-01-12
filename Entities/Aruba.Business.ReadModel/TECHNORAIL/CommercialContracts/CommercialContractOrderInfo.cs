using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractOrderInfo
    {
        public int? OrderID { get; set; }
        public string Description { get; set; }
        public DateTime? Date { get; set; }
        public decimal? TotalCost { get; set; }
        public string PaymentType { get; set; }
        public string SaleType { get; set; }
        public bool IsFullyEvaded { get; set; }
    }
}