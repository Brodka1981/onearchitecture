using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class OrderInfoInternal
    {
        public int? ServerID { get; set; }
        [Sort("OrderCode")]
        public int? IDOrdine { get; set; }
        [Sort("OrderDate")]
        public DateTime? DataOrdine { get; set; }
        [Sort("OrderAmount")]
        public decimal? TotalCosto { get; set; }
        public decimal? TotalCostWithVat { get; set; }
        public decimal? IDAnagrafica { get; set; }
        public int? IDPagamento { get; set; }
        public string ArticleIDs { get; set; }
        [Sort("OrderStatus")]
        public int? Status { get; set; }
        [Sort("OrderServiceType")]
        public int? ServiceType { get; set; }
        public int? ServerGroupID { get; set; }
        public string MainCategoryCode { get; set; }
        public int? ServiceId { get; set; }
        public bool IsPartOfMultiOrder { get; set; }
        public string OrderDescription { get; set; }
        public string Profile { get; set; }
        public bool? CloudPaidWithVoucher { get; set; }
        public decimal? DiscountAmount { get; set; }
        public bool IsAutoRecharged { get; set; }
        public bool IsPaymentDisabled { get; set; }
        public int? AssociatedServiceStatus { get; set; }
        public int? MandateId { get; set; }
		public bool? IsFirstOrder { get; set; }
        public string MultiOrderId { get; set; }
        public bool HasMultiOrderId => !string.IsNullOrEmpty(MultiOrderId);
    }
}
