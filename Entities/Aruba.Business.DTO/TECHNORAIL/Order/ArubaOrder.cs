using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ArubaOrder
    {
        public int ArticleID { get; set; }
        public int CustomerID { get; set; }
        public string PaymentType { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? RivAna { get; set; }
        public string IpAddress { get; set; }
        public string VatRateCode { get; set; }
        public int? CurrencyID { get; set; }
    }
}
