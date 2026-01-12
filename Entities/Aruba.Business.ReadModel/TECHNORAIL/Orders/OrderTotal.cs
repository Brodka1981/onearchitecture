using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class OrderTotal
    {
        public string CurrencyCode { get; set; }
        public decimal TotalWithVat { get; set; }
        public decimal TotalWithoutVat { get; set; }
        public decimal VatRate { get; set; }
        public int CustomerId { get; set; }
        public int? PaymentId { get; set; }
        public int Duration { get; set; }
    }
}
