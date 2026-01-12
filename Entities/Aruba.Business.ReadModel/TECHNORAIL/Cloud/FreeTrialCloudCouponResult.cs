using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FreeTrialCloudCouponResult
    {
        public string CouponCode { get; set; }
        public decimal CouponValue { get; set; }
        public bool IsCompaniesCoupon { get; set; }
        public decimal AutoRenewDefault { get; set; }
        public decimal AutoTopUpDefault { get; set; }
        public bool MandatoryAutorenew { get; set; }
    }
}
