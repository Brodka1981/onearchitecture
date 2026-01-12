using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SmsAutoRenewPackage
    {
        public int ArticleVariantId { get; set; }
        public int Quantity { get; set; }
        public decimal Cost { get; set; }
    }
}
