using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ItemDetail
    {
        public int ItemId { get; set; }
        public int ArticleId { get; set; }
        public decimal Price { get; set; }
        public decimal? FuturePrice { get; set; }
		public int Duration { get; set; }   
        public DateTime? EvasionDate { get; set; }   
        public DateTime? StartDate { get; set; }   
        public DateTime? EndDate { get; set; }   
		public bool IsRenew { get; set; }   
        public int? ServiceLinkId { get; set; }   
        public string ServiceLinkTableName { get; set; }   
        public int? PaymentId { get; set; }   
        public int? PaymentTypeId { get; set; }   
        public int? SalesTypeId { get; set; }   
        public int? OrderedPackageId { get; set; }   
        public bool IsInvoicingClosed { get; set; }   
    }
}
