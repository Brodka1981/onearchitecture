using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FrescomOrderResult
    {
        public List<FrescomOrder> FrescomOrderList { get; set; }

        //This is a wrapper in case we want to apply pagination in the future
    }

    public class FrescomOrder
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal NetValue { get; set; }

        public string Status { get; set; }

        public bool FirstOrder { get; set; }

        public string VoucherCode { get; set; }

        public bool Payed { get; set; }

        public int? PaymentId { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string PaymentType { get; set; }

        public string PaymentReference { get; set; }

        public decimal PayedValue { get; set; }

        public decimal VatPercent { get; set; }

        public bool VatExempt { get; set; }
    }
}
