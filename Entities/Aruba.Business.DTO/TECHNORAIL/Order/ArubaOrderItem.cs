using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ArubaOrderItem
    {
        public int? ItemsID { get; set; }
        public int? OrderID { get; set; }
        public int? ArticleID { get; set; }
        public int? SaleAreaID { get; set; }
        public int? AnagFatID { get; set; }
        public int? AnagraphicCode { get; set; }
        public string Description { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? Price { get; set; }
        public decimal? FuturePrice { get; set; }
        public int? Duration { get; set; }
        public int? PaymentId { get; set; }
        public int? PaymentTypeId { get; set; }
        public bool? EvadedFlag { get; set; }        
        public DateTime? BeginDateCompetence { get; set; }
        public DateTime? EndDateCompetence { get; set; }
        public DateTime? EvadedDate { get; set; }
        public bool? DismissFlag { get; set; }
        public int? Quantity { get; set; }
        public int? LinkID { get; set; }
        public string TableNameLink { get; set; }
        public int? StatusArticleID { get; set; }
        public int? Renew { get; set; }
        public bool? ArticleRenewFlag { get; set; }
        public int? OrderedPackageID { get; set; }
        public int? SaleTypeID { get; set; }
        public int? SalePromotionTypeID { get; set; }
        public bool? InvoiceClosedFlag { get; set; }
        public bool? LooseCreditFlag { get; set; }
        public int? ConversionTypeId { get; set; }
        public short? ModifyType { get; set; }
        public string ProductCode { get; set; }
        public string ItemDescription { get; set; }
    }
}
