using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{ 
    public class ArubaOrder
    {
        public int OrderID { get; set; }
        public decimal? ArticleID { get; set; }
        public int? CustomerID { get; set; }
        public int? PaymentID { get; set; }
        public string PaymentType { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? RivAnaID { get; set; }
        public string IPAddress { get; set; }
        public bool? Discarded { get; set; }
        public string ConversionType { get; set; }
        public  string PreviousService { get; set; }
        public int? ConversionArticleID { get; set; }
        public bool DateOKFlag { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool InvoiceClosedFlag { get; set; }
        public bool LooseCreditFlag { get; set; }
        public int? OrderServiceArticleID { get; set; }
        public int? OrderedPackageID { get; set; }
        public int VatRateCodeID { get; set; }
        public int CurrencyID { get; set; }
    }
}
